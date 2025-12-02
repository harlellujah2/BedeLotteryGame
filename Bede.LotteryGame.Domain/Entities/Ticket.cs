namespace Bede.LotteryGame.Domain.Entities;

public class Ticket
{
    public Ticket(int playerId)
    {
        if (playerId < 0) throw new ArgumentOutOfRangeException(nameof(playerId), "PlayerId cannot be negative.");

        TicketId = Guid.NewGuid();
        PlayerId = playerId;
    }

    public Guid TicketId { get; set; }
    public int PlayerId { get; set; }
}