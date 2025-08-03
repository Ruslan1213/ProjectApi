using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Models.Commands;
using Project.Application.Models.Queries;
using Project.Domain.Models;
using ProjectApi.Models.Requests;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettingsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSettings([FromBody] CreateAccountSettingRequest settings)
        {
            var result = await _mediator.SendCommandAsync<CreateAcountSettingsCommand, AccountSettingDto>(
                new CreateAcountSettingsCommand(
                    settings.UserId,
                    settings.Language,
                    settings.Theme));

            return CreatedAtAction(nameof(CreateSettings), result);
        }

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<AccountSettingDto?>> GetProjectById(
            [RegularExpression(@"^[0-9a-fA-F]{24}$", ErrorMessage = "Id must be a 24-digit hex string")]
            string id)
        {
            var settings = await _mediator.SendQueryAsync<GetByIdAccountSettingsQuery, AccountSettingDto?>(
                new GetByIdAccountSettingsQuery(id));

            return Ok(settings);
        }

        [HttpPut()]
        public async Task<IActionResult> UpdateProject([FromBody] UpdateAccountSettingRequest updatedSettings)
        {
            var result = await _mediator.SendCommandAsync<UpdateAcountSettingsCommand, AccountSettingDto>(
                new UpdateAcountSettingsCommand(
                    updatedSettings.Id,
                    updatedSettings.UserId,
                    updatedSettings.Language,
                    updatedSettings.Theme));

            return Ok(result);
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> DeleteProject(
            [RegularExpression(@"^[0-9a-fA-F]{24}$", ErrorMessage = "Id must be a 24-digit hex string")]
            string id)
        {
            var result = await _mediator.SendCommandAsync<DeleteAcountSettingsCommand, bool>(
                new DeleteAcountSettingsCommand(id));

            return Ok(result);
        }
    }
}
