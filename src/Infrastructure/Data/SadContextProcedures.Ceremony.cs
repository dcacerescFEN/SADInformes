using Domain.Common;
using Domain.Entities.Sad.Sp;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public partial class SadContextProcedures
{
    public virtual async Task<List<SpRecCeremoniaTitulacionEstadoAlumnosResult>?>
        SpRec_CeremoniaTitulacionEstadoAlumnosAsync(
            string? periodo, string? tipo_Alumno, string? mencion,
            OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = System.Data.ParameterDirection.Output,
            SqlDbType = System.Data.SqlDbType.Int,
        };
        var parameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 10, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Mencion", Size = 10, Value = mencion ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecCeremoniaTitulacionEstadoAlumnosResult>(
            "EXEC @returnValue = [dbo].[spRec_CeremoniaTitulacionEstadoAlumnos] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Mencion = @Mencion",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

        public virtual async Task<int> SpMod_CeremoniaTitulacionAlumnoAsync(string? cod_Alumno, string? periodo, string? estado, string? profesor1, string? txtOtroProfesor, string? txtNombreInvitado1, string? txtApellidoInvitado1, string? txtCorreoInvitado1, string? txtVinculoInvitado1, string? txtNombreInvitado2, string? txtApellidoInvitado2, string? txtCorreoInvitado2, string? txtVinculoInvitado2, string? txtNombreInvitado3, string? txtApellidoInvitado3, string? txtCorreoInvitado3, string? txtVinculoInvitado3, string? txtDireccion, string? txtComuna, string? txtCodPostal, string? periodoFuturo, string? pC, string? navegador, string? usuario, string? cod_Profesor1, string? cod_Profesor2, string? profesor2, int? txtNroTelefono, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            var parameterreturnValue = new SqlParameter
            {
                ParameterName = "returnValue",
                Direction = System.Data.ParameterDirection.Output,
                SqlDbType = System.Data.SqlDbType.Int,
            };

            var sqlParameters = new []
            {
                new SqlParameter
                {
                    ParameterName = "Cod_Alumno",
                    Size = 20,
                    Value = cod_Alumno ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Periodo",
                    Size = 5,
                    Value = periodo ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Estado",
                    Size = 20,
                    Value = estado ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Profesor1",
                    Size = 100,
                    Value = profesor1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtOtroProfesor",
                    Size = 255,
                    Value = txtOtroProfesor ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtNombreInvitado1",
                    Size = 255,
                    Value = txtNombreInvitado1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtApellidoInvitado1",
                    Size = 255,
                    Value = txtApellidoInvitado1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtCorreoInvitado1",
                    Size = 255,
                    Value = txtCorreoInvitado1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtVinculoInvitado1",
                    Size = 255,
                    Value = txtVinculoInvitado1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtNombreInvitado2",
                    Size = 255,
                    Value = txtNombreInvitado2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtApellidoInvitado2",
                    Size = 255,
                    Value = txtApellidoInvitado2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtCorreoInvitado2",
                    Size = 255,
                    Value = txtCorreoInvitado2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtVinculoInvitado2",
                    Size = 255,
                    Value = txtVinculoInvitado2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtNombreInvitado3",
                    Size = 255,
                    Value = txtNombreInvitado3 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtApellidoInvitado3",
                    Size = 255,
                    Value = txtApellidoInvitado3 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtCorreoInvitado3",
                    Size = 255,
                    Value = txtCorreoInvitado3 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtVinculoInvitado3",
                    Size = 255,
                    Value = txtVinculoInvitado3 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtDireccion",
                    Size = 255,
                    Value = txtDireccion ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtComuna",
                    Size = 255,
                    Value = txtComuna ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtCodPostal",
                    Size = 255,
                    Value = txtCodPostal ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "PeriodoFuturo",
                    Size = 5,
                    Value = periodoFuturo ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "PC",
                    Size = 50,
                    Value = pC ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Navegador",
                    Size = 50,
                    Value = navegador ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Usuario",
                    Size = 20,
                    Value = usuario ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Cod_Profesor1",
                    Size = 20,
                    Value = cod_Profesor1 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Cod_Profesor2",
                    Size = 20,
                    Value = cod_Profesor2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "Profesor2",
                    Size = 100,
                    Value = profesor2 ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.VarChar,
                },
                new SqlParameter
                {
                    ParameterName = "txtNroTelefono",
                    Value = txtNroTelefono ?? Convert.DBNull,
                    SqlDbType = System.Data.SqlDbType.Int,
                },
                parameterreturnValue,
            };
            var _ = await context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[spMod_CeremoniaTitulacionAlumno] @Cod_Alumno = @Cod_Alumno, @Periodo = @Periodo, @Estado = @Estado, @Profesor1 = @Profesor1, @txtOtroProfesor = @txtOtroProfesor, @txtNombreInvitado1 = @txtNombreInvitado1, @txtApellidoInvitado1 = @txtApellidoInvitado1, @txtCorreoInvitado1 = @txtCorreoInvitado1, @txtVinculoInvitado1 = @txtVinculoInvitado1, @txtNombreInvitado2 = @txtNombreInvitado2, @txtApellidoInvitado2 = @txtApellidoInvitado2, @txtCorreoInvitado2 = @txtCorreoInvitado2, @txtVinculoInvitado2 = @txtVinculoInvitado2, @txtNombreInvitado3 = @txtNombreInvitado3, @txtApellidoInvitado3 = @txtApellidoInvitado3, @txtCorreoInvitado3 = @txtCorreoInvitado3, @txtVinculoInvitado3 = @txtVinculoInvitado3, @txtDireccion = @txtDireccion, @txtComuna = @txtComuna, @txtCodPostal = @txtCodPostal, @PeriodoFuturo = @PeriodoFuturo, @PC = @PC, @Navegador = @Navegador, @Usuario = @Usuario, @Cod_Profesor1 = @Cod_Profesor1, @Cod_Profesor2 = @Cod_Profesor2, @Profesor2 = @Profesor2, @txtNroTelefono = @txtNroTelefono", sqlParameters, cancellationToken ?? CancellationToken.None);

            returnValue?.SetValue(parameterreturnValue.Value);

            return _;
        }



    public virtual async Task<List<SpRecCeremoniaTitulacionAlumnosDisponiblesResult>?>
        SpRec_CeremoniaTitulacionAlumnosDisponiblesAsync(
            string? periodoPromocion, string? periodoCeremonia, string? tipo_Alumno,
            string? mencion, string? textoBusqueda, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = System.Data.ParameterDirection.Output,
            SqlDbType = System.Data.SqlDbType.Int,
        };
        var parameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "PeriodoPromocion", Size = 5, Value = periodoPromocion ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "PeriodoCeremonia", Size = 5, Value = periodoCeremonia ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 10, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Mencion", Size = 10, Value = mencion ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TextoBusqueda", Size = 1000, Value = textoBusqueda ?? (object)DBNull.Value, SqlDbType = System.Data.SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecCeremoniaTitulacionAlumnosDisponiblesResult>(
            "EXEC @returnValue = [dbo].[spRec_CeremoniaTitulacionAlumnosDisponibles] @PeriodoPromocion = @PeriodoPromocion, @PeriodoCeremonia = @PeriodoCeremonia, @Tipo_Alumno = @Tipo_Alumno, @Mencion = @Mencion, @TextoBusqueda = @TextoBusqueda",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

}
