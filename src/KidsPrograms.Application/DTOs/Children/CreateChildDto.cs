using System.ComponentModel.DataAnnotations;

namespace KidsPrograms.Application.DTOs.Children;

public class CreateChildDto : IValidatableObject
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        var today = DateTime.Today;

        // Детето трябва да е родено и да няма навършени 19 години
        if (DateOfBirth.Date > today ||
            DateOfBirth.Date <= today.AddYears(-19))
        {
            yield return new ValidationResult(
                "The child must be between 0 and 18 years old.",
                new[] { nameof(DateOfBirth) });
        }
    }
}
