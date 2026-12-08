using ForumFlow.Application.Categories.Commands.CreateCategory;
using ForumFlow.Application.Categories.Dtos;
using ForumFlow.Application.Categories.Queries.GetCategories;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories(
        CancellationToken cancellationToken
    )
    {
        var query = new GetCategoriesQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>Tạo chuyên mục mới (chỉ Admin)</summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<CategoryDto>> CreateCategory(
        [FromBody] CreateCategoryCommand request,
        CancellationToken cancellationToken
    )
    {
        var result = await _mediator.Send(request, cancellationToken);
        if (!result.Success)
        {
            if (result.Error?.Code == "SLUG_TAKEN")
            {
                return Conflict(result);
            }
            return BadRequest(result);
        }

        return StatusCode(201, result.Data);
    }
}
