using Moq;
using UserSubscribtions.Domain.Interfaces.Repositories;
using UserSubscribtions.Domain.Models;
using UserSubscriptions.Application.Handlers.Queries;
using UserSubscriptions.Application.Models.Queries;

namespace Test.Project;
public class GetSubscriptionByIdQueryHandlerTests
{
    private readonly Mock<IRepository<Subscription>> _subscriptionRepositoryMock;
    private readonly GetSubscriptionByIdQueryHandler _handler;

    public GetSubscriptionByIdQueryHandlerTests()
    {
        _subscriptionRepositoryMock = new Mock<IRepository<Subscription>>();
        _handler = new GetSubscriptionByIdQueryHandler(_subscriptionRepositoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_SubscriptionExists_ReturnsSubscriptionDto()
    {
        // Arrange
        var subscriptionId = 1;
        var subscription = new Subscription
        {
            Id = subscriptionId,
            Type = "Premium",
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddMonths(1)
        };

        _subscriptionRepositoryMock
            .Setup(x => x.GetByIdAsync(subscriptionId))
            .ReturnsAsync(subscription);

        var query = new GetSubscriptionByIdQuery(subscriptionId);

        // Act
        var result = await _handler.HandleAsync(query);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(subscription.Id, result.Id);
        Assert.Equal(subscription.Type, result.Type);
        Assert.Equal(subscription.StartDate, result.StartDate);
        Assert.Equal(subscription.EndDate, result.EndDate);
    }
}
