using NovaStore.Modules.Identity.Application.DTOs;
using NovaStore.Modules.Identity.Domain.Entities;

namespace NovaStore.Modules.Identity.Application.Features;

internal static class IdentityMappings
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Role,
            user.IsActive,
            user.CreatedAtUtc,
            user.UpdatedAtUtc);
    }
}
