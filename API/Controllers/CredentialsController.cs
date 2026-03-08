using API.Domain.Entities;
using API.Infrastructure.Interfaces;
using Common.Models;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/credentials")]
public class CredentialsController(
    ICredentialService service,
    IPasswordEncryptor passwordEncryptor) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var credentials = await service.GetAllAsync(cancellationToken);
        var dtos = credentials.Select(c => new CredentialDto
        {
            Id = c.Id,
            Title = c.Title,
            Login = c.Login,
            Password = passwordEncryptor.Decrypt(c.EncryptedPassword),
            
            GroupId = c.GroupId,
        }).ToList();
        return Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var credential = await service.GetByIdAsync(id, cancellationToken);
        if (credential is null)
            return NotFound();

        var dto = new CredentialDto
        {
            Id = credential.Id,
            Title = credential.Title,
            Login = credential.Login,
            Password = passwordEncryptor.Decrypt(credential.EncryptedPassword),
            
            GroupId = credential.GroupId,
        };

        return Ok(dto);
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CredentialDto dto, CancellationToken cancellationToken)
    {
        var credential = new Credential
        {
            Id = dto.Id,
            Title = dto.Title,
            Login = dto.Login,
            EncryptedPassword = passwordEncryptor.Encrypt(dto.Password),
            
            GroupId = dto.GroupId,
        };
        var created = await service.CreateAsync(credential, cancellationToken);

        if (created is null)
            return BadRequest();

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CredentialDto dto, CancellationToken cancellationToken)
    {
        var credential = new Credential
        {
            Id = dto.Id,
            Title = dto.Title,
            Login = dto.Login,
            EncryptedPassword = passwordEncryptor.Encrypt(dto.Password),
            
            GroupId = dto.GroupId,
        };
        var updated = await service.UpdateAsync(credential, cancellationToken);

        return updated ? NoContent() : BadRequest();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var delete = await service.DeleteAsync(id, cancellationToken);

        return delete ? NoContent() : BadRequest();
    }
}