using ForumFlow.Application.Common.Models;
using ForumFlow.Application.Posts.Dtos;
using MediatR;

namespace ForumFlow.Application.Posts.Queries.GetPosts;

public record GetPostsQuery(
    int Page = PaginationDefaults.DefaultPage,
    int PageSize = PaginationDefaults.DefaultPageSize,
    string? CategorySlug = null,
    string? Sort = "newest"
) : IRequest<ApiResponse<PagedResult<PostSummaryDto>>>;
