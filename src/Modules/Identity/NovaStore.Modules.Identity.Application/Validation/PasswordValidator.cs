using NovaStore.BuildingBlocks.Exceptions;

namespace NovaStore.Modules.Identity.Application.Validation;

public static class PasswordValidator
{
    public static void Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ValidationException("Password is required.");

        if (password.Length < 8 || password.Length > 128)
            throw new ValidationException("Password must be between 8 and 128 characters.");

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            throw new ValidationException(
                "Password must contain at least one letter and one digit.");
    }
}
