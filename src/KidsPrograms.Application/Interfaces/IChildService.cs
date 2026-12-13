using KidsPrograms.Application.DTOs.Children;

namespace KidsPrograms.Application.Interfaces;

public interface IChildService
{
    Task<IReadOnlyList<ChildDto>> GetByParentAsync(int parentId);

    Task<ChildDto?> CreateAsync(int parentId, CreateChildDto dto);
}