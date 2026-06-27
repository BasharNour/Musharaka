using Microsoft.AspNetCore.Identity;
using Musharaka.Security;

namespace Musharaka.Security;

public static class MusharakaIdentityPasswordConfigurator
{
    public static void Configure(IdentityOptions options)
    {
        options.Password.RequiredLength = MusharakaPasswordPolicy.RequiredLength;
        options.Password.RequireDigit = MusharakaPasswordPolicy.RequireDigit;
        options.Password.RequireUppercase = MusharakaPasswordPolicy.RequireUppercase;
        options.Password.RequireLowercase = MusharakaPasswordPolicy.RequireLowercase;
        options.Password.RequireNonAlphanumeric = MusharakaPasswordPolicy.RequireNonAlphanumeric;
        options.Password.RequiredUniqueChars = MusharakaPasswordPolicy.RequiredUniqueChars;
    }
}
