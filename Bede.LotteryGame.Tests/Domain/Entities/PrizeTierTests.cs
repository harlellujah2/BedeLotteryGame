using Bede.LotteryGame.Domain.Entities;
using Xunit;

namespace Bede.LotteryGame.Tests.Domain.Entities;

public class PrizeTierTests
{
    [Fact]
    public void Constructor_Validates_Name_And_Percentages()
    {
        Assert.Throws<ArgumentException>(() => new PrizeTier(string.Empty, 0.5m, 0.1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PrizeTier("X", -0.1m, 0.1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PrizeTier("X", 0.1m, -0.1m));

        var tier = new PrizeTier("Valid", 0.333333m, 0.2m);
        Assert.Equal("Valid", tier.Name);
        Assert.Equal(decimal.Round(0.333333m, 4, MidpointRounding.ToEven), tier.RevenuePercentage);
    }
}
