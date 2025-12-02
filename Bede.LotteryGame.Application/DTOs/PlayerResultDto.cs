namespace Bede.LotteryGame.Application.DTOs;

public class PlayerResultDto
{
    public int PlayerId { get; set; }
    public int WinningTicketCount { get; set; }
    public decimal TotalWinnings { get; set; }
    public decimal Balance { get; set; }
    public int TicketsPurchased { get; set; }
}