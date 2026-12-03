using System.Security.Claims;

namespace Studie_.Services;

public sealed record UserProfileDetails(
    string Name,
    string InstitutionName,
    string AlternateEmail,
    bool EmailNotificationsEnabled);

public sealed record ProfileUpdateResult(bool Succeeded, string? ErrorMessage = null);

public interface IUserProfileService
{
    Task<UserProfileDetails?> GetCurrentAsync(ClaimsPrincipal principal);

    Task<ProfileUpdateResult> UpdateCurrentAsync(
        ClaimsPrincipal principal,
        string? alternateEmail,
        bool emailNotificationsEnabled);
}
