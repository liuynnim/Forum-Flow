using ForumFlow.Application.Categories.Dtos;
using ForumFlow.Application.Common.Models;
using MediatR;

namespace ForumFlow.Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string Slug,
    string? Description,
    string? Icon,
    string? Color,
    short DisplayOrder = 0
) : IRequest<ApiResponse<CategoryDto>>;

