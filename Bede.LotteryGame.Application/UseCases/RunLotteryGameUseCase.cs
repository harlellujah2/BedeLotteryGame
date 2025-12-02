using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.DTOs;
using Bede.LotteryGame.Application.Services;
using Bede.LotteryGame.Domain.Entities;
using Bede.LotteryGame.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace Bede.LotteryGame.Application.UseCases;

public class RunLotteryGameUseCase
{
    private readonly LotteryConfig _config;
    private readonly PlayerGenerationService _playerGenerationService;
    private readonly IPrizeAllocator _prizeAllocator;

    public RunLotteryGameUseCase(
        PlayerGenerationService playerGenerationService,
        IPrizeAllocator prizeAllocator,
        IOptions<LotteryConfig> options)
    {
        _playerGenerationService =
            playerGenerationService ?? throw new ArgumentNullException(nameof(playerGenerationService));
        _prizeAllocator = prizeAllocator ?? throw new ArgumentNullException(nameof(prizeAllocator));
        if (options == null) throw new ArgumentNullException(nameof(options));
        _config = options.Value ?? throw new ArgumentException("Lottery configuration is missing.", nameof(options));
    }

    public LotteryResultDto Run(int humanTickets)
    {
        var (players, tickets) = _playerGenerationService.GeneratePlayers(humanTickets);

        if (players == null || players.Count == 0)
            throw new Exception("Player generation returned no players.");

        var totalRevenue = tickets.Count * _config.TicketPrice;

        var domainTiers = _config.PrizeTiers
            .Select(dto => new PrizeTier(dto.Name, dto.RevenuePercentage, dto.WinningTicketPercentage)).ToList();

        var allocation = _prizeAllocator.AllocatePrizes(totalRevenue, tickets, domainTiers);

        var totalCents = ToCentsFloor(totalRevenue);

        var grandCentsAllocated = FloorOfPercent(totalCents, 50m);
        var secondCentsAllocated = FloorOfPercent(totalCents, 30m);
        var thirdCentsAllocated = FloorOfPercent(totalCents, 10m);

        if (allocation.WinnersByTier.TryGetValue(domainTiers[0], out var grandWinners) && grandWinners.Count == 1)
        {
            var awardCents = grandCentsAllocated;
            var award = FromCents(awardCents);
            foreach (var ticket in grandWinners)
            {
                var player = GetPlayerForTicket(players, ticket);
                player.AddWinnings(award);
                player.IncrementWinningTicketCount();
            }
        }

        if (allocation.WinnersByTier.TryGetValue(domainTiers[1], out var secondWinners) && secondWinners.Count > 0)
        {
            var winners = secondWinners.Count;
            var perWinnerCents = secondCentsAllocated / winners;
            var perWinner = FromCents(perWinnerCents);
            foreach (var ticket in secondWinners)
            {
                var player = GetPlayerForTicket(players, ticket);
                player.AddWinnings(perWinner);
                player.IncrementWinningTicketCount();
            }
        }

        if (allocation.WinnersByTier.TryGetValue(domainTiers[2], out var thirdWinners) && thirdWinners.Count > 0)
        {
            var winners = thirdWinners.Count;
            var perWinnerCents = thirdCentsAllocated / winners;
            var perWinner = FromCents(perWinnerCents);
            foreach (var ticket in thirdWinners)
            {
                var player = GetPlayerForTicket(players, ticket);
                player.AddWinnings(perWinner);
                player.IncrementWinningTicketCount();
            }
        }

        List<PlayerResultDto> playersResult = new();
        for (var i = 0; i < players.Count; i++)
        {
            var p = players[i];
            var dto = new PlayerResultDto
            {
                PlayerId = i + 1,
                WinningTicketCount = p.WinningTicketCount,
                TotalWinnings = p.TotalWinnings,
                Balance = p.Balance,
                TicketsPurchased = p.TicketCount
            };
            playersResult.Add(dto);
        }

        Dictionary<string, List<WinnerDetailDto>> winnersByTierDto = new();

        for (int tierIndex = 0; tierIndex < domainTiers.Count; tierIndex++)
        {
            var tier = domainTiers[tierIndex];
            if (!allocation.WinnersByTier.TryGetValue(tier, out var winners) || winners.Count == 0)
                continue;

            decimal prizePerTicket = 0m;

            if (tierIndex == 0)
            {
                prizePerTicket = FromCents(grandCentsAllocated);
            }
            else if (tierIndex == 1)
            {
                prizePerTicket = winners.Count > 0 ? FromCents(secondCentsAllocated / winners.Count) : 0m;
            }
            else if (tierIndex == 2)
            {
                prizePerTicket = winners.Count > 0 ? FromCents(thirdCentsAllocated / winners.Count) : 0m;
            }

            Dictionary<int, WinnerDetailDto> winnerDetails = new();
            foreach (var ticket in winners)
            {
                var playerId = ticket.PlayerId;
                if (!winnerDetails.ContainsKey(playerId))
                {
                    winnerDetails[playerId] = new WinnerDetailDto
                    {
                        PlayerId = playerId,
                        WinningTicketsInTier = 0,
                        PrizePerTicket = prizePerTicket
                    };
                }
                winnerDetails[playerId].WinningTicketsInTier++;
            }

            winnersByTierDto[tier.Name] = winnerDetails.Values.OrderBy(w => w.PlayerId).ToList();
        }

        var result = new LotteryResultDto
        {
            Players = playersResult,
            HouseProfit = allocation.HouseProfit,
            CpuPlayerCount = players.Count - 1,
            TotalRevenue = totalRevenue,
            WinnersByTier = winnersByTierDto
        };

        return result;
    }

    private static Player GetPlayerForTicket(List<Player> players, Ticket ticket)
    {
        if (players == null) throw new ArgumentNullException(nameof(players));
        if (ticket == null) throw new ArgumentNullException(nameof(ticket));

        var playerNumber = ticket.PlayerId;
        if (playerNumber < 1 || playerNumber > players.Count)
            throw new Exception($"Ticket refers to unknown player id {playerNumber}.");

        return players[playerNumber - 1];
    }

    private static long ToCentsFloor(decimal amount)
    {
        if (amount <= 0m)
            return 0L;
        return (long)Math.Floor(amount * 100m);
    }

    private static decimal FromCents(long cents)
    {
        return cents / 100m;
    }

    private static long FloorOfPercent(long totalCents, decimal percent)
    {
        if (percent <= 0m)
            return 0L;
        var multiplied = totalCents * (percent / 100m);
        return (long)Math.Floor(multiplied);
    }
}