using System.ComponentModel.DataAnnotations;

namespace NovaStore.Modules.Identity.Application.DTOs;

public sealed record RegisterRequest(
    [Required]
    [StringLength(256)]
    string Email,

    [Required]
    [StringLength(128, MinimumLength = 8)]
    string Password,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string FirstName,

    [Required]
    [StringLength(100, MinimumLength = 1)]
    string LastName
);
