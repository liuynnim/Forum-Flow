using System.Security.Claims;
using ForumFlow.Application.Common.Models;
using ForumFlow.Application.Posts.Commands.CreatePost;
using ForumFlow.Application.Posts.Dtos;
using ForumFlow.Application.Posts.Queries.GetPostBySlug;
using ForumFlow.Application.Posts.Queries.GetPosts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForumFlow.Api.Controllers;

[Route("api/[controller]")]
public class PostsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public PostsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Lấy danh sách bài viết (phân trang), có thể lọc theo category</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PostSummaryDto>>>> GetPosts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? categorySlug = null,
        [FromQuery] string sort = "newest",
        CancellationToken cancellationToken = default
    )
    {
        var query = new GetPostsQuery(page, pageSize, categorySlug, sort);
        var result = await _mediator.Send(query, cancellationToken);
        if (!result.Success)
            return BadRequest(result);

        return PagedResponse(result.Data!);
    }

    /// <summary>Lấy chi tiết một bài viết theo slug</summary>
    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<PostDetailDto>>> GetPostBySlug(
        string slug,
        CancellationToken cancellationToken = default
    )
    {
        var userIdStr =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        Guid? currentUserId = Guid.TryParse(userIdStr, out var parsedId) ? parsedId : null;
        bool isModeratorOrAdmin = User.IsInRole("Admin") || User.IsInRole("Moderator");

        var query = new GetPostBySlugQuery(slug, currentUserId, isModeratorOrAdmin);
        var post = await _mediator.Send(query, cancellationToken);

        if (post is null)
            return NotFound(ApiResponse<object>.Fail("NOT_FOUND", "Không tìm thấy bài viết!"));

        return OkResponse(post);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CreatePostResponse>>> CreatePost(
        [FromBody] CreatePostRequest request,
        CancellationToken cancellationToken
    )
    {
        var userIdStr =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        if (!Guid.TryParse(userIdStr, out Guid authorId))
        {
            return Unauthorized(
                ApiResponse<object>.Fail("UNAUTHORIZED", "Token không hợp lệ!")
            );
        }

        var command = new CreatePostCommand(
            Title: request.Title,
            Content: request.Content,
            CategoryId: request.CategoryId,
            Tags: request.Tags,
            AuthorId: authorId
        );

        var result = await _mediator.Send(command, cancellationToken);
        if (!result.Success)
            return BadRequest(result);

        return CreatedResponse(result.Data!, result.Message);
    }
}
