using Application.Common.Interfaces;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.TeachingManagement.TeachingLoad.Common;

internal static class TeachingLoadDepartments
{
    public static async Task<List<SpRecDocentesDepartamentosSinDecanatoResult>> ForCurrentUser(
        ISadContextProcedures procedures, IAuthService auth, CancellationToken cancellationToken)
    {
        var user = auth.UserName?.Trim();
        // The legacy procedure grants unrestricted access for an empty user.
        if (string.IsNullOrEmpty(user) || user.Length > 20 || user.Any(char.IsControl))
            throw new UnauthorizedAccessException();

        return await procedures.SpRec_DocentesDepartamentosSinDecanatoAsync(
            "SI", user, cancellationToken: cancellationToken) ?? [];
    }
}
