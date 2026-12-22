using FluentValidation;
using ForumFlow.Application.Common.Models;

namespace ForumFlow.Application.Posts.Queries.GetPosts;

public class GetPostsQueryValidator : AbstractValidator<GetPostsQuery>
{
    private static readonly string[] AllowedSorts = ["newest", "hot"];
    private const int MaxCategorySlugLength = 100;

    public GetPostsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(PaginationDefaults.MinPage)
            .WithMessage($"Số trang (page) phải lớn hơn hoặc bằng {PaginationDefaults.MinPage}!");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(PaginationDefaults.MinPageSize, PaginationDefaults.MaxPageSize)
            .WithMessage($"Số bài viết mỗi trang (pageSize) phải nằm trong khoảng từ {PaginationDefaults.MinPageSize} đến {PaginationDefaults.MaxPageSize}!");

        RuleFor(x => x.Sort)
            .Must(s => !string.IsNullOrWhiteSpace(s) && AllowedSorts.Contains(s.Trim(), StringComparer.OrdinalIgnoreCase))
            .WithMessage("Tham số sort chỉ chấp nhận 'newest' hoặc 'hot'!");

        RuleFor(x => x.CategorySlug)
            .MaximumLength(MaxCategorySlugLength)
            .When(x => !string.IsNullOrWhiteSpace(x.CategorySlug))
            .WithMessage($"categorySlug không được vượt quá {MaxCategorySlugLength} ký tự!");
    }
}
