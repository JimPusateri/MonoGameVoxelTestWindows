namespace MonoGameVoxelTestWindows.Gameplay;

/// <summary>
/// Provides methods for formatting currency costs in Blue/Red/Green denominations.
/// Conversion ratio: 100 Blue = 1 Red, 100 Red = 1 Green (10,000 Blue = 1 Green).
/// </summary>
public static class CurrencyFormatter
{
    /// <summary>
    /// Formats a cost in Blue crystals as a decimal value with appropriate denomination.
    /// Costs below 100 are shown in Blue (e.g., "15 B").
    /// Costs 100-9,999 are shown in Red with 2 decimals (e.g., "1.50 R").
    /// Costs 10,000+ are shown in Green with 2 decimals (e.g., "123.45 G").
    /// Thousandths and lower are truncated (not rounded).
    /// </summary>
    /// <param name="costInBlue">The cost in base Blue crystals.</param>
    /// <returns>A formatted string (e.g., "15 B", "1.50 R", "123.45 G").</returns>
    public static string FormatCost(int costInBlue)
    {
        var (value, denom, decimals) = GetCostComponents(costInBlue);
        
        if (decimals == 0)
            return $"{value:F0} {denom}";
        
        // Truncate to 2 decimal places (don't round)
        double truncated = System.Math.Floor(value * 100) / 100.0;
        return $"{truncated:F2} {denom}";
    }
    
    /// <summary>
    /// Gets the components needed to display a cost.
    /// </summary>
    /// <param name="costInBlue">The cost in base Blue crystals.</param>
    /// <returns>A tuple of (value, denomination abbreviation, decimal places to display).</returns>
    public static (double value, string denomination, int decimals) GetCostComponents(int costInBlue)
    {
        if (costInBlue < 100)
            return (costInBlue, "B", 0);
        
        if (costInBlue < 10000)
        {
            double redValue = costInBlue / 100.0;
            return (redValue, "R", 2);
        }
        
        double greenValue = costInBlue / 10000.0;
        return (greenValue, "G", 2);
    }
}
