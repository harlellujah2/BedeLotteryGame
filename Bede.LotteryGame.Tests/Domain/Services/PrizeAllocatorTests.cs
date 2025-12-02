using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Domain.Entities;
using Bede.LotteryGame.Domain.Interfaces;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Domain.Services;

public class PrizeAllocatorTests
{
    [Fact]
    public void AllocatePrizes_Distributes_Prizes_And_Computes_HouseProfit()
    {
        var randomProvider = new RandomProvider(42);
        IPrizeAllocator prizeAllocator = new PrizeAllocator(randomProvider);

        var tickets = new List<Ticket>();
        for (int i = 0; i < 20; i++) tickets.Add(new Ticket(i % 5 + 1));

        var prizeTiers = new List<PrizeTier>
        {
            new("Grand", 0.5m, 0.01m),
            new("Second", 0.3m, 0.1m),
            new("Third", 0.1m, 0.2m)
        };

        var result = prizeAllocator.AllocatePrizes(20m, tickets, prizeTiers);

        Assert.NotNull(result);
        Assert.InRange(result.HouseProfit, 0m, 20m);
        Assert.True(result.WinnersByTier.Count >= 1);
    }
}
