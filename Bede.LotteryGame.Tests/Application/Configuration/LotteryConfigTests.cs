using Bede.LotteryGame.Application.Configuration;
using Xunit;

namespace Bede.LotteryGame.Tests.Application.Configuration;

public class LotteryConfigTests
{
    [Fact]
    public void Validate_Throws_On_Invalid_Config()
    {
        var cfg = new LotteryConfig();
        Assert.Throws<Exception>(() => cfg.Validate());
    }

    [Fact]
    public void Validate_Passes_On_Valid_Config()
    {
        var cfg = new LotteryConfig
        {
            MinPlayers = 10,
            MaxPlayers = 10,
            MinTickets = 1,
            MaxTickets = 5,
            TicketPrice = 1m,
            StartingBalance = 10m,
            PrizeTiers = [new() { Name = "Grand", RevenuePercentage = 0.5m, WinningTicketPercentage = 0.01m }]
        };

        cfg.Validate(); // should not throw
    }
}

