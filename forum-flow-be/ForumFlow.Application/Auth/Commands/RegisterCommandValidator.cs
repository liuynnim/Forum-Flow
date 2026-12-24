using FluentValidation;

namespace ForumFlow.Application.Auth.Commands;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username không được để trống!")
            .Length(3, 50).When(x => !string.IsNullOrWhiteSpace(x.Username))
            .WithMessage("Username phải có từ 3 đến 50 ký tự!")
            .Matches("^[a-z0-9_-]+$").When(x => !string.IsNullOrWhiteSpace(x.Username))
            .WithMessage("Username chỉ được chứa chữ thường (a-z), số (0-9), dấu gạch dưới (_) và gạch ngang (-)!");

        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Tên hiển thị (displayName) không được để trống!")
            .Length(2, 100).When(x => !string.IsNullOrWhiteSpace(x.DisplayName))
            .WithMessage("Tên hiển thị phải có từ 2 đến 100 ký tự!");
        RuleFor(x => x.Email)
           .NotEmpty().WithMessage("Email không được để trống!")
           .MaximumLength(255).WithMessage("Email không được vượt quá 255 ký tự!")
           .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
           .WithMessage("Email không đúng định dạng!");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Mật khẩu không được để trống!")
            .MinimumLength(8).When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Mật khẩu phải có ít nhất 8 ký tự!")
            .MaximumLength(100).WithMessage("Mật khẩu không được vượt quá 100 ký tự!")
            .Matches("[A-Z]").When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái viết hoa!")
            .Matches("[a-z]").When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Mật khẩu phải chứa ít nhất 1 chữ cái viết thường!")
            .Matches("[0-9]").When(x => !string.IsNullOrWhiteSpace(x.Password))
            .WithMessage("Mật khẩu phải chứa ít nhất 1 chữ số!");
    }
}
