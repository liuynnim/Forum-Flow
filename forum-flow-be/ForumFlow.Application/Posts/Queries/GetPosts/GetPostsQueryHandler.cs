using FluentValidation;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Common.Models;
using ForumFlow.Application.Posts.Dtos;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Posts.Queries.GetPosts;

public class GetPostsQueryHandler
    : IRequestHandler<GetPostsQuery, ApiResponse<PagedResult<PostSummaryDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<GetPostsQuery> _validator;

    public GetPostsQueryHandler(IApplicationDbContext context, IValidator<GetPostsQuery> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<PagedResult<PostSummaryDto>>> Handle(
        GetPostsQuery request,
        CancellationToken cancellationToken
    )
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var details = validationResult
                .Errors.Select(e => new ValidationErrorDetail(
                    Field: char.ToLowerInvariant(e.PropertyName[0]) + e.PropertyName[1..],
                    Message: e.ErrorMessage
                ))
                .ToList();

            return ApiResponse<PagedResult<PostSummaryDto>>.Fail(
                code: "VALIDATION_ERROR",
                message: "Tham số truy vấn không hợp lệ!",
                details: details
            );
        }

        var query = _context
            .Posts.AsNoTracking()
            .Where(p => p.DeletedAt == null && (p.Status == PostStatus.Published || p.Status == PostStatus.Locked));

        if (!string.IsNullOrWhiteSpace(request.CategorySlug))
        {
            var normalizedCategorySlug = request.CategorySlug.Trim().ToLowerInvariant();
            query = query.Where(p => p.Category.Slug == normalizedCategorySlug);
        }

        var normalizedSort = (request.Sort ?? "newest").Trim().ToLowerInvariant();
        query = normalizedSort switch
        {
            "hot" => query
                .OrderByDescending(p => p.IsPinned)
                .ThenByDescending(p => p.VoteScore)
                .ThenByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.IsPinned).ThenByDescending(p => p.CreatedAt),
        };

        var total = await query.CountAsync(cancellationToken);
        var posts = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new PostSummaryDto(
                p.Id,
                p.Title,
                p.Slug,
                p.Status,
                p.IsPinned,
                p.ViewCount,
                p.VoteScore,
                p.CommentCount,
                p.CreatedAt,
                new PostAuthorDto(
                    p.Author.Id,
                    p.Author.Username,
                    p.Author.DisplayName,
                    p.Author.AvatarUrl
                ),
                new PostCategoryDto(p.Category.Id, p.Category.Name, p.Category.Slug)
            ))
            .ToListAsync(cancellationToken);

        var response = PagedResult<PostSummaryDto>.Create(
            posts,
            request.Page,
            request.PageSize,
            total
        );
        return ApiResponse<PagedResult<PostSummaryDto>>.Ok(response);
    }
}
