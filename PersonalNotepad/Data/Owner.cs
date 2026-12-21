using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace PersonalNotepad.Data;

public static class Owner
{
    // Authorize by immutable Identity ID, never by a visitor-supplied email.
    public const string Id = "personal-notepad-owner";

    public static async Task InitializeAsync(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (await users.FindByIdAsync(Id) is not null)
            return;

        if (await db.Users.AnyAsync())
            throw new InvalidOperationException("Review existing Identity accounts before provisioning the owner.");

        var email = configuration["Owner:Email"]?.Trim();
        var password = configuration["Owner:InitialPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("First startup requires Owner__Email and Owner__InitialPassword.");

        var result = await users.CreateAsync(new ApplicationUser
        {
            Id = Id, Email = email, UserName = email, EmailConfirmed = true
        }, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Owner setup failed: " +
                string.Join(", ", result.Errors.Select(error => error.Code)));
    }
}
