using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Models.RequestModels;

namespace Dotnet10.Application.Commands.Login;

public sealed record AuthenticationResult(string AccessToken, DateTime ExpiresAt);

public sealed record LoginUserCommand(LoginRequest LoginRequest) : IRequest<AuthenticationResult>
{
    public string Email => LoginRequest.Email;
    public string Password => LoginRequest.Password;
}


public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthenticationResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginUserCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthenticationResult> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
                                 .Include(u => u.Roles) // <-- navigation property
                                 .SingleOrDefaultAsync(u => u.Email == request.Email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        var roles = user.Roles;
        var roleClaims = _context.RoleClaims
                                 .Where(rl => (roles.Select(r => r.Id).Contains(rl.RoleId)))
                                 .Select(r => r)
                                 .ToList();

        return _tokenService.CreateToken(user, roleClaims);
    }
}

