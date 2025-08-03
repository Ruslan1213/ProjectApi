using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using UserSubscribtions.Models.Requests;
using UserSubscriptions.Application.Models.Commands;
using UserSubscriptions.Application.Models.Queries;

namespace UserSubscribtions.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var result = await _mediator
                .SendQueryAsync<GetUserByIdQuery, UserDto?>(new GetUserByIdQuery(id));

            return Ok(result);
        }


        [HttpGet("existence/{id}")]
        public async Task<IActionResult> GetExistUserState(int id)
        {
            var result = await _mediator
                .SendQueryAsync<GetUserExistenceByIdQuery, bool>(new GetUserExistenceByIdQuery(id));

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserRequest user)
        {
            var result = await _mediator
                .SendCommandAsync<CreateUserCommand, CreateUserDto>(
                new CreateUserCommand(user.Name, user.Email, user.SubscriptionId));

            return Ok(result);
        }

        [HttpPut()]
        public async Task<IActionResult> UpdateUser(UpdateUserRequest user)
        {
            var result = await _mediator
                .SendCommandAsync<UpdateUserCommand, UserDto>(
                    new UpdateUserCommand(user.Id, user.Name, user.Email, user.SubscriptionId));

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _mediator
                .SendCommandAsync<DeleteUserCommand, bool>(
                new DeleteUserCommand(id));

            return Ok(result);
        }

        [HttpGet("super-subscriptions")]
        public async Task<IActionResult> GetSuperSubscribers([FromQuery] params int[] userIds)
        {
            var superUsers = await _mediator.SendQueryAsync<GetUserIdsByTypeQuery, int[]>(
                new GetUserIdsByTypeQuery("Super", [.. userIds]));

            return Ok(superUsers);
        }
    }
}
