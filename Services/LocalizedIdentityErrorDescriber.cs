using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace TheSilhouette.Services;

// Behoudt de Identity-foutcodes en vertaalt de gebruikersmeldingen.
public sealed class LocalizedIdentityErrorDescriber(IStringLocalizer<SharedResource> localizer) : IdentityErrorDescriber
{
    public override IdentityError DuplicateEmail(string email)
        => new() { Code = nameof(DuplicateEmail), Description = localizer["IdentityDuplicateEmail"].Value };

    public override IdentityError DuplicateUserName(string userName)
        => new() { Code = nameof(DuplicateUserName), Description = localizer["IdentityDuplicateUserName"].Value };

    public override IdentityError PasswordTooShort(int length)
        => new() { Code = nameof(PasswordTooShort), Description = localizer["IdentityPasswordTooShort", length].Value };

    public override IdentityError PasswordRequiresDigit()
        => new() { Code = nameof(PasswordRequiresDigit), Description = localizer["IdentityPasswordDigit"].Value };

    public override IdentityError PasswordRequiresUpper()
        => new() { Code = nameof(PasswordRequiresUpper), Description = localizer["IdentityPasswordUpper"].Value };

    public override IdentityError PasswordRequiresLower()
        => new() { Code = nameof(PasswordRequiresLower), Description = localizer["IdentityPasswordLower"].Value };

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = localizer["IdentityPasswordSymbol"].Value };

    public override IdentityError PasswordMismatch()
        => new() { Code = nameof(PasswordMismatch), Description = localizer["IdentityPasswordMismatch"].Value };

    public override IdentityError InvalidToken()
        => new() { Code = nameof(InvalidToken), Description = localizer["IdentityInvalidToken"].Value };

}
