using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Identity.Application.DTOs;

public sealed record LogoutRequest(
    [Required]
    string RefreshToken
);
