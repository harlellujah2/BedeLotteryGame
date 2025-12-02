using Bede.LotteryGame.Domain.Entities;
using Bede.LotteryGame.Domain.ValueObjects;

namespace Bede.LotteryGame.Domain.Interfaces;

public interface IPrizeAllocator
{
    PrizeAllocationResult AllocatePrizes(
        decimal totalRevenue,
        IReadOnlyList<Ticket> allTickets,
        IReadOnlyList<PrizeTier> tiers);
}