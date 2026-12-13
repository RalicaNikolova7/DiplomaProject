using System.ComponentModel.DataAnnotations;

namespace KidsPrograms.Application.DTOs.Enrollments;

public class CreateEnrollmentDto
{
    [Range(1, int.MaxValue)]
    public int ChildId { get; set; }

    [Range(1, int.MaxValue)]
    public int ShiftId { get; set; }
}