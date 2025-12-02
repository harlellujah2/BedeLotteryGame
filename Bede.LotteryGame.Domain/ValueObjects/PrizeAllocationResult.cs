using System.Collections.ObjectModel;
using Bede.LotteryGame.Domain.Entities;

namespace Bede.LotteryGame.Domain.ValueObjects;

public sealed class PrizeAllocationResult
{
    public PrizeAllocationResult(IDictionary<PrizeTier, List<Ticket>> winnersByTier, decimal houseProfit)
    {
        if (winnersByTier is null) throw new ArgumentNullException(nameof(winnersByTier));

        Dictionary<PrizeTier, IReadOnlyList<Ticket>> dict = new();
        foreach (var kvp in winnersByTier)
        {
            var tier = kvp.Key ?? throw new ArgumentException("PrizeTier key cannot be null.", nameof(winnersByTier));
            var list = kvp.Value;

            var copy = new ReadOnlyCollection<Ticket>(list.ToList());
            dict[tier] = copy;
        }

        WinnersByTier = new ReadOnlyDictionary<PrizeTier, IReadOnlyList<Ticket>>(dict);
        HouseProfit = decimal.Round(houseProfit, 2, MidpointRounding.ToEven);
    }

    public IReadOnlyDictionary<PrizeTier, IReadOnlyList<Ticket>> WinnersByTier { get; }
    public decimal HouseProfit { get; }
}