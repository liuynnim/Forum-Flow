using MediatR;

namespace ForumFlow.Application.Posts.Commands.CreatePost;

public record CreatePostDto(
    Guid Id,
    string Title,
    string Slug,
    Guid CategoryId,
    Guid AuthorId,
    DateTime CreatedAt
);

public record CreatePostCommand(
    string Title,
    string Content,
    Guid CategoryId,
    List<string>? Tags,
    Guid AuthorId
) : IRequest<CreatePostDto>;
