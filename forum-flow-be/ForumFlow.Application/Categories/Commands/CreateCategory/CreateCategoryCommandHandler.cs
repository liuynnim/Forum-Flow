using FluentValidation;
using ForumFlow.Application.Categories.Dtos;
using ForumFlow.Application.Common.Interfaces;
using ForumFlow.Application.Common.Models;
using ForumFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ForumFlow.Application.Categories.Commands.CreateCategory;

public class CreateCategoryCommandHandler
    : IRequestHandler<CreateCategoryCommand, ApiResponse<CategoryDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IValidator<CreateCategoryCommand> _validator;

    public CreateCategoryCommandHandler(
        IApplicationDbContext context,
        IValidator<CreateCategoryCommand> validator
    )
    {
        _context = context;
        _validator = validator;
    }

    public async Task<ApiResponse<CategoryDto>> Handle(
        CreateCategoryCommand request,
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

            return ApiResponse<CategoryDto>.Fail(
                code: "VALIDATION_ERROR",
                message: "Dữ liệu gửi lên không hợp lệ!",
                details: details
            );
        }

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
            return ApiResponse<CategoryDto>.Fail(
                "SLUG_TAKEN",
                $"Chuyên mục với slug '{normalizedSlug}' đã tồn tại!"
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
        return ApiResponse<CategoryDto>.Ok(resultDto);
    }
}
