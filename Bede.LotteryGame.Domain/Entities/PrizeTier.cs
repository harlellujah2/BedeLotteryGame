namespace Bede.LotteryGame.Domain.Entities;

public class PrizeTier
{
    public PrizeTier()
    {
    }

    public PrizeTier(string name, decimal revenuePercentage, decimal winningTicketPercentage)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        if (revenuePercentage < 0m || revenuePercentage > 1m)
            throw new ArgumentOutOfRangeException(nameof(revenuePercentage),
                "RevenuePercentage must be between 0 and 1.");
        if (winningTicketPercentage < 0m || winningTicketPercentage > 1m)
            throw new ArgumentOutOfRangeException(nameof(winningTicketPercentage),
                "WinningTicketPercentage must be between 0 and 1.");

        Name = name;
        RevenuePercentage = decimal.Round(revenuePercentage, 4, MidpointRounding.ToEven);
        WinningTicketPercentage = decimal.Round(winningTicketPercentage, 4, MidpointRounding.ToEven);
    }

    public string Name { get; set; } = string.Empty;
    public decimal RevenuePercentage { get; set; }
    public decimal WinningTicketPercentage { get; set; }
}