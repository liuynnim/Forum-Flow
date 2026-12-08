using FluentValidation;

namespace ForumFlow.Application.Posts.Queries.GetPosts;

public class GetPostsQueryValidator : AbstractValidator<GetPostsQuery>
{
    private static readonly string[] AllowedSorts = ["newest", "hot"];

    public GetPostsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Số trang (page) phải lớn hơn hoặc bằng 1!");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50)
            .WithMessage("Số bài viết mỗi trang (pageSize) phải nằm trong khoảng từ 1 đến 50!");

        RuleFor(x => x.Sort)
            .Must(s => AllowedSorts.Contains(s.ToLowerInvariant()))
            .WithMessage("Tham số sort chỉ chấp nhận 'newest' hoặc 'hot'!");

        RuleFor(x => x.CategorySlug)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.CategorySlug))
            .WithMessage("categorySlug không được vượt quá 100 ký tự!");
    }
}
