using Microsoft.Extensions.Options;
using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Application.UseCases;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Application.UseCases;

public class LotteryGameSessionTests
{
    private LotteryConfig MakeConfig()
    {
        return new LotteryConfig
        {
            MinPlayers = 10,
            MaxPlayers = 10,
            MinTickets = 1,
            MaxTickets = 5,
            TicketPrice = 1m,
            StartingBalance = 10m,
            PrizeTiers =
            [
                new() { Name = "Grand", RevenuePercentage = 0.5m, WinningTicketPercentage = 0.01m },
                new() { Name = "Second", RevenuePercentage = 0.3m, WinningTicketPercentage = 0.1m },
                new() { Name = "Third", RevenuePercentage = 0.1m, WinningTicketPercentage = 0.2m }
            ]
        };
    }

    [Fact]
    public void PlayRound_Throws_When_TicketCount_Invalid()
    {
        var cfg = MakeConfig();
        var options = Options.Create(cfg);
        var rnd = new RandomProvider(7);
        var playerGen = new PlayerGenerationService(options, rnd);
        var prizeAllocator = new PrizeAllocator(rnd);
        var runUseCase = new RunLotteryGameUseCase(playerGen, prizeAllocator, options);
        var session = new LotteryGameSession(runUseCase, options);

        Assert.Throws<Exception>(() => session.PlayRound(0));
    }

    [Fact]
    public void PlayRound_Throws_When_InsufficientBalance()
    {
        var cfg = MakeConfig();
        cfg.StartingBalance = 2m; // small balance
        var options = Options.Create(cfg);
        var rnd = new RandomProvider(7);
        var playerGen = new PlayerGenerationService(options, rnd);
        var prizeAllocator = new PrizeAllocator(rnd);
        var runUseCase = new RunLotteryGameUseCase(playerGen, prizeAllocator, options);
        var session = new LotteryGameSession(runUseCase, options);

        // buying more than balance
        Assert.Throws<Exception>(() => session.PlayRound(5));
    }

    [Fact]
    public void PlayRound_Succeeds_And_Updates_HumanBalance()
    {
        var cfg = MakeConfig();
        var options = Options.Create(cfg);
        var rnd = new RandomProvider(7);
        var playerGen = new PlayerGenerationService(options, rnd);
        var prizeAllocator = new PrizeAllocator(rnd);
        var runUseCase = new RunLotteryGameUseCase(playerGen, prizeAllocator, options);
        var session = new LotteryGameSession(runUseCase, options);

        var startingBalance = session.HumanBalance;
        var result = session.PlayRound(1);

        Assert.NotNull(result);
        Assert.True(session.HumanBalance <= startingBalance);
    }

    [Fact]
    public void Reset_Sets_HumanBalance_Back_To_Starting()
    {
        var cfg = MakeConfig();
        var options = Options.Create(cfg);
        var rnd = new RandomProvider(7);
        var playerGen = new PlayerGenerationService(options, rnd);
        var prizeAllocator = new PrizeAllocator(rnd);
        var runUseCase = new RunLotteryGameUseCase(playerGen, prizeAllocator, options);
        var session = new LotteryGameSession(runUseCase, options);

        session.PlayRound(1);
        session.Reset();
        Assert.Equal(cfg.StartingBalance, session.HumanBalance);
    }
}