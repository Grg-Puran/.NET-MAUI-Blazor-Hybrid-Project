namespace MauiBlazorUi.Services;

/// <summary>Outcome of a sign-in or account-creation attempt.</summary>
public record AuthResult(bool Success, string? ErrorMessage)
{
    public static AuthResult Ok() => new(true, null);

    public static AuthResult Fail(string message) => new(false, message);
}
