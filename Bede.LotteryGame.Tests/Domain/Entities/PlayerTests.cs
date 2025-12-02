using Bede.LotteryGame.Domain.Entities;
using Xunit;

namespace Bede.LotteryGame.Tests.Domain.Entities;

public class PlayerTests
{
    [Fact]
    public void AddWinnings_Increases_TotalAnd_Balance()
    {
        var player = new Player(ticketCount: 1, balance: 10m);
        player.AddWinnings(5m);
        Assert.Equal(5m, player.TotalWinnings);
        Assert.Equal(15m, player.Balance);
    }

    [Fact]
    public void AddWinnings_Throws_On_Negative_Amount()
    {
        var player = new Player(ticketCount: 1, balance: 10m);
        Assert.Throws<ArgumentOutOfRangeException>(() => player.AddWinnings(-1m));
    }

    [Fact]
    public void IncrementWinningTicketCount_Increments()
    {
        var player = new Player(ticketCount: 2, balance: 10m);
        Assert.Equal(0, player.WinningTicketCount);
        player.IncrementWinningTicketCount();
        Assert.Equal(1, player.WinningTicketCount);
    }
}