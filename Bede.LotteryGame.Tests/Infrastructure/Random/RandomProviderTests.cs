using Bede.LotteryGame.Application.Interfaces;
using Bede.LotteryGame.Infrastructure.Random;
using Xunit;

namespace Bede.LotteryGame.Tests.Infrastructure.Random;

public class RandomProviderTests
{
    [Fact]
    public void Next_Returns_Value_In_Expected_Range()
    {
        IRandomProvider randomProvider = new RandomProvider(123);
        var randomValue = randomProvider.Next(0, 10);
        Assert.InRange(randomValue, 0, 9);
    }

    [Fact]
    public void ChooseOne_Selects_An_Item_From_The_Candidates()
    {
        IRandomProvider randomProvider = new RandomProvider(123);
        var candidates = new List<int> { 1, 2, 3 };
        var selectedItem = randomProvider.ChooseOne(candidates);
        Assert.Contains(selectedItem, candidates);
    }

    [Fact]
    public void ChooseMany_Selects_Specified_Number_Without_Duplicates()
    {
        IRandomProvider randomProvider = new RandomProvider(123);
        var candidates = new List<int> { 1, 2, 3, 4, 5 };
        var selectedItems = randomProvider.ChooseMany(candidates, 3);
        Assert.Equal(3, selectedItems.Count);
        Assert.Equal(selectedItems.Count, new HashSet<int>(selectedItems).Count);
    }
}