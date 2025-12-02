using Bede.LotteryGame.Application.Interfaces;
using Bede.LotteryGame.Domain.Entities;
using Bede.LotteryGame.Domain.Interfaces;
using Bede.LotteryGame.Domain.ValueObjects;

namespace Bede.LotteryGame.Application.Services;

public class PrizeAllocator(IRandomProvider randomProvider) : IPrizeAllocator
{
    private readonly IRandomProvider _randomProvider = randomProvider ?? throw new ArgumentNullException(nameof(randomProvider));

    public PrizeAllocationResult AllocatePrizes(decimal totalRevenue, IReadOnlyList<Ticket> allTickets,
        IReadOnlyList<PrizeTier> tiers)
    {
        if (totalRevenue < 0m) throw new Exception("totalRevenue must be non-negative.");
        if (allTickets == null) throw new ArgumentNullException(nameof(allTickets));
        if (tiers == null) throw new ArgumentNullException(nameof(tiers));
        if (tiers.Count < 3) throw new Exception("Expected at least 3 prize tiers: Grand, Second, Third (in that order). ");

        List<Ticket> available = new(allTickets);
        Dictionary<PrizeTier, List<Ticket>> winnersByTier = new()
        {
            [tiers[0]] = new(),
            [tiers[1]] = new(),
            [tiers[2]] = new()
        };

        if (available.Count == 0)
            return new PrizeAllocationResult(winnersByTier, decimal.Round(totalRevenue, 2, MidpointRounding.ToEven));

        var totalCents = ToCentsFloor(totalRevenue);

        var grandCentsAllocated = FloorOfPercent(totalCents, 50m);
        var secondCentsAllocated = FloorOfPercent(totalCents, 30m);
        var thirdCentsAllocated = FloorOfPercent(totalCents, 10m);

        var centsRemainingFromPercentSplit =
            totalCents - (grandCentsAllocated + secondCentsAllocated + thirdCentsAllocated);

        var totalTickets = available.Count;
        var grandWinnersToPick = Math.Min(1, totalTickets);
        var secondWinnersToPick = (int)Math.Floor(totalTickets * 0.10m);
        var thirdWinnersToPick = (int)Math.Floor(totalTickets * 0.20m);

        if (grandWinnersToPick > 0)
        {
            var picked = PickRandom(available, grandWinnersToPick);
            winnersByTier[tiers[0]].AddRange(picked);
            RemoveSelected(available, picked);
        }

        secondWinnersToPick = Math.Min(secondWinnersToPick, available.Count);
        if (secondWinnersToPick > 0)
        {
            var picked = PickRandom(available, secondWinnersToPick);
            winnersByTier[tiers[1]].AddRange(picked);
            RemoveSelected(available, picked);
        }

        thirdWinnersToPick = Math.Min(thirdWinnersToPick, available.Count);
        if (thirdWinnersToPick > 0)
        {
            var picked = PickRandom(available, thirdWinnersToPick);
            winnersByTier[tiers[2]].AddRange(picked);
            RemoveSelected(available, picked);
        }

        long houseProfitCents = 0L;

        if (winnersByTier[tiers[0]].Count == 1)
        {
            var grandDistributedCents = grandCentsAllocated;
            var grandLeftover = grandCentsAllocated - grandDistributedCents;
            houseProfitCents += grandLeftover;
        }
        else
        {
            houseProfitCents += grandCentsAllocated;
        }

        var secondWinners = winnersByTier[tiers[1]].Count;
        if (secondWinners > 0)
        {
            var perWinnerSecond = secondCentsAllocated / secondWinners;
            var distributedSecond = perWinnerSecond * secondWinners;
            var leftoverSecond = secondCentsAllocated - distributedSecond;
            houseProfitCents += leftoverSecond;
        }
        else
        {
            houseProfitCents += secondCentsAllocated;
        }

        var thirdWinners = winnersByTier[tiers[2]].Count;
        if (thirdWinners > 0)
        {
            var perWinnerThird = thirdCentsAllocated / thirdWinners;
            var distributedThird = perWinnerThird * thirdWinners;
            var leftoverThird = thirdCentsAllocated - distributedThird;
            houseProfitCents += leftoverThird;
        }
        else
        {
            houseProfitCents += thirdCentsAllocated;
        }

        houseProfitCents += centsRemainingFromPercentSplit;

        var resultWinners = new Dictionary<PrizeTier, List<Ticket>>
        {
            [tiers[0]] = winnersByTier[tiers[0]],
            [tiers[1]] = winnersByTier[tiers[1]],
            [tiers[2]] = winnersByTier[tiers[2]]
        };

        var houseProfit = FromCents(houseProfitCents);

        return new PrizeAllocationResult(resultWinners, houseProfit);
    }

    private List<Ticket> PickRandom(List<Ticket> source, int count)
    {
        if (source == null) throw new ArgumentNullException(nameof(source));
        if (count <= 0) return new List<Ticket>();
        return _randomProvider.ChooseMany(source, count);
    }

    private void RemoveSelected(List<Ticket> available, List<Ticket> picked)
    {
        if (picked.Count == 0) return;
        HashSet<Guid> pickedIds = new(picked.Select(t => t.TicketId));
        available.RemoveAll(t => pickedIds.Contains(t.TicketId));
    }

    private static long ToCentsFloor(decimal amount)
    {
        if (amount <= 0m) return 0L;
        return (long)Math.Floor(amount * 100m);
    }

    private static decimal FromCents(long cents)
    {
        return cents / 100m;
    }

    private static long FloorOfPercent(long totalCents, decimal percent)
    {
        if (percent <= 0m) return 0L;
        decimal multiplied = totalCents * (percent / 100m);
        return (long)Math.Floor(multiplied);
    }
}
