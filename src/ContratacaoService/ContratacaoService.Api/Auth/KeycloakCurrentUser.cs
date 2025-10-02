using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SharedKernel.Abstractions.Identity;

namespace ContratacaoService.Api.Auth;

public sealed class KeycloakCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KeycloakCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

    public Guid UserId
    {
        get
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            var sub = principal?.FindFirstValue("sub");
            if (string.IsNullOrWhiteSpace(sub)) throw new InvalidOperationException("User claim 'sub' not found");
            if (Guid.TryParse(sub, out var id)) return id;
            return CreateDeterministicGuid(sub);
        }
    }

    private static Guid CreateDeterministicGuid(string input)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(input);
        var hash = sha.ComputeHash(bytes);
        Span<byte> guidBytes = stackalloc byte[16];
        hash.AsSpan(0, 16).CopyTo(guidBytes);
        return new Guid(guidBytes);
    }
}
