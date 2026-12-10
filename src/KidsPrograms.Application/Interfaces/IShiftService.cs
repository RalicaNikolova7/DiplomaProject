using KidsPrograms.Application.DTOs.Shifts;

namespace KidsPrograms.Application.Interfaces;

public interface IShiftService
{
    Task<IReadOnlyList<ShiftDto>> GetAllAsync(int? programId);

    Task<ShiftDto?> GetByIdAsync(int id);

    Task<ShiftDto?> CreateAsync(CreateShiftDto dto);

    Task<bool> UpdateAsync(int id, UpdateShiftDto dto);
}