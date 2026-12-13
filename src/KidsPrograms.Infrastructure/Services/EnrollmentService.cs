using KidsPrograms.Application.DTOs.Enrollments;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Entities;
using KidsPrograms.Core.Enums;
using KidsPrograms.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace KidsPrograms.Infrastructure.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly ApplicationDbContext _context;

    public EnrollmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Връща всички заявки (за организатора)
    public async Task<IReadOnlyList<EnrollmentDto>> GetAllAsync()
    {
        return await ToDtoListAsync(_context.Enrollments);
    }

    // Връща само заявките за децата на този родител
    public async Task<IReadOnlyList<EnrollmentDto>> GetByParentAsync(int parentId)
    {
        var childIds = _context.Users
            .Where(user => user.Id == parentId)
            .SelectMany(user => user.Children)
            .Select(child => child.Id);

        return await ToDtoListAsync(_context.Enrollments
            .Where(enrollment => childIds.Contains(enrollment.ChildId)));
    }

    // Подава заявка за записване на дете в смяна
    public async Task<string?> CreateAsync(int parentId, CreateEnrollmentDto dto)
    {
        // 1. Детето трябва да е на този родител
        var child = await _context.Users
            .Where(user => user.Id == parentId)
            .SelectMany(user => user.Children)
            .FirstOrDefaultAsync(child => child.Id == dto.ChildId);

        if (child == null)
        {
            return "Няма такова дете в профила.";
        }

        // 2. Смяната трябва да съществува и програмата да е активна
        var shift = await _context.Shifts
            .Include(shift => shift.Program)
            .FirstOrDefaultAsync(shift => shift.Id == dto.ShiftId);

        if (shift == null || !shift.Program.IsActive)
        {
            return "Няма такава смяна.";
        }

        // 3. Смяната не трябва да е започнала
        if (shift.StartDate.Date <= DateTime.Today)
        {
            return "Смяната вече е започнала.";
        }

        // 4. Възрастта на детето трябва да е подходяща
        var age = GetAge(child.DateOfBirth, shift.StartDate);

        if (age < shift.Program.MinimumAge || age > shift.Program.MaximumAge)
        {
            return $"Програмата е за деца от {shift.Program.MinimumAge} " +
                $"до {shift.Program.MaximumAge} години.";
        }

        // 5. Детето не трябва да има друга заявка за същата смяна
        var alreadyExists = await _context.Enrollments.AnyAsync(enrollment =>
            enrollment.ChildId == child.Id &&
            enrollment.ShiftId == shift.Id);

        if (alreadyExists)
        {
            return "Вече има заявка за това дете в тази смяна.";
        }

        // 6. Трябва да има свободни места
        var takenPlaces = await _context.Enrollments.CountAsync(enrollment =>
            enrollment.ShiftId == shift.Id &&
            (enrollment.Status == EnrollmentStatus.Pending ||
             enrollment.Status == EnrollmentStatus.Confirmed));

        if (takenPlaces >= shift.Capacity)
        {
            return "Няма свободни места в тази смяна.";
        }

        _context.Enrollments.Add(new Enrollment
        {
            ChildId = child.Id,
            ShiftId = shift.Id
        });

        await _context.SaveChangesAsync();

        return null;
    }

    // Организаторът одобрява заявка
    public Task<bool> ConfirmAsync(int id)
    {
        return ChangeStatusAsync(id, EnrollmentStatus.Confirmed);
    }

    // Организаторът отказва заявка
    public Task<bool> RejectAsync(int id)
    {
        return ChangeStatusAsync(id, EnrollmentStatus.Rejected);
    }

    // Променя статуса само на заявка, която още чака отговор
    private async Task<bool> ChangeStatusAsync(int id, EnrollmentStatus status)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);

        if (enrollment == null || enrollment.Status != EnrollmentStatus.Pending)
        {
            return false;
        }

        enrollment.Status = status;
        await _context.SaveChangesAsync();

        return true;
    }

    // Изчислява на колко години е детето на дадена дата
    private static int GetAge(DateTime dateOfBirth, DateTime date)
    {
        var age = date.Year - dateOfBirth.Year;

        if (dateOfBirth.Date > date.Date.AddYears(-age))
        {
            age--;
        }

        return age;
    }

    // Превръща заявките от базата в списък за показване, най-новите първи
    private static async Task<IReadOnlyList<EnrollmentDto>> ToDtoListAsync(
        IQueryable<Enrollment> enrollments)
    {
        return await enrollments
            .OrderByDescending(enrollment => enrollment.Id)
            .Select(enrollment => new EnrollmentDto
            {
                Id = enrollment.Id,
                ChildName = enrollment.Child.FirstName + " " + enrollment.Child.LastName,
                ProgramName = enrollment.Shift.Program.Name,
                ShiftName = enrollment.Shift.Name,
                StartDate = enrollment.Shift.StartDate,
                EndDate = enrollment.Shift.EndDate,
                Status = enrollment.Status.ToString()
            })
            .ToListAsync();
    }
}