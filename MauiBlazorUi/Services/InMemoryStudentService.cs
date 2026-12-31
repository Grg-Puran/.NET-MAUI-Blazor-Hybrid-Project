using MauiBlazorUi.Models;

namespace MauiBlazorUi.Services;

/// <summary>
/// Milestone 1 store: demo students held in memory so the UI works for
/// screenshots. All searching, filtering and duplicate checks live here,
/// not in the page. Replaced by EF Core + SQLite in a later milestone.
/// </summary>
public class InMemoryStudentService : IStudentService
{
    private readonly List<Student> _students = SeedDemoStudents();
    private int _nextId = 6;

    public IReadOnlyList<Student> GetStudents(StudentFilter filter) =>
        _students
            .Where(student => MatchesSearch(student, filter.SearchText))
            .Where(student => filter.Semester is null
                              || student.CurrentSemester == filter.Semester)
            .Where(student => filter.Programme is null
                              || student.Programme == filter.Programme)
            .OrderBy(student => student.FullName)
            .ToList();

    public IReadOnlyCollection<string> GetExistingCodes(int? excludeStudentId = null) =>
        _students
            .Where(student => student.StudentId != excludeStudentId)
            .Select(student => student.StudentCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public void SaveStudent(Student student)
    {
        if (GetExistingCodes(student.StudentId).Contains(student.StudentCode))
            throw new InvalidOperationException(
                $"Student ID {student.StudentCode} already exists.");

        if (student.StudentId == 0)
        {
            student.StudentId = _nextId++;
            _students.Add(student);
            return;
        }

        int index = _students.FindIndex(s => s.StudentId == student.StudentId);
        if (index < 0)
            throw new InvalidOperationException("That student no longer exists.");

        _students[index] = student;
    }

    public void DeactivateStudent(int studentId)
    {
        Student? student = _students.FirstOrDefault(s => s.StudentId == studentId);
        if (student is not null)
            student.IsActive = false;
    }

    private static bool MatchesSearch(Student student, string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return true;

        string term = searchText.Trim();
        return student.FullName.Contains(term, StringComparison.OrdinalIgnoreCase)
            || student.StudentCode.Contains(term, StringComparison.OrdinalIgnoreCase)
            || student.Programme.Contains(term, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Illustrative data for Milestone 1 screenshots only.</summary>
    private static List<Student> SeedDemoStudents() =>
    [
        new() { StudentId = 1, StudentCode = "STU-001", FullName = "Aarav Sharma",
                Programme = "BSc Computing", CurrentSemester = 3, Cgpa = 3.62 },
        new() { StudentId = 2, StudentCode = "STU-002", FullName = "Priya Karki",
                Programme = "BSc Computing", CurrentSemester = 3, Cgpa = 3.48 },
        new() { StudentId = 3, StudentCode = "STU-003", FullName = "Bibek Thapa",
                Programme = "BSc IT", CurrentSemester = 2, Cgpa = 2.91 },
        new() { StudentId = 4, StudentCode = "STU-004", FullName = "Sita Gurung",
                Programme = "BSc IT", CurrentSemester = 2, Cgpa = 3.85 },
        new() { StudentId = 5, StudentCode = "STU-005", FullName = "Rohan Shrestha",
                Programme = "BSc Computing", CurrentSemester = 1, Cgpa = 2.44 }
    ];
}
