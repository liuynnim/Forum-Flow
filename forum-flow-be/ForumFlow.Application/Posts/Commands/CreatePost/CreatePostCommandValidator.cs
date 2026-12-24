using FluentValidation;

namespace ForumFlow.Application.Posts.Commands.CreatePost;

public class CreatePostCommandValidator : AbstractValidator<CreatePostCommand>
{
    public CreatePostCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Tiêu đề bài viết (title) bắt buộc nhập!")
            .Must(t => !string.IsNullOrWhiteSpace(t) && t.Trim().Length >= 10)
            .When(x => !string.IsNullOrWhiteSpace(x.Title))
            .WithMessage("Tiêu đề bài viết phải có ít nhất 10 ký tự!")
            .MaximumLength(200)
            .WithMessage("Tiêu đề bài viết không được vượt quá 200 ký tự!");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Nội dung bài viết (content) bắt buộc nhập!");

        RuleFor(x => x.CategoryId)
            .NotEmpty()
            .WithMessage("categoryId bắt buộc và phải đúng định dạng GUID!");

        RuleFor(x => x.Tags)
            .Must(tags => tags is null || tags.Count <= 5)
            .WithMessage("Mỗi bài viết chỉ được gắn tối đa 5 thẻ (tags)!");

        RuleForEach(x => x.Tags)
            .NotEmpty()
            .WithMessage("Tên thẻ (tag) không được để trống!")
            .MaximumLength(50)
            .WithMessage("Mỗi thẻ (tag) không được vượt quá 50 ký tự!");
    }
}
