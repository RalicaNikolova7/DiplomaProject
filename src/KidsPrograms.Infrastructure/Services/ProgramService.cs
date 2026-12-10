using KidsPrograms.Application.DTOs.Programs;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Entities;
using KidsPrograms.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KidsPrograms.Infrastructure.Services;

public class ProgramService : IProgramService
{
    private readonly ApplicationDbContext _context;

    public ProgramService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Връща всички програми, подредени по име
    public async Task<IReadOnlyList<ProgramDto>> GetAllAsync()
    {
        return await _context.Programs
            .OrderBy(program => program.Name)
            .Select(program => ToDto(program))
            .ToListAsync();
    }

    // Връща една програма по номер (Id). Ако няма такава, връща null
    public async Task<ProgramDto?> GetByIdAsync(int id)
    {
        var program = await _context.Programs.FindAsync(id);

        if (program == null)
        {
            return null;
        }

        return ToDto(program);
    }

    // Създава нова програма и я записва в базата
    public async Task<ProgramDto> CreateAsync(CreateProgramDto dto)
    {
        var program = new Program
        {
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            MinimumAge = dto.MinimumAge,
            MaximumAge = dto.MaximumAge,
            Price = dto.Price,
            IsActive = dto.IsActive
        };

        _context.Programs.Add(program);
        await _context.SaveChangesAsync();

        return ToDto(program);
    }

    // Променя съществуваща програма. Връща false, ако няма такава
    public async Task<bool> UpdateAsync(int id, UpdateProgramDto dto)
    {
        var program = await _context.Programs.FindAsync(id);

        if (program == null)
        {
            return false;
        }

        program.Name = dto.Name;
        program.Description = dto.Description;
        program.Category = dto.Category;
        program.MinimumAge = dto.MinimumAge;
        program.MaximumAge = dto.MaximumAge;
        program.Price = dto.Price;
        program.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    // "Изтрива" програма, като я архивира (IsActive = false).
    // Програмата остава в базата, за да се запази историята.
    // Връща false, ако няма такава програма
    public async Task<bool> DeleteAsync(int id)
    {
        var program = await _context.Programs.FindAsync(id);

        if (program == null)
        {
            return false;
        }

        program.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    // Превръща програма от базата в ProgramDto
    private static ProgramDto ToDto(Program program)
    {
        return new ProgramDto
        {
            Id = program.Id,
            Name = program.Name,
            Description = program.Description,
            Category = program.Category,
            MinimumAge = program.MinimumAge,
            MaximumAge = program.MaximumAge,
            Price = program.Price,
            IsActive = program.IsActive
        };
    }
}