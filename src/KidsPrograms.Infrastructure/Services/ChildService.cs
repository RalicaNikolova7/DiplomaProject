using KidsPrograms.Application.DTOs.Children;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Entities;
using KidsPrograms.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KidsPrograms.Infrastructure.Services;

public class ChildService : IChildService
{
    private readonly ApplicationDbContext _context;

    public ChildService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Връща само децата на този родител
    public async Task<IReadOnlyList<ChildDto>> GetByParentAsync(int parentId)
    {
        return await _context.Users
            .Where(user => user.Id == parentId)
            .SelectMany(user => user.Children)
            .OrderBy(child => child.FirstName)
            .Select(child => new ChildDto
            {
                Id = child.Id,
                FirstName = child.FirstName,
                LastName = child.LastName,
                DateOfBirth = child.DateOfBirth
            })
            .ToListAsync();
    }

    // Добавя дете към профила на родителя.
    // Връща null, ако няма такъв родител
    public async Task<ChildDto?> CreateAsync(int parentId, CreateChildDto dto)
    {
        var parent = await _context.Users.FindAsync(parentId);

        if (parent == null)
        {
            return null;
        }

        var child = new Child
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth.Date
        };

        parent.Children.Add(child);
        await _context.SaveChangesAsync();

        return new ChildDto
        {
            Id = child.Id,
            FirstName = child.FirstName,
            LastName = child.LastName,
            DateOfBirth = child.DateOfBirth
        };
    }
}