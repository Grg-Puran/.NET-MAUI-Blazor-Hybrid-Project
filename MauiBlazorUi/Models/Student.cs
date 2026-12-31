namespace MauiBlazorUi.Models;

/// <summary>A student record. Plain data only — no UI or database code here.</summary>
public class Student
{
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Programme { get; set; } = ProgrammeCatalog.Default;
    public int CurrentSemester { get; set; } = 1;
    public string? PhotoPath { get; set; }

    /// <summary>Calculated from marks in later milestones; demo value for now.</summary>
    public double Cgpa { get; set; }

    public bool IsActive { get; set; } = true;

    public string Initial => string.IsNullOrWhiteSpace(FullName) ? "?" : FullName[..1];

    public string StatusText => IsActive ? "Active" : "Inactive";

    /// <summary>Copy used by the edit dialog so cancelling changes nothing.</summary>
    public Student Clone() => new()
    {
        StudentId = StudentId,
        StudentCode = StudentCode,
        FullName = FullName,
        Programme = Programme,
        CurrentSemester = CurrentSemester,
        PhotoPath = PhotoPath,
        Cgpa = Cgpa,
        IsActive = IsActive
    };
}
