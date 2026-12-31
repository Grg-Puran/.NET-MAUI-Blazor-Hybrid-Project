namespace MauiBlazorUi.Services;

/// <summary>
/// Authentication for the teacher account. The Login page depends on this
/// interface only, so the demo implementation can be swapped for a
/// SQLite + BCrypt one without touching the UI.
/// </summary>
public interface IAuthService
{
    Task<AuthResult> SignInAsync(string username, string password);

    Task<AuthResult> CreateAccountAsync(
        string username, string password,
        string recoveryQuestion, string recoveryAnswer);

    /// <summary>Message shown by the forgot-password flow.</summary>
    string RecoveryInstructions { get; }
}
