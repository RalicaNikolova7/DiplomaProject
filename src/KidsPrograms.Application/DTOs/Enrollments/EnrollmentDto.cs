namespace KidsPrograms.Application.DTOs.Enrollments;

public class EnrollmentDto
{
    public int Id { get; set; }

    public string ChildName { get; set; } = string.Empty;

    public string ProgramName { get; set; } = string.Empty;

    public string ShiftName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string Status { get; set; } = string.Empty;
}