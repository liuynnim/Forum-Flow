using ForumFlow.Application.Categories.Commands.CreateCategory;
using ForumFlow.Application.Categories.Dtos;
using ForumFlow.Application.Categories.Queries.GetCategories;
using ForumFlow.Application.Common.Models;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumFlow.Api.Controllers;

[Route("api/[controller]")]
public class CategoriesController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetCategories(
        CancellationToken cancellationToken
    )
    {
        var query = new GetCategoriesQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return OkResponse(result);
    }

    /// <summary>Tạo chuyên mục mới (chỉ Admin)</summary>
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory(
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

        return CreatedResponse(result.Data!, "Tạo chuyên mục thành công!");
    }
}
