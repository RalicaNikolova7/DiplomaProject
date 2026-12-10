using KidsPrograms.Application.DTOs.Shifts;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Entities;
using KidsPrograms.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KidsPrograms.Infrastructure.Services;

public class ShiftService : IShiftService
{
    private readonly ApplicationDbContext _context;

    public ShiftService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Връща смените, подредени по начална дата.
    // Ако е подаден programId, връща само смените на тази програма
    public async Task<IReadOnlyList<ShiftDto>> GetAllAsync(int? programId)
    {
        var query = _context.Shifts
            .Include(shift => shift.Program)
            .AsQueryable();

        if (programId != null)
        {
            query = query.Where(shift => shift.ProgramId == programId);
        }

        return await query
            .OrderBy(shift => shift.StartDate)
            .Select(shift => ToDto(shift))
            .ToListAsync();
    }

    // Връща една смяна по номер (Id). Ако няма такава, връща null
    public async Task<ShiftDto?> GetByIdAsync(int id)
    {
        var shift = await _context.Shifts
            .Include(shift => shift.Program)
            .FirstOrDefaultAsync(shift => shift.Id == id);

        if (shift == null)
        {
            return null;
        }

        return ToDto(shift);
    }

    // Създава нова смяна към програма.
    // Връща null, ако програмата не съществува или е архивирана
    public async Task<ShiftDto?> CreateAsync(CreateShiftDto dto)
    {
        var program = await _context.Programs.FindAsync(dto.ProgramId);

        if (program == null || !program.IsActive)
        {
            return null;
        }

        var shift = new Shift
        {
            Name = dto.Name,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Capacity = dto.Capacity,
            ProgramId = dto.ProgramId,
            Program = program
        };

        _context.Shifts.Add(shift);
        await _context.SaveChangesAsync();

        return ToDto(shift);
    }

    // Променя съществуваща смяна. Връща false, ако няма такава
    public async Task<bool> UpdateAsync(int id, UpdateShiftDto dto)
    {
        var shift = await _context.Shifts.FindAsync(id);

        if (shift == null)
        {
            return false;
        }

        shift.Name = dto.Name;
        shift.StartDate = dto.StartDate;
        shift.EndDate = dto.EndDate;
        shift.Capacity = dto.Capacity;

        await _context.SaveChangesAsync();

        return true;
    }

    // Превръща смяна от базата в ShiftDto
    private static ShiftDto ToDto(Shift shift)
    {
        return new ShiftDto
        {
            Id = shift.Id,
            Name = shift.Name,
            StartDate = shift.StartDate,
            EndDate = shift.EndDate,
            Capacity = shift.Capacity,
            ProgramId = shift.ProgramId,
            ProgramName = shift.Program.Name
        };
    }
}