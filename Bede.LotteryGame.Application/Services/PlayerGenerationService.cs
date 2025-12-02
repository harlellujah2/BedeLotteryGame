using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.Interfaces;
using Bede.LotteryGame.Domain.Entities;
using Microsoft.Extensions.Options;

namespace Bede.LotteryGame.Application.Services;

public class PlayerGenerationService
{
    private readonly LotteryConfig _config;
    private readonly IRandomProvider _randomProvider;

    public PlayerGenerationService(IOptions<LotteryConfig> options, IRandomProvider randomProvider)
    {
        if (options == null) throw new ArgumentNullException(nameof(options));
        _config = options.Value ?? throw new ArgumentException("Lottery configuration is missing.", nameof(options));
        _randomProvider = randomProvider ?? throw new ArgumentNullException(nameof(randomProvider));
    }

    public (List<Player> players, List<Ticket> tickets) GeneratePlayers(int humanTickets)
    {
        if (humanTickets < _config.MinTickets || humanTickets > _config.MaxTickets)
            throw new Exception(
                $"Human tickets must be between {_config.MinTickets} and {_config.MaxTickets} (you supplied {humanTickets}).");

        var totalPlayers = _randomProvider.Next(_config.MinPlayers, _config.MaxPlayers + 1);
        if (totalPlayers < 1)
            totalPlayers = 1;

        var cpuPlayers = Math.Max(0, totalPlayers - 1);

        List<Player> players = new();
        List<Ticket> tickets = new();

        var humanPlayer = new Player(humanTickets, _config.StartingBalance);
        players.Add(humanPlayer);

        for (var i = 0; i < humanTickets; i++)
        {
            var t = new Ticket(1);
            tickets.Add(t);
        }

        for (var cpuIndex = 0; cpuIndex < cpuPlayers; cpuIndex++)
        {
            var playerNumber = cpuIndex + 2;

            var cpuTicketCount = _randomProvider.Next(_config.MinTickets, _config.MaxTickets + 1);
            var cpuPlayer = new Player(cpuTicketCount, _config.StartingBalance);
            players.Add(cpuPlayer);

            for (var t = 0; t < cpuTicketCount; t++)
            {
                var ticket = new Ticket(playerNumber);
                tickets.Add(ticket);
            }
        }

        return (players, tickets);
    }
}