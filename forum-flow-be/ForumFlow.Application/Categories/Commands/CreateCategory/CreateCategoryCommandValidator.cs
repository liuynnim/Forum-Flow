using FluentValidation;

namespace ForumFlow.Application.Categories.Commands.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên danh mục (name) bắt buộc nhập!")
            .MaximumLength(100).WithMessage("Tên danh mục không được vượt quá 100 ký tự!");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Trường slug không được để trống!")
            .MaximumLength(100).WithMessage("Slug không được vượt quá 100 ký tự!")
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$")
            .When(x => !string.IsNullOrWhiteSpace(x.Slug))
            .WithMessage("Slug chỉ được chứa chữ thường, số và dấu gạch ngang (ví dụ: 'lap-trinh-web')!");

        RuleFor(x => x.Color)
            .Matches(@"^#[0-9A-Fa-f]{6}$")
            .When(x => !string.IsNullOrWhiteSpace(x.Color))
            .WithMessage("Trường color phải đúng định dạng mã màu Hex 6 ký tự (ví dụ: '#4F46E5')!");

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo((short)0)
            .WithMessage("Thứ tự hiển thị (displayOrder) phải lớn hơn hoặc bằng 0!");
    }
}
