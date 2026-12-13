using KidsPrograms.Application.DTOs.Enrollments;

namespace KidsPrograms.Application.Interfaces;

public interface IEnrollmentService
{
    Task<IReadOnlyList<EnrollmentDto>> GetAllAsync();

    Task<IReadOnlyList<EnrollmentDto>> GetByParentAsync(int parentId);

    // Връща текст на грешката или null, ако всичко е наред
    Task<string?> CreateAsync(int parentId, CreateEnrollmentDto dto);

    Task<bool> ConfirmAsync(int id);

    Task<bool> RejectAsync(int id);
}