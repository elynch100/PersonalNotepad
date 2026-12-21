# Personal Notepad

A single-owner Blazor app for .NET 10 and SQL Server. The dashboard shows the latest 30 entries. Dates are stored in UTC and displayed in the browser’s time zone.

## First deployment

1. Enable HTTPS. Back up the target database and use a dedicated empty database for the first installation. The app applies EF Core migrations on startup, so the database login needs schema permissions when migrations are pending.
2. In the host's runtime environment settings, keep `ConnectionStrings__DefaultConnection` and set `Owner__Email` and `Owner__InitialPassword`. Use a unique password with 14 or more characters including uppercase, lowercase, a number and punctuation. Keep secrets out of source control.
3. Deploy `PersonalNotepad/PersonalNotepad.csproj`. On first startup the app creates the owner through ASP.NET Core Identity. If other accounts already exist without the owner, startup stops for manual review.
4. Sign in over HTTPS. Change your password and remove the initial password from the host's settings. Restart and verify sign-in. Changing the environment variable cannot reset an existing account. Email recovery is unavailable.
5. Save a non-sensitive test entry and refresh. Sign out and verify that visiting the home page requires login.

## Local development

From `PersonalNotepad/`, configure the same settings using a separate development database and ASP.NET Core user secrets (use colon separators in user-secret keys). Run `dotnet run` with the .NET 10 SDK. Use `dotnet publish -c Release` for a release build.
