using Bede.LotteryGame.Domain.Entities;
using Xunit;

namespace Bede.LotteryGame.Tests.Domain.Entities;

public class TicketTests
{
    [Fact]
    public void Constructor_Generates_Id_And_Assigns_PlayerId()
    {
        var ticket = new Ticket(5);
        Assert.Equal(5, ticket.PlayerId);
        Assert.NotEqual(Guid.Empty, ticket.TicketId);
    }

    [Fact]
    public void Constructor_Throws_On_Negative_PlayerId()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Ticket(-1));
    }
}