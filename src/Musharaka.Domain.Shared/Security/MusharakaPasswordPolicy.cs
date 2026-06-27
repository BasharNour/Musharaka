using System.Collections.Generic;
using System.Linq;

namespace Musharaka.Security;

/// <summary>
/// Single source of truth for Musharaka password rules (mirrors ASP.NET Identity configuration).
/// </summary>
public static class MusharakaPasswordPolicy
{
    public const int RequiredLength = 8;

    public const int RequiredUniqueChars = 1;

    public const bool RequireDigit = true;

    public const bool RequireUppercase = true;

    public const bool RequireLowercase = true;

    public const bool RequireNonAlphanumeric = true;

    public static MusharakaPasswordPolicyClientModel ToClientModel()
    {
        return new MusharakaPasswordPolicyClientModel(
            RequiredLength,
            RequireDigit,
            RequireUppercase,
            RequireLowercase,
            RequireNonAlphanumeric,
            RequiredUniqueChars);
    }

    public static MusharakaPasswordValidationResult Validate(string? password)
    {
        var errors = new List<string>();

        if (string.IsNullOrEmpty(password))
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequired);
            return new MusharakaPasswordValidationResult(false, errors);
        }

        if (password.Length < RequiredLength)
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordTooShort);
        }

        if (RequireDigit && !password.Any(char.IsDigit))
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequiresDigit);
        }

        if (RequireLowercase && !password.Any(char.IsLower))
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequiresLower);
        }

        if (RequireUppercase && !password.Any(char.IsUpper))
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequiresUpper);
        }

        if (RequireNonAlphanumeric && password.All(char.IsLetterOrDigit))
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequiresNonAlphanumeric);
        }

        if (RequiredUniqueChars > 0 && password.Distinct().Count() < RequiredUniqueChars)
        {
            errors.Add(MusharakaPasswordPolicyErrors.PasswordRequiresUniqueChars);
        }

        return new MusharakaPasswordValidationResult(errors.Count == 0, errors);
    }
}

public static class MusharakaPasswordPolicyErrors
{
    public const string PasswordRequired = "PasswordRequired";

    public const string PasswordTooShort = "PasswordTooShort";

    public const string PasswordRequiresDigit = "PasswordRequiresDigit";

    public const string PasswordRequiresLower = "PasswordRequiresLower";

    public const string PasswordRequiresUpper = "PasswordRequiresUpper";

    public const string PasswordRequiresNonAlphanumeric = "PasswordRequiresNonAlphanumeric";

    public const string PasswordRequiresUniqueChars = "PasswordRequiresUniqueChars";
}

public record MusharakaPasswordPolicyClientModel(
    int RequiredLength,
    bool RequireDigit,
    bool RequireUppercase,
    bool RequireLowercase,
    bool RequireNonAlphanumeric,
    int RequiredUniqueChars);

public record MusharakaPasswordValidationResult(bool IsValid, IReadOnlyList<string> ErrorKeys);
