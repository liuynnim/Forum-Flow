using ForumFlow.Application.Categories.Dtos;
using MediatR;

namespace ForumFlow.Application.Categories.Queries.GetCategories;

public record GetCategoriesQuery : IRequest<List<CategoryDto>>;
