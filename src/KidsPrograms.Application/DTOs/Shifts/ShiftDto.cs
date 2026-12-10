namespace KidsPrograms.Application.DTOs.Shifts;

public class ShiftDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int Capacity { get; set; }
    public int ProgramId { get; set; }
    public string ProgramName { get; set; } = string.Empty;
}