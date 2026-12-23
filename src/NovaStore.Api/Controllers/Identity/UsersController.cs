using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaStore.BuildingBlocks.Authorization;
using NovaStore.BuildingBlocks.Pagination;
using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Application.Features.Users;
using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Api.Controllers.Identity;

[ApiController]
[Route("api/users")]
[Authorize(Roles = RoleNames.Admin)]
public sealed class UsersController : ControllerBase
{
    private readonly GetUsersHandler _getUsersHandler;
    private readonly GetUserByIdHandler _getUserByIdHandler;
    private readonly ChangeUserRoleHandler _changeUserRoleHandler;
    private readonly ChangeUserStatusHandler _changeUserStatusHandler;
    private readonly ICurrentUser _currentUser;

    public UsersController(
        GetUsersHandler getUsersHandler,
        GetUserByIdHandler getUserByIdHandler,
        ChangeUserRoleHandler changeUserRoleHandler,
        ChangeUserStatusHandler changeUserStatusHandler,
        ICurrentUser currentUser)
    {
        _getUsersHandler = getUsersHandler;
        _getUserByIdHandler = getUserByIdHandler;
        _changeUserRoleHandler = changeUserRoleHandler;
        _changeUserStatusHandler = changeUserStatusHandler;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] UserRole? role = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _getUsersHandler.HandleAsync(
            new GetUsersQuery(page, pageSize, role, isActive, search),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _getUserByIdHandler.HandleAsync(
            new GetUserByIdQuery(id),
            cancellationToken);

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPatch("{id:guid}/role")]
    public async Task<ActionResult<UserDto>> ChangeRole(
        Guid id,
        [FromBody] ChangeUserRoleRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _changeUserRoleHandler.HandleAsync(
            new ChangeUserRoleCommand(id, request.Role, _currentUser.UserId),
            cancellationToken);

        return Ok(user);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<UserDto>> ChangeStatus(
        Guid id,
        [FromBody] ChangeUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _changeUserStatusHandler.HandleAsync(
            new ChangeUserStatusCommand(id, request.IsActive, _currentUser.UserId),
            cancellationToken);

        return Ok(user);
    }
}
