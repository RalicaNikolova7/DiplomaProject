using System.Security.Claims;
using KidsPrograms.Application.DTOs.Enrollments;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KidsPrograms.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly IEnrollmentService _enrollmentService;

    public EnrollmentsController(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    // GET api/enrollments – всички заявки (само за организатора)
    [Authorize(Roles = Roles.Organizer)]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EnrollmentDto>>> GetAll()
    {
        return Ok(await _enrollmentService.GetAllAsync());
    }

    // GET api/enrollments/mine – заявките на текущия родител
    [Authorize(Roles = Roles.Parent)]
    [HttpGet("mine")]
    public async Task<ActionResult<IReadOnlyList<EnrollmentDto>>> GetMine()
    {
        return Ok(await _enrollmentService.GetByParentAsync(GetUserId()));
    }

    // POST api/enrollments – родител подава заявка за дете
    [Authorize(Roles = Roles.Parent)]
    [HttpPost]
    public async Task<IActionResult> Create(CreateEnrollmentDto dto)
    {
        var error = await _enrollmentService.CreateAsync(GetUserId(), dto);

        if (error != null)
        {
            return BadRequest(error);
        }

        return NoContent();
    }

    // PUT api/enrollments/5/confirm – организаторът одобрява заявка 5
    [Authorize(Roles = Roles.Organizer)]
    [HttpPut("{id}/confirm")]
    public async Task<IActionResult> Confirm(int id)
    {
        return await _enrollmentService.ConfirmAsync(id)
            ? NoContent()
            : NotFound();
    }

    // PUT api/enrollments/5/reject – организаторът отказва заявка 5
    [Authorize(Roles = Roles.Organizer)]
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(int id)
    {
        return await _enrollmentService.RejectAsync(id)
            ? NoContent()
            : NotFound();
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}