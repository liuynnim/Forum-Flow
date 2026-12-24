using ForumFlow.Application.Categories.Dtos;
using MediatR;

namespace ForumFlow.Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string Slug,
    string? Description,
    string? Icon,
    string? Color,
    short DisplayOrder = 0
) : IRequest<CategoryDto>;
