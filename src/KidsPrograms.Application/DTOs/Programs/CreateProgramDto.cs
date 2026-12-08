using System.ComponentModel.DataAnnotations;

namespace KidsPrograms.Application.DTOs.Programs;

public class CreateProgramDto : IValidatableObject
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 18)]
    public int MinimumAge { get; set; }

    [Range(0, 18)]
    public int MaximumAge { get; set; }

    [Range(typeof(decimal), "0", "999999")]
    public decimal Price { get; set; }

    
    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (MaximumAge < MinimumAge)
        {
            yield return new ValidationResult(
                "Maximum age must be greater than or equal to minimum age.",
                new[] { nameof(MaximumAge), nameof(MinimumAge) });
        }
    }
}