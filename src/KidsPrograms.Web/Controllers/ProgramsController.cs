using KidsPrograms.Application.DTOs.Programs;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KidsPrograms.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProgramsController : ControllerBase
{
    private readonly IProgramService _programService;

    public ProgramsController(IProgramService programService)
    {
        _programService = programService;
    }

    // GET api/programs – връща всички програми
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProgramDto>>> GetAll()
    {
        var programs = await _programService.GetAllAsync();

        return Ok(programs);
    }

    // GET api/programs/5 – връща програмата с номер 5
    [HttpGet("{id}")]
    public async Task<ActionResult<ProgramDto>> GetById(int id)
    {
        var program = await _programService.GetByIdAsync(id);

        if (program == null)
        {
            return NotFound();
        }

        return Ok(program);
    }

    // POST api/programs – създава нова програма
    [Authorize(Roles = Roles.Organizer)]
    [HttpPost]
    public async Task<ActionResult<ProgramDto>> Create(CreateProgramDto dto)
    {
        var program = await _programService.CreateAsync(dto);

        return CreatedAtAction(nameof(GetById), new { id = program.Id }, program);
    }

    // PUT api/programs/5 – променя програмата с номер 5
    [Authorize(Roles = Roles.Organizer)]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProgramDto dto)
    {
        var updated = await _programService.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE api/programs/5 – архивира програмата с номер 5
    [Authorize(Roles = Roles.Organizer)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _programService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}