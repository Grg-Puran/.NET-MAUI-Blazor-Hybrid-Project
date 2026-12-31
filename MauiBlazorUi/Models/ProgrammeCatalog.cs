namespace MauiBlazorUi.Models;

/// <summary>
/// The programmes a student can belong to. One place to change when
/// programmes move into the database in a later milestone.
/// </summary>
public static class ProgrammeCatalog
{
    public static readonly IReadOnlyList<string> All = ["BSc Computing", "BSc IT"];

    public static string Default => All[0];
}
