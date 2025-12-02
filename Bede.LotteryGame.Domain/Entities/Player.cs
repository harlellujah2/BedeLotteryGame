namespace Bede.LotteryGame.Domain.Entities;

public class Player
{
    public Player(int ticketCount = 0, decimal balance = 10m)
    {
        if (ticketCount < 0)
            throw new ArgumentOutOfRangeException(nameof(ticketCount), "TicketCount cannot be negative.");
        if (balance < 0m)
            throw new ArgumentOutOfRangeException(nameof(balance), "Balance cannot be negative.");

        Id = Guid.NewGuid();
        TicketCount = ticketCount;
        Balance = decimal.Round(balance, 2, MidpointRounding.ToEven);
        WinningTicketCount = 0;
        TotalWinnings = 0m;
    }

    public Guid Id { get; set; }
    public int TicketCount { get; set; }
    public decimal Balance { get; private set; }
    public int WinningTicketCount { get; private set; }
    public decimal TotalWinnings { get; private set; }

    public void AddWinnings(decimal amount)
    {
        if (amount < 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount cannot be negative.");

        var rounded = decimal.Round(amount, 2, MidpointRounding.ToEven);
        TotalWinnings += rounded;
        Balance += rounded;
    }

    public void IncrementWinningTicketCount()
    {
        WinningTicketCount++;
    }
}