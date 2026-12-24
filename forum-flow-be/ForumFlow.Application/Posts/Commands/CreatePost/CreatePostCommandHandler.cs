using ForumFlow.Application.Common.Exceptions;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Common.Utils;
using ForumFlow.Domain.Entities;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Posts.Commands.CreatePost;

public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, CreatePostDto>
{
    private readonly IApplicationDbContext _context;

    public CreatePostCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CreatePostDto> Handle(
        CreatePostCommand request,
        CancellationToken cancellationToken
    )
    {
        bool categoryExists = await _context.Categories.AnyAsync(
            c => c.Id == request.CategoryId && c.IsActive,
            cancellationToken
        );
        if (!categoryExists)
        {
            throw new NotFoundException(
                "Chuyên mục không tồn tại hoặc đã ngừng hoạt động!",
                "CATEGORY_NOT_FOUND"
            );
        }

        string title = request.Title.Trim();
        var post = new Post
        {
            Title = title,
            Slug = SlugHelper.GenerateSlug(title),
            Content = request.Content,
            AuthorId = request.AuthorId,
            CategoryId = request.CategoryId,
            Status = PostStatus.Published,
        };

        var tagNames = (request.Tags ?? [])
            .Select(t => t.Trim().ToLowerInvariant())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .ToList();

        foreach (var tagName in tagNames)
        {
            var tagSlug = SlugHelper.GenerateSlug(tagName, appendRandomSuffix: false);
            var existingTag = await _context.Tags.FirstOrDefaultAsync(
                t => t.Slug == tagSlug,
                cancellationToken
            );

            if (existingTag is null)
            {
                existingTag = new Tag
                {
                    Name = tagName,
                    Slug = tagSlug,
                    PostCount = 1,
                };
                _context.Tags.Add(existingTag);
            }
            else
            {
                existingTag.PostCount += 1;
            }

            post.PostTags.Add(new PostTag { PostId = post.Id, Tag = existingTag });
        }

        _context.Posts.Add(post);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new CreatePostDto(
            post.Id,
            post.Title,
            post.Slug,
            post.CategoryId,
            post.AuthorId,
            post.CreatedAt
        );

        return response;
    }
}
