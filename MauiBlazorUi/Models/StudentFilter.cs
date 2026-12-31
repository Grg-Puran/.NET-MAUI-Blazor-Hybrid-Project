namespace MauiBlazorUi.Models;

/// <summary>Search and filter choices from the Students page.</summary>
public record StudentFilter(string? SearchText, int? Semester, string? Programme)
{
    public static StudentFilter None => new(null, null, null);
}
