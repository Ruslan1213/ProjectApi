using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UserSubscribtions.Models.Requests;
using UserSubscriptions.Application.Models.Commands;
using UserSubscriptions.Application.Models.Queries;

namespace UserApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SubscriptionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SubscriptionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSubscription(int id)
    {
        var subscription = await _mediator
                .SendQueryAsync<GetSubscriptionByIdQuery, SubscriptionDto?>(new GetSubscriptionByIdQuery(id));

        return Ok(subscription);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSubscription(CreateSubscriptionRequest subscription)
    {
        var result = await _mediator
                .SendCommandAsync<CreateSubscriptionCommand, CreateSubscriptionDto>(
                new CreateSubscriptionCommand(subscription.Type, subscription.StartDate, subscription.EndDate));

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSubscription(UpdateSubscriptionRequest subscription)
    {
        var result = await _mediator
                .SendCommandAsync<UpdateSubscriptionCommand, SubscriptionDto>(
                new UpdateSubscriptionCommand(subscription.Id,
                subscription.Type, subscription.StartDate, subscription.EndDate));

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSubscription(int id)
    {
        var result = await _mediator
                .SendCommandAsync<DeleteSubscriptionCommand, bool>(
                new DeleteSubscriptionCommand(id));

        return Ok();

    }
}
