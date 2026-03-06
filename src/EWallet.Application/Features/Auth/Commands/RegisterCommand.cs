using EWallet.Application.Common.Interfaces;
using EWallet.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace EWallet.Application.Features.Auth.Commands;

public record RegisterCommand(string FullName, string Email, string Password, DateTime DateOfBirth) : IRequest<RegisterResult>;
public record RegisterResult(bool Success, string Message);

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6)
            .Matches("[A-Z]").WithMessage("Password must contain uppercase.")
            .Matches("[0-9]").WithMessage("Password must contain digit.");
        RuleFor(x => x.DateOfBirth).LessThan(DateTime.Today.AddYears(-16))
            .WithMessage("Must be at least 16 years old.");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterResult>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IAppDbContext _context;

    public RegisterCommandHandler(UserManager<AppUser> userManager, IAppDbContext context)
    { _userManager = userManager; _context = context; }

    public async Task<RegisterResult> Handle(RegisterCommand request, CancellationToken ct)
    {
        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing != null) return new RegisterResult(false, "Email already exists.");

        var user = new AppUser
        {
            FullName = request.FullName,
            Email = request.Email,
            UserName = request.Email,
            DateOfBirth = request.DateOfBirth
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return new RegisterResult(false, string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "User");

        // Tự động tạo ví khi đăng ký
        var wallet = new Wallet
        {
            UserId = user.Id,
            AccountNumber = GenerateAccountNumber()
        };
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync(ct);

        return new RegisterResult(true, "Register successful.");
    }

    private static string GenerateAccountNumber()
        => $"EW-{DateTime.UtcNow:yyyy}{new Random().Next(100000, 999999)}";
}
