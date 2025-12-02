using Microsoft.Extensions.Options;
using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Application.UseCases;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Application.Services;

public class RunLotteryGameUseCaseTests
{
    [Fact]
    public void Run_Returns_Results_With_Revenue_Matching_Payouts_Plus_HouseProfit()
    {
        var config = new LotteryConfig
        {
            MinPlayers = 10,
            MaxPlayers = 10,
            MinTickets = 1,
            MaxTickets = 3,
            StartingBalance = 10m,
            TicketPrice = 1m,
            PrizeTiers =
            [
                new() { Name = "A", RevenuePercentage = 0.5m, WinningTicketPercentage = 0.01m },
                new() { Name = "B", RevenuePercentage = 0.3m, WinningTicketPercentage = 0.1m },
                new() { Name = "C", RevenuePercentage = 0.1m, WinningTicketPercentage = 0.2m }
            ]
        };

        var options = Options.Create(config);
        var randomProvider = new RandomProvider(7);
        var playerGenerationService = new PlayerGenerationService(options, randomProvider);
        var prizeAllocator = new PrizeAllocator(randomProvider);
        var runUseCase = new RunLotteryGameUseCase(playerGenerationService, prizeAllocator, options);

        var result = runUseCase.Run(1);

        Assert.NotNull(result);
        Assert.True(result.Players.Count > 0);
        Assert.Equal(result.TotalRevenue, result.Players.Sum(p => p.TotalWinnings) + result.HouseProfit);
    }
}