using Bede.LotteryGame.Application.DTOs;

namespace Bede.LotteryGame.Application.Configuration;

public class LotteryConfig
{
    public int MinPlayers { get; set; } = 10;
    public int MaxPlayers { get; set; } = 15;
    public int MinTickets { get; set; } = 1;
    public int MaxTickets { get; set; } = 10;
    public decimal TicketPrice { get; set; } = 1m;
    public decimal StartingBalance { get; set; } = 10m;
    public List<PrizeTierConfigDto> PrizeTiers { get; set; } = new();

    public void Validate()
    {
        if (MinPlayers <= 0)
            throw new Exception("MinPlayers must be greater than zero.");
        if (MaxPlayers <= 0)
            throw new Exception("MaxPlayers must be greater than zero.");
        if (MaxPlayers < MinPlayers)
            throw new Exception("MaxPlayers must be greater than or equal to MinPlayers.");

        if (MinTickets <= 0)
            throw new Exception("MinTickets must be greater than zero.");
        if (MaxTickets <= 0)
            throw new Exception("MaxTickets must be greater than zero.");
        if (MaxTickets < MinTickets)
            throw new Exception("MaxTickets must be greater than or equal to MinTickets.");

        if (TicketPrice <= 0m)
            throw new Exception("TicketPrice must be greater than zero.");
        if (StartingBalance < 0m)
            throw new Exception("StartingBalance cannot be negative.");

        if (PrizeTiers == null || PrizeTiers.Count == 0)
            throw new Exception("At least one prize tier must be configured.");

        foreach (var tier in PrizeTiers)
        {
            if (tier == null)
                throw new Exception("Prize tier configuration cannot be null.");
            if (string.IsNullOrWhiteSpace(tier.Name))
                throw new Exception("Each prize tier must have a non-empty name.");
            if (tier.RevenuePercentage < 0m || tier.RevenuePercentage > 1m)
                throw new Exception(
                    $"Prize tier '{tier.Name}' has an invalid RevenuePercentage. It must be between 0 and 1.");
            if (tier.WinningTicketPercentage < 0m || tier.WinningTicketPercentage > 1m)
                throw new Exception(
                    $"Prize tier '{tier.Name}' has an invalid WinningTicketPercentage. It must be between 0 and 1.");
        }

        var totalRevenuePercent = PrizeTiers.Sum(t => t.RevenuePercentage);
        if (totalRevenuePercent <= 0m)
            throw new Exception(
                "The sum of RevenuePercentage across all prize tiers must be greater than 0.");
        if (totalRevenuePercent > 1.0m + 0.0001m)
            throw new Exception(
                "The sum of RevenuePercentage across all prize tiers must not exceed 1.0 (100%).");
    }
}