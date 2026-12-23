using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Identity.Application.DTOs;

public sealed record RefreshTokenRequest(
    [Required]
    string RefreshToken
);
