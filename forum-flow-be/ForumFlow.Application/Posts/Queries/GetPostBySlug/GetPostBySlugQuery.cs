using ForumFlow.Application.Posts.Dtos;
using MediatR;

namespace ForumFlow.Application.Posts.Queries.GetPostBySlug;

public record GetPostBySlugQuery(string Slug, Guid? CurrentUserId = null) : IRequest<PostDetailDto>;
