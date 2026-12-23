using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Identity.Application.DTOs;

public sealed record LoginRequest(
    [Required]
    string Email,

    [Required]
    string Password
);
