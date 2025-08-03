using Common.Mediator.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Project.Application.Models.Commands;
using Project.Application.Models.Queries;
using Project.Domain.Models;
using ProjectApi.Models.Requests;
using System.ComponentModel.DataAnnotations;

namespace ProjectApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest project)
        {
            var result = await _mediator.SendCommandAsync<CreateProjectCommand, ProjectDto>(new CreateProjectCommand(
                project.UserId,
                project.Name!,
                project.Charts?.Select(
                    x => new CreateChartsCommand(x.Symbol!, x.Timeframe!,
                        x.Indicators?.Select(indicators =>
                            new CreateIndicatorCommand(indicators.Name!, indicators.Parameters!))))));

            return CreatedAtAction(nameof(CreateProject), project);
        }

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<ProjectDto?>> GetProjectById(
            [RegularExpression(@"^[0-9a-fA-F]{24}$", ErrorMessage = "Id must be a 24-digit hex string")]
            string id)
        {
            var result = await _mediator
                .SendQueryAsync<GetByIdProjectQuery, ProjectDto?>(new GetByIdProjectQuery(id));

            return Ok(result);
        }

        [HttpPut()]
        public async Task<IActionResult> UpdateProject([FromBody] UpdateProjectRequest updatedProject)
        {
            var result = await _mediator.SendCommandAsync<UpdateProjectCommand, ProjectDto>(new UpdateProjectCommand(
                updatedProject.Id!,
                updatedProject.UserId,
                updatedProject.Name!,
                updatedProject.Charts?.Select(
                    x => new CreateChartsCommand(x.Symbol!, x.Timeframe!,
                        x.Indicators?.Select(indicators =>
                            new CreateIndicatorCommand(indicators.Name!, indicators.Parameters!))))));

            return Ok(result);

        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> DeleteProject(
            [RegularExpression(@"^[0-9a-fA-F]{24}$", ErrorMessage = "Id must be a 24-digit hex string")]
            string id)
        {
            var result = await _mediator
                .SendCommandAsync<DeleteProjectCommand, bool>(new DeleteProjectCommand(id));

            return Ok(result);
        }

        [HttpGet("top-indicators/super")]
        public async Task<IActionResult> GetTopIndicatorsForSuper()
        {
            var result = await _mediator
                    .SendQueryAsync<TopIndicatorQuery,
                        IEnumerable<TopIndicatorQueryResult>>(new TopIndicatorQuery());

            return Ok(result);
        }
    }
}
