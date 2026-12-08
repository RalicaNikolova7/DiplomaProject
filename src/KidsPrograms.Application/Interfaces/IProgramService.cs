
using KidsPrograms.Application.DTOs.Programs;

namespace KidsPrograms.Application.Interfaces;

public interface IProgramService
{
    Task<IReadOnlyList<ProgramDto>> GetAllAsync();

    Task<ProgramDto?> GetByIdAsync(int id);

    Task<ProgramDto> CreateAsync(CreateProgramDto dto);

    Task<bool> UpdateAsync(int id, UpdateProgramDto dto);

    Task<bool> DeleteAsync(int id);
}
