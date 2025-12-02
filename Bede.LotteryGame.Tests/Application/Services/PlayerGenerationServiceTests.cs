using Microsoft.Extensions.Options;
using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Application.Services;

public class PlayerGenerationServiceTests
{
    [Fact]
    public void GeneratePlayers_Creates_Human_And_Cpu_Players_With_Tickets()
    {
        var config = new LotteryConfig
        {
            MinPlayers = 10,
            MaxPlayers = 10,
            MinTickets = 1,
            MaxTickets = 3,
            StartingBalance = 10m,
            TicketPrice = 1m,
            PrizeTiers = [new() { Name = "A", RevenuePercentage = 0.5m, WinningTicketPercentage = 0.1m }]
        };

        var options = Options.Create(config);
        var randomProvider = new RandomProvider(99);
        var playerGenerationService = new PlayerGenerationService(options, randomProvider);

        var (players, tickets) = playerGenerationService.GeneratePlayers(2);

        Assert.NotNull(players);
        Assert.NotNull(tickets);
        Assert.Equal(players.Sum(p => p.TicketCount), tickets.Count);
        Assert.Equal(2, players[0].TicketCount);
    }
}