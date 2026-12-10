using OrderFlow.Core.Models;

namespace OrderFlow.Core.Services;

// Lab 3 target: a deliberately dense, legacy-style quote calculator.
// It is NOT used by the API. Analyse and review it during Lab 3; do not tidy it up beforehand.
// All rates, fees, and region codes are synthetic training values.
public class LegacyPricingEngine
{
    public decimal CalculateQuote(CustomerTier tier, IReadOnlyList<OrderLine> lines, string regionCode, bool express)
    {
        decimal t = 0;
        int c = 0;
        foreach (var l in lines)
        {
            t += l.Quantity * l.UnitPrice;
            c += l.Quantity;
        }

        decimal d = 0;
        if (tier == CustomerTier.Gold)
        {
            if (t > 500)
            {
                d = t * 0.12m;
            }
            else
            {
                if (c > 20)
                {
                    d = t * 0.11m;
                }
                else
                {
                    d = t * 0.10m;
                }
            }
        }
        else if (tier == CustomerTier.Silver)
        {
            if (t > 500)
            {
                d = t * 0.07m;
            }
            else
            {
                d = t * 0.05m;
            }
        }
        else
        {
            if (t > 1000)
            {
                d = t * 0.02m;
            }
        }

        decimal s;
        if (express)
        {
            if (tier == CustomerTier.Gold)
            {
                s = 9.95m;
            }
            else
            {
                if (t - d >= 150)
                {
                    s = 9.95m;
                }
                else
                {
                    s = 9.95m + c * 0.50m;
                }
            }
        }
        else
        {
            if (tier == CustomerTier.Gold || t - d >= 75)
            {
                s = 0;
            }
            else
            {
                s = 4.95m + c * 0.25m;
            }
        }

        double r;
        if (regionCode == "NORTH")
        {
            r = 0.065;
        }
        else if (regionCode == "SOUTH")
        {
            r = 0;
        }
        else if (regionCode == "WEST")
        {
            r = 0.0725;
        }
        else
        {
            r = 0.05;
        }

        var tax = (decimal)((double)(t - d) * r);
        if (regionCode == "WEST" && express)
        {
            tax = tax + s * 0.0725m;
        }

        return Math.Round(t - d + s + tax, 2);
    }
}
