using MauiBlazorUi.Models;

namespace MauiBlazorUi.Services;

/// <summary>
/// Student data operations. Pages ask this service for data and never
/// touch storage directly, so the in-memory demo store can later be
/// replaced by EF Core + SQLite behind the same interface.
/// </summary>
public interface IStudentService
{
    /// <summary>Students matching the filter, ordered by name.</summary>
    IReadOnlyList<Student> GetStudents(StudentFilter filter);

    /// <summary>Student codes already taken, excluding one student when editing.</summary>
    IReadOnlyCollection<string> GetExistingCodes(int? excludeStudentId = null);

    /// <summary>
    /// Adds a new student (StudentId 0) or updates an existing one.
    /// Throws <see cref="InvalidOperationException"/> if the student code
    /// already belongs to another student.
    /// </summary>
    void SaveStudent(Student student);

    /// <summary>Marks a student inactive; academic history is kept.</summary>
    void DeactivateStudent(int studentId);
}
