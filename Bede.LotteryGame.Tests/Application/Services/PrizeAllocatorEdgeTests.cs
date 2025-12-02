using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Domain.Entities;
using Bede.LotteryGame.Domain.Interfaces;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Application.Services;

public class PrizeAllocatorEdgeTests
{
    [Fact]
    public void AllocatePrizes_Handles_Zero_Tickets_Gracefully()
    {
        var rnd = new RandomProvider(1);
        IPrizeAllocator allocator = new PrizeAllocator(rnd);
        var tiers = new List<PrizeTier>
        {
            new("G", 0.5m, 0.01m),
            new("S", 0.3m, 0.1m),
            new("T", 0.1m, 0.2m)
        };

        var result = allocator.AllocatePrizes(0m, new List<Ticket>(), tiers);
        Assert.NotNull(result);
        Assert.Equal(0m, result.HouseProfit);
    }

    [Fact]
    public void AllocatePrizes_Handles_Fewer_Tickets_Than_Expected_Winners()
    {
        var rnd = new RandomProvider(2);
        IPrizeAllocator allocator = new PrizeAllocator(rnd);
        var tickets = new List<Ticket> { new Ticket(1), new Ticket(2) };
        var tiers = new List<PrizeTier>
        {
            new("G", 0.5m, 0.01m),
            new("S", 0.3m, 0.1m),
            new("T", 0.1m, 0.2m)
        };

        var result = allocator.AllocatePrizes(2m, tickets, tiers);
        Assert.NotNull(result);
        Assert.True(result.HouseProfit >= 0m);
    }
}