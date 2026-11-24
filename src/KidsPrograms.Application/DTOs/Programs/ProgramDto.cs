namespace KidsPrograms.Application.DTOs.Programs;

public class ProgramDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int MinimumAge { get; set; }
    public int MaximumAge { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}