namespace Bede.LotteryGame.Application.DTOs;

public class PrizeTierConfigDto
{
    public string Name { get; set; } = string.Empty;
    public decimal RevenuePercentage { get; set; }
    public decimal WinningTicketPercentage { get; set; }
}