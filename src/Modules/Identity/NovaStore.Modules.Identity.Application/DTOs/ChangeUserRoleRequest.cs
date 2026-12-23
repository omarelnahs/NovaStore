using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Application.DTOs;

public sealed record ChangeUserRoleRequest(UserRole Role);
