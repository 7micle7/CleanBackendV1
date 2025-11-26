using CleanBackend.Application.Users.Commands;
using CleanBackend.Application.Users.Commands.CreateUser;
using CleanBackend.Application.Users.Commands.DeleteUser;
using CleanBackend.Application.Users.Dtos;
using CleanBackend.Application.Users.Queries.GetAllUsers;
using CleanBackend.Application.Users.Queries.GetUserById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanBackend.Api.Controllers;

// [Authorize]
[ApiController]
[Route("api/users")]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await mediator.Send(new GetUserByIdQuery(id));
        
        return user is null ? NotFound() : Ok(user);
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var result = await mediator.Send(new GetUsersQuery(page, pageSize, search));
        
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var id = await mediator.Send(new CreateUserCommand(request));
        
        return Ok(new { UserId = id });
    }
    
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserRequest request)
    {
        request.Id = id;
        var updated = await mediator.Send(new UpdateUserCommand(request));
        
        return updated ? Ok() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await mediator.Send(new DeleteUserCommand(id));
        
        return deleted ? Ok() : NotFound();
    }
}