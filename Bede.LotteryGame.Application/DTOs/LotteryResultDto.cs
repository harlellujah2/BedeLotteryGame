namespace Bede.LotteryGame.Application.DTOs;

public class LotteryResultDto
{
    public List<PlayerResultDto> Players { get; set; } = new();
    public decimal HouseProfit { get; set; }
    public int CpuPlayerCount { get; set; }
    public decimal TotalRevenue { get; set; }
    public Dictionary<string, List<WinnerDetailDto>> WinnersByTier { get; set; } = new();
}