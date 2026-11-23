using System.Security.Claims;
using Application.Common.Interfaces;

namespace WebApi.Services;

/// <summary>Obtiene el usuario autenticado y el usuario de auditoría desde Keycloak.</summary>
public sealed class AuthService(IHttpContextAccessor httpContextAccessor) : IAuthService
{
    private const string ActorUserNameClaimType = "actor_username";

    public string? UserName =>
        $"{httpContextAccessor.HttpContext?.User?.FindFirstValue("preferred_username")?.Split('@').FirstOrDefault()}";

    public string? AuditUserName =>
        httpContextAccessor.HttpContext?.User?.FindFirstValue(ActorUserNameClaimType) ?? UserName;
}
