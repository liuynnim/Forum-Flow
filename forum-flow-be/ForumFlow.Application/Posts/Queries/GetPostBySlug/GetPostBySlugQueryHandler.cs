using ForumFlow.Application.Common.Exceptions;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Posts.Dtos;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Posts.Queries.GetPostBySlug;

public class GetPostBySlugQueryHandler : IRequestHandler<GetPostBySlugQuery, PostDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetPostBySlugQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PostDetailDto> Handle(
        GetPostBySlugQuery request,
        CancellationToken cancellationToken
    )
    {
        string normalizedSlug = request.Slug.Trim().ToLowerInvariant();

        var post =
            await _context
                .Posts.AsNoTracking()
                .Where(p =>
                    p.Slug == normalizedSlug
                    && p.DeletedAt == null
                    && p.Status != PostStatus.Deleted
                )
                .Select(p => new PostDetailDto(
                    p.Id,
                    p.Title,
                    p.Slug,
                    p.Content,
                    p.ContentHtml,
                    p.Status,
                    p.IsPinned,
                    p.ViewCount,
                    p.VoteScore,
                    p.CommentCount,
                    p.CreatedAt,
                    p.UpdatedAt,
                    new PostAuthorDto(
                        p.Author.Id,
                        p.Author.Username,
                        p.Author.DisplayName,
                        p.Author.AvatarUrl
                    ),
                    new PostCategoryDto(p.Category.Id, p.Category.Name, p.Category.Slug),
                    p.PostTags.Select(pt => new PostTagDto(pt.Tag.Name, pt.Tag.Slug)).ToList()
                ))
                .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Không tìm thấy bài viết!");

        bool isPublicPost = post.Status is PostStatus.Published or PostStatus.Locked;
        bool canViewUnpublished =
            request.IsModeratorOrAdmin
            || (request.CurrentUserId.HasValue && post.Author.Id == request.CurrentUserId.Value);

        if (!isPublicPost && !canViewUnpublished)
            throw new NotFoundException("Không tìm thấy bài viết!");

        if (isPublicPost)
        {
            await _context
                .Posts.Where(p => p.Id == post.Id)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(p => p.ViewCount, p => p.ViewCount + 1),
                    cancellationToken
                );

            post = post with { ViewCount = post.ViewCount + 1 };
        }

        return post;
    }
}
