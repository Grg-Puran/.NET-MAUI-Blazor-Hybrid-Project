namespace MauiBlazorUi.Services;

/// <summary>
/// Milestone 1 stand-in: accepts one demo account so the UI can be
/// demonstrated and screenshotted. Next milestone this is replaced by
/// BCrypt-hashed credentials stored in SQLite — the Login page will not change.
/// </summary>
public class DemoAuthService : IAuthService
{
    private const string DemoUsername = "teacher";
    private const string DemoPassword = "gradebook";

    public string RecoveryInstructions =>
        "Recovery flow: answer your recovery question to set a new password " +
        "(wired to SQLite next milestone).";

    public async Task<AuthResult> SignInAsync(string username, string password)
    {
        await Task.Delay(400); // simulate a database lookup

        bool isDemoAccount =
            string.Equals(username.Trim(), DemoUsername, StringComparison.OrdinalIgnoreCase)
            && password == DemoPassword;

        return isDemoAccount
            ? AuthResult.Ok()
            : AuthResult.Fail("Invalid username or password.");
    }

    public async Task<AuthResult> CreateAccountAsync(
        string username, string password,
        string recoveryQuestion, string recoveryAnswer)
    {
        await Task.Delay(400);

        // TODO (next milestone): hash the password and recovery answer with
        // BCrypt and save the USER_ACCOUNT row in SQLite.
        return AuthResult.Ok();
    }
}
