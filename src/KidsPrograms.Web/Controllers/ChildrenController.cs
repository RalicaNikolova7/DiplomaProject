using System.Security.Claims;
using KidsPrograms.Application.DTOs.Children;
using KidsPrograms.Application.Interfaces;
using KidsPrograms.Core.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KidsPrograms.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Roles.Parent)]
public class ChildrenController : ControllerBase
{
    private readonly IChildService _childService;

    public ChildrenController(IChildService childService)
    {
        _childService = childService;
    }

    // GET api/children – децата на текущия родител
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ChildDto>>> GetMine()
    {
        var children = await _childService.GetByParentAsync(GetUserId());

        return Ok(children);
    }

    // POST api/children – добавя дете към профила на текущия родител
    [HttpPost]
    public async Task<ActionResult<ChildDto>> Create(CreateChildDto dto)
    {
        var child = await _childService.CreateAsync(GetUserId(), dto);

        if (child == null)
        {
            return Unauthorized();
        }

        return StatusCode(StatusCodes.Status201Created, child);
    }

    // Номерът на потребителя идва от бисквитката, а не от заявката.
    // Така никой не може да види или добави дете към чужд профил
    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }
}