using NovaStore.Modules.Identity.Domain.Enums;

namespace NovaStore.Modules.Identity.Application.Interfaces.Repositories;

public sealed record UserListFilter(
    int Page = 1,
    int PageSize = 20,
    UserRole? Role = null,
    bool? IsActive = null,
    string? Search = null
);
