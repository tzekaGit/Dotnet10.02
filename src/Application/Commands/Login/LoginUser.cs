using AutoMapper.Internal;
using Dotnet10.Application.Common.Exceptions;
using Dotnet10.Application.Common.Interfaces;
using Dotnet10.Application.Common.Models.RequestModels;
using Dotnet10.Domain.Entities;

namespace Dotnet10.Application.Commands.Login;

public sealed record AuthenticationResult(string AccessToken, DateTime ExpiresAt, IReadOnlyList<string> Roles, IReadOnlyList<string> Scopes);
public sealed record LoginUserCommand(LoginRequest LoginRequest) : IRequest<AuthenticationResult>;

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthenticationResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    // Configurable thresholds (or inject via IOptions<LockoutSettings>)
    private const int MaxFailedAccessAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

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
        User? user = await _context.Users
                                 .Include(u => u.Roles)
                                 .SingleOrDefaultAsync(u => u.Email == request.LoginRequest.Email, cancellationToken);


        if (user is null)
        {
            // Avoid account enumeration by returning generic error
            throw new UnauthorizedAccessException("Invalid email or password.");
        }


        // 1. Check if the user account is currently locked out
        if (user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow)
        {
            throw new UnauthorizedAccessException("Account is temporarily locked due to multiple failed login attempts. Please try again later.");
        }

        // 2. Validate Password
        bool isPasswordValid = _passwordHasher.Verify(user.PasswordHash, request.LoginRequest.Password);

        if (!isPasswordValid)
        {
            // 3. Handle Failed Attempt
            if (user.LockoutEnabled)
            {
                user.AccessFailedCount++;

                if (user.AccessFailedCount >= MaxFailedAccessAttempts)
                {
                    user.LockoutEnd = DateTimeOffset.UtcNow.Add(LockoutDuration);
                    user.AccessFailedCount = 0; // Reset counter once locked
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            throw new UnauthorizedAccessException("Invalid email or password.");
        }


        // 4. Handle Successful Login - Reset Lockout Counters
        if (user.AccessFailedCount > 0 || user.LockoutEnd.HasValue)
        {
            user.AccessFailedCount = 0;
            user.LockoutEnd = null;
            await _context.SaveChangesAsync(cancellationToken);
        }


        if (user.Roles.Count == 0)
        {
            throw new ForbiddenAccessException();
        }

        // 5. Build Token Claims
        var roles = user.Roles;
        var roleClaims = await _context.RoleClaims
                                    .Where(rl => roles.Select(r => r.Id).Contains(rl.RoleId))
                                    .ToListAsync(cancellationToken);

        var userClaims = await _context.UserClaims
                                    .Where(cl => cl.UserId == user.Id)
                                    .ToListAsync(cancellationToken);

        var roleNames = user.Roles.Select(r => r.Name).ToList();

        var userScopes = userClaims.Where(c => c.ClaimType == "scope")
                                    .Select(c => c.ClaimValue!)
                                    .Distinct()
                                    .ToList();

        var roleScopes = roleClaims.Where(c => c.ClaimType == "scope")
                                    .Select(c => c.ClaimValue!)
                                    .Distinct()
                                    .ToList();

        var scopes = userScopes.Concat(roleScopes).Distinct().ToList();

        return _tokenService.CreateToken(user, scopes);
    }
}
