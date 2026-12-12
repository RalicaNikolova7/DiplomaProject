using KidsPrograms.Application.DTOs.Shifts;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KidsPrograms.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShiftsController : ControllerBase
{
    private readonly IShiftService _shiftService;

    public ShiftsController(IShiftService shiftService)
    {
        _shiftService = shiftService;
    }

    // GET api/shifts – всички смени
    // GET api/shifts?programId=5 – само смените на програма 5
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ShiftDto>>> GetAll(int? programId)
    {
        var shifts = await _shiftService.GetAllAsync(programId);

        return Ok(shifts);
    }

    // GET api/shifts/5 – връща смяната с номер 5
    [HttpGet("{id}")]
    public async Task<ActionResult<ShiftDto>> GetById(int id)
    {
        var shift = await _shiftService.GetByIdAsync(id);

        if (shift == null)
        {
            return NotFound();
        }

        return Ok(shift);
    }

    // POST api/shifts – създава нова смяна
    [Authorize(Roles = Roles.Organizer)]
    [HttpPost]
    public async Task<ActionResult<ShiftDto>> Create(CreateShiftDto dto)
    {
        var shift = await _shiftService.CreateAsync(dto);

        if (shift == null)
        {
            return BadRequest("The program does not exist or is archived.");
        }

        return CreatedAtAction(nameof(GetById), new { id = shift.Id }, shift);
    }

    // PUT api/shifts/5 – променя смяната с номер 5
    [Authorize(Roles = Roles.Organizer)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateShiftDto dto)
    {
        var updated = await _shiftService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}