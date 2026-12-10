#!/usr/bin/env bash
# Starts the built OrderFlow API, checks every starter endpoint over real HTTP, then stops the server.
# Run after building: bash ./scripts/smoke-test.sh
# Uses port 5055 by default so it never talks to an API you started for the labs on port 5050.
# Usage: bash ./scripts/smoke-test.sh [port] [configuration] [timeout-seconds]
set -euo pipefail

port="${1:-5055}"
configuration="${2:-Debug}"
timeout_seconds="${3:-30}"

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
dll="$root/src/OrderFlow.Api/bin/$configuration/net10.0/OrderFlow.Api.dll"
base_url="http://localhost:$port"
seed_id="10000000-0000-0000-0000-000000000003"
work_dir="$(mktemp -d)"
log_file="$work_dir/server.log"
server_pid=""
succeeded=false

cleanup() {
  if [[ -n "$server_pid" ]] && kill -0 "$server_pid" 2>/dev/null; then
    kill "$server_pid" 2>/dev/null || true
    wait "$server_pid" 2>/dev/null || true
  fi
  if [[ "$succeeded" != true ]]; then
    echo "--- API output ---"
    cat "$log_file" 2>/dev/null || true
  fi
  rm -rf "$work_dir"
}
trap cleanup EXIT

fail() {
  echo "Smoke check failed: $1" >&2
  exit 1
}

pass() {
  echo "PASS $1"
}

# request METHOD PATH [JSON]: saves the body and headers in $work_dir and prints the HTTP status code.
request() {
  local method="$1" path="$2" json="${3:-}"
  local args=(--silent --show-error --max-time 10 --request "$method"
    --output "$work_dir/body" --dump-header "$work_dir/headers" --write-out '%{http_code}')
  if [[ -n "$json" ]]; then
    args+=(--header 'Content-Type: application/json' --data "$json")
  fi
  curl "${args[@]}" "$base_url$path"
}

body_has() {
  grep -q -- "$1" "$work_dir/body"
}

listening() {
  curl --silent --fail --max-time 2 "$base_url/health" >/dev/null 2>&1
}

[[ -f "$dll" ]] || fail "build output not found at $dll. Run: dotnet build ./OrderFlow.sln"
command -v curl >/dev/null || fail "curl is required for this script"
if listening; then
  fail "something is already answering on $base_url. Stop it or pass a free port as the first argument."
fi

(cd "$(dirname "$dll")" && exec dotnet "$dll" --urls "$base_url") >"$log_file" 2>&1 &
server_pid=$!

deadline=$((SECONDS + timeout_seconds))
until listening; do
  kill -0 "$server_pid" 2>/dev/null || fail "the API exited early"
  ((SECONDS < deadline)) || fail "the API did not answer within $timeout_seconds seconds"
  sleep 0.25
done

status="$(request GET /health)"
[[ "$status" == 200 ]] && body_has '"status":"ok"' || fail "GET /health returned $status"
pass "GET /health returns 200 and status ok"

status="$(request GET /orders)"
count="$(grep -o '"customerEmail"' "$work_dir/body" | wc -l | tr -d ' ')"
[[ "$status" == 200 && "$count" == 6 ]] || fail "GET /orders returned $status with $count orders"
pass "GET /orders returns the six seed orders"
body_has '"customerTier":"Standard","status":"Pending"' || fail "enums are not JSON strings"
pass "enums are JSON strings"

status="$(request GET "/orders/$seed_id")"
[[ "$status" == 200 ]] && body_has "\"id\":\"$seed_id\"" && body_has '"customerTier":"Gold"' \
  || fail "GET /orders/$seed_id returned $status"
pass "GET /orders/{seedId} returns the seed order"

order_json='{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[{"productName":"Notebook","quantity":2,"unitPrice":12.50}]}'
status="$(request POST /orders "$order_json")"
[[ "$status" == 201 ]] || fail "POST /orders returned $status"
pass "POST /orders returns 201"
created_id="$(grep -o '"id":"[^"]*"' "$work_dir/body" | head -n 1 | cut -d '"' -f 4)"
location="$(grep -i '^location:' "$work_dir/headers" | head -n 1 | cut -d ' ' -f 2- | tr -d '\r')"
[[ -n "$created_id" && "$location" == "/orders/$created_id" ]] \
  || fail "Location '$location' does not match id '$created_id'"
pass "POST /orders returns a Location header for the new order"
body_has '"status":"Pending"' && body_has '"total":23.75' || fail "created order is not Pending with total 23.75"
pass "created order is Pending with total 23.75"

status="$(request GET "$location")"
[[ "$status" == 200 ]] && body_has "\"id\":\"$created_id\"" || fail "GET $location returned $status"
pass "GET Location returns the created order"

status="$(request GET /orders/00000000-0000-0000-0000-000000000000)"
[[ "$status" == 404 ]] || fail "GET /orders/{unknownId} returned $status"
pass "GET /orders/{unknownId} returns 404"

status="$(request POST /orders '{"customerEmail":"learner@example.test","customerTier":"Silver","lines":[]}')"
[[ "$status" == 400 ]] && body_has '"lines":\[' || fail "POST /orders with no lines returned $status"
pass "POST /orders with no lines returns a 400 validation problem"

status="$(request POST /orders '{"customerEmail":"learner@example.test","customerTier":"Platinum","lines":[]}')"
[[ "$status" == 400 ]] || fail "POST /orders with an unknown tier returned $status"
pass "POST /orders with an unknown tier returns 400"

succeeded=true
echo "Smoke test passed against $base_url"
