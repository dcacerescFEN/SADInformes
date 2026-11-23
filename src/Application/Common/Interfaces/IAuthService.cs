namespace Application.Common.Interfaces;

/// <summary>Usuario autenticado y usuario efectivo de auditoría.</summary>
public interface IAuthService
{
    /// <summary>Usuario preferido del principal autenticado.</summary>
    string? UserName { get; }

    /// <summary>Usuario que debe registrarse en auditoría; usa el actor si hay suplantación.</summary>
    string? AuditUserName { get; }
}
