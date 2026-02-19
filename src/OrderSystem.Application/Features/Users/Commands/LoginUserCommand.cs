using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OrderSystem.Application.Common.Exceptions;
using OrderSystem.Application.Common.Interfaces;

namespace OrderSystem.Application.Features.Users.Commands;

public class LoginUserCommand : IRequest<string>
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(v => v.Email).NotEmpty().EmailAddress();
        RuleFor(v => v.Password).NotEmpty();
    }
}

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public LoginUserCommandHandler(IApplicationDbContext context, IJwtTokenGenerator jwtTokenGenerator)
    {
        _context = context;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<string> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user == null || user.PasswordHash != request.Password) // Simple check
        {
            throw new OrderSystem.Application.Common.Exceptions.ValidationException(new[] { new FluentValidation.Results.ValidationFailure("Login", "Invalid email or password.") });
        }

        return _jwtTokenGenerator.GenerateToken(user);
    }
}
