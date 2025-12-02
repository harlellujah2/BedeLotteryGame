using Bede.LotteryGame.Application.Configuration;
using Bede.LotteryGame.Application.DTOs;
using Microsoft.Extensions.Options;

namespace Bede.LotteryGame.Application.UseCases;

public class LotteryGameSession
{
    private readonly LotteryConfig _config;
    private readonly RunLotteryGameUseCase _runUseCase;
    private decimal _humanBalance;

    public LotteryGameSession(RunLotteryGameUseCase runUseCase, IOptions<LotteryConfig> options)
    {
        _runUseCase = runUseCase ?? throw new ArgumentNullException(nameof(runUseCase));
        if (options == null) throw new ArgumentNullException(nameof(options));
        _config = options.Value ?? throw new ArgumentException("Lottery configuration is missing.", nameof(options));
        _humanBalance = _config.StartingBalance;
    }

    public decimal HumanBalance => _humanBalance;
    public decimal TicketPrice => _config.TicketPrice;
    public int MinTickets => _config.MinTickets;
    public int MaxTickets => _config.MaxTickets;

    public LotteryResultDto PlayRound(int ticketCount)
    {
        if (ticketCount < _config.MinTickets || ticketCount > _config.MaxTickets)
            throw new Exception(
                $"You must purchase between {_config.MinTickets} and {_config.MaxTickets} tickets.");

        var cost = ticketCount * _config.TicketPrice;
        if (cost > _humanBalance)
            throw new Exception(
                $"Insufficient balance. You need ${cost:F2} but only have ${_humanBalance:F2}.");

        _humanBalance -= cost;

        var result = _runUseCase.Run(ticketCount);

        var humanResult = result.Players.FirstOrDefault(p => p.PlayerId == 1);
        if (humanResult != null)
        {
            _humanBalance += humanResult.TotalWinnings;
        }

        return result;
    }

    public void Reset()
    {
        _humanBalance = _config.StartingBalance;
    }
}
