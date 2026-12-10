using System.ComponentModel.DataAnnotations;

namespace KidsPrograms.Application.DTOs.Shifts;

public class CreateShiftDto : IValidatableObject
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Range(1, 1000)]
    public int Capacity { get; set; }

    [Range(1, int.MaxValue)]
    public int ProgramId { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (EndDate < StartDate)
        {
            yield return new ValidationResult(
                "End date must be on or after the start date.",
                new[] { nameof(EndDate), nameof(StartDate) });
        }
    }
}