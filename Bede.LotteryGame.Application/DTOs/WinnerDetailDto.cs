namespace Bede.LotteryGame.Application.DTOs;

public class WinnerDetailDto
{
    public int PlayerId { get; set; }
    public int WinningTicketsInTier { get; set; }
    public decimal PrizePerTicket { get; set; }
}
