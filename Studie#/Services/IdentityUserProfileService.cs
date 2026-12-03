using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Studie_.Data;
using Studie_.Models;

namespace Studie_.Services;

public sealed class IdentityUserProfileService(
    UserManager<InstitutionUsers> userManager,
    ApplicationDbContext dbContext) : IUserProfileService
{
    public async Task<UserProfileDetails?> GetCurrentAsync(ClaimsPrincipal principal)
    {
        var user = await userManager.GetUserAsync(principal);
        if (user is null)
        {
            return null;
        }

        var institutionName = await dbContext.Institutions
            .AsNoTracking()
            .Where(institution => institution.Id == user.InstitutionId)
            .Select(institution => institution.Name)
            .FirstOrDefaultAsync();

        var name = string.IsNullOrWhiteSpace(user.Name)
            ? user.UserName ?? "Unknown user"
            : user.Name;

        return new UserProfileDetails(
            name,
            institutionName ?? "Unknown institution",
            user.AlternateEmail,
            user.EmailNotificationsEnabled);
    }

    public async Task<ProfileUpdateResult> UpdateCurrentAsync(ClaimsPrincipal principal, string? alternateEmail, bool emailNotificationsEnabled)
    {
        var normalizedAlternateEmail = alternateEmail?.Trim() ?? string.Empty;
        if (!string.IsNullOrEmpty(normalizedAlternateEmail) &&
            !new EmailAddressAttribute().IsValid(normalizedAlternateEmail))
        {
            return new ProfileUpdateResult(false, "Enter a valid email address.");
        }

        var user = await userManager.GetUserAsync(principal);
        if (user is null)
        {
            return new ProfileUpdateResult(false, "Could not identify the signed-in user. Please sign in again.");
        }

        user.AlternateEmail = normalizedAlternateEmail;
        user.EmailNotificationsEnabled = emailNotificationsEnabled;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return new ProfileUpdateResult(false, string.Join(" ", result.Errors.Select(error => error.Description)));
        }

        return new ProfileUpdateResult(true);
    }
}
