using API.Domain.Entities;
using API.Infrastructure.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/credentials/groups")]
public class CredentialGroupsController(ICredentialGroupService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool includeCredentials = false,
        CancellationToken cancellationToken = default)
    {
        var groups = await service.GetAllAsync(includeCredentials, cancellationToken);

        var dtos = groups.Select(g => new CredentialGroupDto
        {
            Id = g.Id,
            Environment = g.Environment,
            EnvironmentUrl = g.EnvironmentUrl,
            Credentials = includeCredentials
                ? g.Credentials.Select(c => new CredentialDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Login = c.Login,
                    Password = string.Empty,
                    GroupId = c.GroupId
                }).ToList()
                : []
        }).ToList();

        return Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromQuery] bool includeCredentials = false, 
        CancellationToken cancellationToken = default)
    {
        var group = await service.GetByIdAsync(id, includeCredentials, cancellationToken);

        if (group is null)
            return NotFound();

        var dto = new CredentialGroupDto
        {
            Id = group.Id,
            Environment = group.Environment,
            EnvironmentUrl = group.EnvironmentUrl,
            Credentials = group.Credentials.Select(c => new CredentialDto
            {
                Id = c.Id,
                Title = c.Title,
                Login = c.Login,
                Password = string.Empty,
                GroupId = c.GroupId
            }).ToList()
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CredentialGroupDto dto, CancellationToken cancellationToken = default)
    {
        var group = new CredentialGroup
        {
            Id = dto.Id,
            Environment = dto.Environment,
            EnvironmentUrl = dto.EnvironmentUrl
        };

        var created = await service.CreateAsync(group, cancellationToken);
        if (created is null)
            return BadRequest();

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, dto);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CredentialGroupDto dto, CancellationToken cancellationToken = default)
    {
        if (id != dto.Id)
            return BadRequest();

        var group = new CredentialGroup
        {
            Id = dto.Id,
            Environment = dto.Environment,
            EnvironmentUrl = dto.EnvironmentUrl
        };

        var updated = await service.UpdateAsync(group, cancellationToken);
        return updated ? NoContent() : BadRequest();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
