using FluentValidation;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Common.Models;
using ForumFlow.Application.Common.Utils;
using ForumFlow.Domain.Entities;
using ForumFlow.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Posts.Commands.CreatePost;

public class CreatePostCommandHandler
    : IRequestHandler<CreatePostCommand, ApiResponse<CreatePostResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreatePostCommand> _validator;

    public CreatePostCommandHandler(
        IApplicationDbContext context,
        IValidator<CreatePostCommand> validator
    )
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<CreatePostResponse>> Handle(
        CreatePostCommand request,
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

            return ApiResponse<CreatePostResponse>.Fail(
                code: "VALIDATION_ERROR",
                message: "Dữ liệu gửi lên không hợp lệ!",
                details: details
            );
        }

        bool categoryExists = await _context.Categories.AnyAsync(
            c => c.Id == request.CategoryId && c.IsActive,
            cancellationToken
        );
        if (!categoryExists)
        {
            return ApiResponse<CreatePostResponse>.Fail(
                code: "CATEGORY_NOT_FOUND",
                message: "Chuyên mục không tồn tại hoặc đã ngừng hoạt động!"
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

        var response = new CreatePostResponse(
            post.Id,
            post.Title,
            post.Slug,
            post.CategoryId,
            post.AuthorId,
            post.CreatedAt
        );

        return ApiResponse<CreatePostResponse>.Ok(response, "Tạo bài viết thành công!");
    }
}
