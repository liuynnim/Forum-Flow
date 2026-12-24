using ForumFlow.Application.Categories.Dtos;
using ForumFlow.Application.Common.Exceptions;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly IApplicationDbContext _context;

    public CreateCategoryCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CategoryDto> Handle(
        CreateCategoryCommand request,
        CancellationToken cancellationToken
    )
    {
        string normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        string? normalizedColor = string.IsNullOrWhiteSpace(request.Color)
            ? null
            : request.Color.Trim();

        bool slugExists = await _context.Categories.AnyAsync(
            c => c.Slug == normalizedSlug,
            cancellationToken
        );
        if (slugExists)
        {
            throw new ConflictException(
                $"Chuyên mục với slug '{normalizedSlug}' đã tồn tại!",
                "SLUG_TAKEN"
            );
        }
        Category category = new()
        {
            Name = request.Name.Trim(),
            Slug = normalizedSlug,
            Description = request.Description,
            Icon = request.Icon,
            Color = normalizedColor,
            DisplayOrder = request.DisplayOrder,
            IsActive = true,
        };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);
        CategoryDto resultDto = new(
            category.Id,
            category.Name,
            category.Slug,
            category.Description,
            category.Icon,
            category.Color,
            category.DisplayOrder,
            0
        );
        return resultDto;
    }
}
