using System.Data;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

/// <summary>
/// Implementación de los procedimientos del SAD con parámetros tipados, siguiendo
/// la forma del contexto generado de SADAlumnos y SADAdministracion.
/// </summary>
public partial class SadContextProcedures(SadContext context) : ISadContextProcedures
{
    public virtual async Task<List<SpRecRegistroTesisPostgradoResult>?> SpRec_RegistroTesisPostgradoAsync(
        string? tipo_Alumno, string? modalidad, string? ingreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 50, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Ingreso", Size = 5, Value = ingreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecRegistroTesisPostgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_RegistroTesisPostgrado] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @Ingreso = @Ingreso",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosDatosPersonalesPostgradoResult>?> SpRec_AlumnosDatosPersonalesPostgradoAsync(
        string? tipo_Alumno, string? modalidad, string? ingreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 50, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Ingreso", Size = 10, Value = ingreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosDatosPersonalesPostgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosDatosPersonalesPostgrado] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @Ingreso = @Ingreso",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEvaPostgradoCursosDocentesResult>?> SpRec_EvaPostgradoCursosDocentesAsync(
        string? año, string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        await ExecuteCourseEvaluationAsync<SpRecEvaPostgradoCursosDocentesResult>(año, tipo, returnValue, cancellationToken);

    public virtual async Task<List<SpRecEvaPostgradoCursosDocentesFullTimeResult>?> SpRec_EvaPostgradoCursosDocentesFullTimeAsync(
        string? año, string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        await ExecuteCourseEvaluationAsync<SpRecEvaPostgradoCursosDocentesFullTimeResult>(año, tipo, returnValue, cancellationToken);

    private async Task<List<T>?> ExecuteCourseEvaluationAsync<T>(string? año, string? tipo,
        OutputParameter<int>? returnValue, CancellationToken? cancellationToken) where T : class
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo", Size = 2, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<T>(
            "EXEC @returnValue = [dbo].[spRec_EvaPostgradoCursosDocentes] @Año = @Año, @Tipo = @Tipo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEstadisticaEncuestaEntradaResult>?> SpRec_EstadisticaEncuestaEntradaAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var result = await context.SqlQueryAsync<SpRecEstadisticaEncuestaEntradaResult>(
            "EXEC @returnValue = [dbo].[spRec_EstadisticaEncuestaEntrada]", [parameterreturnValue],
            cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecInformePostgradoProfesoresGCIResult>?> SpRec_InformePostgradoProfesoresGCIAsync(
        string? anioDefensa, string? tipoAlumno, string? modalidad, string? anioIngreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        await ExecuteDefenseAsync<SpRecInformePostgradoProfesoresGCIResult>(
            "SpRec_InformePostgradoProfesoresGCI", anioDefensa, tipoAlumno, modalidad, anioIngreso,
            returnValue, cancellationToken);

    public virtual async Task<List<SpRecInformePostgradoProfesoresGCI2Result>?> SpRec_InformePostgradoProfesoresGCI2Async(
        string? anioDefensa, string? tipoAlumno, string? modalidad, string? anioIngreso,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        await ExecuteDefenseAsync<SpRecInformePostgradoProfesoresGCI2Result>(
            "SpRec_InformePostgradoProfesoresGCI2", anioDefensa, tipoAlumno, modalidad, anioIngreso,
            returnValue, cancellationToken);

    private async Task<List<T>?> ExecuteDefenseAsync<T>(string procedure, string? anioDefensa,
        string? tipoAlumno, string? modalidad, string? anioIngreso,
        OutputParameter<int>? returnValue, CancellationToken? cancellationToken) where T : class
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "AnioDefensa", Size = 100, Value = anioDefensa ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TipoAlumno", Size = 100, Value = tipoAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 100, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AnioIngreso", Size = 100, Value = anioIngreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<T>(
            $"EXEC @returnValue = [dbo].[{procedure}] @AnioDefensa = @AnioDefensa, @TipoAlumno = @TipoAlumno, @Modalidad = @Modalidad, @AnioIngreso = @AnioIngreso",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecTipoAlumnosPostgradoResult>?> SpRecTipoAlumnosPostgradoAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecTipoAlumnosPostgradoResult>(
            "EXEC @returnValue = [dbo].[SpRecTipoAlumnosPostgrado]", [parameterreturnValue], cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecModalidadesPostgradoResult>?> SpRecModalidadesPostgradoAsync(
        string? tipoAlumno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "TipoAlumno", Size = 100, Value = tipoAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecModalidadesPostgradoResult>(
            "EXEC @returnValue = [dbo].[SpRecModalidadesPostgrado] @TipoAlumno = @TipoAlumno",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecCatedrasAreasXPagosProfesoresResult>?> SpRec_CatedrasAreasXPagosProfesoresAsync(
        string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Año", Size = 10, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecCatedrasAreasXPagosProfesoresResult>(
            "EXEC @returnValue = [dbo].[spRec_CatedrasAreasXPagosProfesores] @Año = @Año",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecCatedrasAreasReportePostgradoResult>?> SpRec_CatedrasAreas_ReportePostgradoAsync(
        string? año1, string? año2, OutputParameter<int>? returnValue = null,
        CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Año1", Size = 10, Value = año1 ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año2", Size = 10, Value = año2 ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecCatedrasAreasReportePostgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_CatedrasAreas_ReportePostgrado] @Año1 = @Año1, @Año2 = @Año2",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecProfesoresVigenciasResult>?> SpRec_ProfesoresVigenciasAsync(
        string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Año", Size = 10, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecProfesoresVigenciasResult>(
            "EXEC @returnValue = [dbo].[spRec_ProfesoresVigencias] @Año = @Año",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosMatriculadosPostgradoResult>?> SpRec_AlumnosMatriculadosPostgradoAsync(
        string? modalidad, string? anio, OutputParameter<int>? returnValue = null,
        CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Anio", Size = 5, Value = anio ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosMatriculadosPostgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosMatriculadosPostgrado] @Modalidad = @Modalidad, @Anio = @Anio",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCuadroDeHonorPosgradoResult>?> SpRec_AlumnosCuadroDeHonorPosgradoAsync(
        string? tipo_Alumno, string? modalidad, string? añoIngreso, string? año,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AñoIngreso", Size = 4, Value = añoIngreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCuadroDeHonorPosgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCuadroDeHonorPosgrado] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @AñoIngreso = @AñoIngreso, @Año = @Año",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCuadroDeHonorResult>?> SpRec_AlumnosCuadroDeHonorAsync(
        string? carrera, string? añoIngreso, string? año,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AñoIngreso", Size = 4, Value = añoIngreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCuadroDeHonorResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCuadroDeHonor] @Carrera = @Carrera, @AñoIngreso = @AñoIngreso, @Año = @Año",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosTiposAlumnoResult>?> spRec_EncuestaGraduados_TiposAlumnoAsync(
        string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "IncluirTodos", Size = 2, Value = incluirTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Usuario", Size = 20, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosTiposAlumnoResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_TiposAlumno] @IncluirTodos = @IncluirTodos, @Usuario = @Usuario",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosAlumnosResult>?> spRec_EncuestaGraduados_AlumnosAsync(
        string? tipo_Alumno, string? modalidad, string? año, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosAlumnosResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_Alumnos] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @Año = @Año",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<int> spCre_EncuestaGraduados_Ins_AlumnoAsync(
        string? cod_Alumno, string? periodo, string? fecha_Egreso, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 30, Value = cod_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Fecha_Egreso", Size = 40, Value = fecha_Egreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spCre_EncuestaGraduados_Ins_Alumno] @Cod_Alumno = @Cod_Alumno, @Periodo = @Periodo, @Fecha_Egreso = @Fecha_Egreso",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteTeachersAsync("I", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIIAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteTeachersAsync("II", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosProfesoresResult>?> spRec_EncuestaGraduadosEstadisticasProfesoresIIIAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteTeachersAsync("III", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);

    private async Task<List<SpRecEncuestaGraduadosProfesoresResult>?> ExecuteTeachersAsync(string question,
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue, CancellationToken? cancellationToken)
    {
        var procedure = question switch
        {
            "I" => "spRec_EncuestaGraduados_Estadisticas_ProfesoresI",
            "II" => "spRec_EncuestaGraduados_Estadisticas_ProfesoresII",
            "III" => "spRec_EncuestaGraduados_Estadisticas_ProfesoresIII",
            _ => throw new ArgumentOutOfRangeException(nameof(question)),
        };
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosProfesoresResult>(
            $"EXEC @returnValue = [dbo].[{procedure}] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosInsatisfaccionResult>?> spRec_EncuestaGraduadosEstadisticasInsatisfaccionAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosInsatisfaccionResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_EstadisticasInsatisfaccion] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosDetalleProfResult>?> spRec_EncuestaGraduadosEstadisticasDetalleProfAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, string? profesor, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Profesor", Size = 20, Value = profesor ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosDetalleProfResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_Estadisticas_DetallesProf] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @Profesor = @Profesor",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosQ8Result>?> spRec_EncuestaGraduadosEstadisticasQ8Async(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosQ8Result>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduadosEstadisticasQ8] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosQ11Result>?> spRec_EncuestaGraduadosEstadisticasQ11Async(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosQ11Result>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduadosEstadisticasQ11] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ1Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q1", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ2Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q2", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ3Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q3", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ4Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q4", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ5Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q5", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ6Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q6", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ17Async(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q17", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);
    public virtual Task<List<SpRecEncuestaGraduadosLikertResult>?> spRec_EncuestaGraduadosEstadisticasQ7Async(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ExecuteLikertAsync("Q7", periodo, tipo_Alumno, modalidad, returnValue, cancellationToken);

    private async Task<List<SpRecEncuestaGraduadosLikertResult>?> ExecuteLikertAsync(string question,
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue, CancellationToken? cancellationToken)
    {
        var procedure = question switch
        {
            "Q1" => "spRec_EncuestaGraduadosEstadisticasQ1",
            "Q2" => "spRec_EncuestaGraduadosEstadisticasQ2",
            "Q3" => "spRec_EncuestaGraduadosEstadisticasQ3",
            "Q4" => "spRec_EncuestaGraduadosEstadisticasQ4",
            "Q5" => "spRec_EncuestaGraduadosEstadisticasQ5",
            "Q6" => "spRec_EncuestaGraduadosEstadisticasQ6",
            "Q7" => "spRec_EncuestaGraduadosEstadisticasQ7",
            "Q17" => "spRec_EncuestaGraduadosEstadisticasQ17",
            _ => throw new ArgumentOutOfRangeException(nameof(question)),
        };
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosLikertResult>(
            $"EXEC @returnValue = [dbo].[{procedure}] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosPeriodosResult>?> spRec_EncuestaGraduados_PeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosPeriodosResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_Periodos]", [parameterreturnValue], cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosEstadisticasResult>?> spRec_EncuestaGraduados_EstadisticasAsync(
        string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 10, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosEstadisticasResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_Estadisticas] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaGraduadosModalidadesResult>?> spRec_EncuestaGraduados_ModalidadesAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo", Size = 30, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaGraduadosModalidadesResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaGraduados_Modalidades] @Tipo = @Tipo", sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosXPeriodoXTipoAlumnoXModalidadResult>?> SpRec_AlumnosXPeriodoXTipo_AlumnoXModalidadAsync(
        string? periodo, string? tipo_Alumno, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosXPeriodoXTipoAlumnoXModalidadResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosXPeriodoXTipo_AlumnoXModalidad] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaDocenteXCursoResult>?> SpRec_Encuesta_DocenteXCursoAsync(
        string? periodo, string? tipo_Alumno, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaDocenteXCursoResult>(
            "EXEC @returnValue = [dbo].[spRec_Encuesta_DocenteXCurso] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodosAcademicosProgramacionResult>?> SpRec_PeriodosAcademicosProgramacionAsync(
        string? limite, int? modo, string? conTodos, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Limite", Size = 20, Value = limite ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modo", Value = modo ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "ConTodos", Size = 2, Value = conTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo", Size = 100, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecPeriodosAcademicosProgramacionResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodosAcademicosProgramacion] @Limite = @Limite, @Modo = @Modo, @ConTodos = @ConTodos, @Tipo = @Tipo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAreasCatedrasResult>?> SpRec_AreasCatedrasAsync(
        int? conTodo, int? enIngles,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "ConTodo", Value = conTodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "EnIngles", Value = enIngles ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
        };
        var result = await context.SqlQueryAsync<SpRecAreasCatedrasResult>(
            "EXEC @returnValue = [dbo].[spRec_AreasCatedras] @ConTodo = @ConTodo, @EnIngles = @EnIngles",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecProgramacionDocenteResumidaResult>?> SpRec_ProgramacionDocenteResumidaAsync(
        string? periodo, string? coordinacion, string? area,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Coordinacion", Size = 10, Value = coordinacion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Area", Size = 100, Value = area ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecProgramacionDocenteResumidaResult>(
            "EXEC @returnValue = [dbo].[spRec_ProgramacionDocenteResumida] @Periodo = @Periodo, @Coordinacion = @Coordinacion, @Area = @Area",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecProgramacionDocenteXDecretoResult>?> SpRec_ProgramacionDocenteXDecretoAsync(
        string? periodo, string? decreto, string? tipoPeriodo, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Decreto", Size = 50, Value = decreto ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TipoPeriodo", Size = 20, Value = tipoPeriodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Escuela", Size = 20, Value = escuela ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecProgramacionDocenteXDecretoResult>(
            "EXEC @returnValue = [dbo].[spRec_ProgramacionDocenteXDecreto] @Periodo = @Periodo, @Decreto = @Decreto, @TipoPeriodo = @TipoPeriodo, @Escuela = @Escuela",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecCruceCursosResult>?> SpRec_CruceCursosAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecCruceCursosResult>(
            "EXEC @returnValue = [dbo].[spRec_CruceCursos] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecCursosSistemaAsignacionSalasResult>?> SpRec_CursosSistemaAsignacionSalasAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecCursosSistemaAsignacionSalasResult>(
            "EXEC @returnValue = [dbo].[spRec_CursosSistemaAsignacionSalas] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPersonasSinFotosResult>?> SpRec_SAD_SAD_PersonasSinFotosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[] { parameterreturnValue };
        var result = await context.SqlQueryAsync<SpRecPersonasSinFotosResult>(
            "EXEC @returnValue = [dbo].[spRec_SAD_SAD_PersonasSinFotos]",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecReduccionCargasResult>?> SpRec_ReduccionCargasAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecReduccionCargasResult>(
            "EXEC @returnValue = [dbo].[spRec_ReduccionCargas] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosConSolicitudesPermanenciaNoResueltasResult>?> SpRec_AlumnosConSolicitudesPermanenciaNoResueltasAsync(
        string? tipoAlumno, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipoAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosConSolicitudesPermanenciaNoResueltasResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosConSolicitudesPermanenciaNoResueltas] @Tipo_Alumno = @Tipo_Alumno, @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnoSolicitudesResult>?> SpRec_AlumnoSolicitudesAsync(
        string? codAlumno, string? filtro,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Filtro", Size = 30, Value = filtro ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnoSolicitudesResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnoSolicitudes] @Cod_Alumno = @Cod_Alumno, @Filtro = @Filtro",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnoReprobadasCoreResult>?> SpRec_AlumnoReprobadasCoreAsync(
        string? codAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnoReprobadasCoreResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnoReprobadasCore] @Cod_Alumno = @Cod_Alumno",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosEgresadosMasTresAnosResult>?> SpRec_AlumnosEgresadosMasTresAnosAsync(
        string? periodoActual,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "PeriodoActual", Size = 5, Value = periodoActual ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosEgresadosMasTresAnosResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosEgresadosMasTresAños] @PeriodoActual = @PeriodoActual",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecExpedientesNoAbiertosResult>?> SpRec_ExpedientesNoAbiertosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecExpedientesNoAbiertosResult>(
            "EXEC @returnValue = [dbo].[spRec_ExpedientesNoAbiertos]",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecExpedientesAbiertosXPeriodoResult>?> SpRec_ExpedientesAbiertosXPeriodoAsync(
        string? desde, string? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Desde", Size = 20, Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Hasta", Size = 20, Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecExpedientesAbiertosXPeriodoResult>(
            "EXEC [dbo].[spRec_ExpedientesAbiertosXPeriodo] @Desde = @Desde, @Hasta = @Hasta",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecRankingEgresoXGrupoResult>?> SpRec_RankingEgresoXGrupoAsync(
        string? grupo, string? periodo, string? rankingPorPeriodo, string? ordenarPor, string? orden,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Grupo", Size = 10, Value = grupo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "RankingPorPeriodo", Size = 10, Value = rankingPorPeriodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "OrdenarPor", Size = 10, Value = ordenarPor ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Orden", Size = 10, Value = orden ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecRankingEgresoXGrupoResult>(
            "EXEC [dbo].[spRec_RankingEgresoXGrupo] @Grupo = @Grupo, @Periodo = @Periodo, @RankingPorPeriodo = @RankingPorPeriodo, @OrdenarPor = @OrdenarPor, @Orden = @Orden",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodosCausalesComiteResult>?> SpRec_PeriodosCausalesComiteAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecPeriodosCausalesComiteResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodosCausalesComite]", [parameterreturnValue],
            cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnoIndicadoresTabularResult>?> SpRec_AlumnoIndicadoresTabularAsync(
        string? codAlumno, OutputParameter<int>? returnValue = null,
        CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAlumnoIndicadoresTabularResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnoIndicadoresTabular] @Cod_Alumno = @Cod_Alumno",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEvaluacionComitePermanenciaResult>?> SpRec_EvaluacionComitePermanenciaAsync(
        string? periodo, string? anioIngreso, string? carrera,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AnioIngreso", Size = 4, Value = anioIngreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecEvaluacionComitePermanenciaResult>(
            "EXEC @returnValue = [dbo].[spRec_EvaluacionComitePermanencia] @Periodo = @Periodo, @AnioIngreso = @AnioIngreso, @Carrera = @Carrera",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAnnosIngresoCausalEliminacionComiteResult>?> SpRec_AnnosIngresoCausalEliminacionComiteAsync(
        string? periodo, string? carrera,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecAnnosIngresoCausalEliminacionComiteResult>(
            "EXEC @returnValue = [dbo].[spRec_AnnosIngresoCausalEliminacionComite] @Periodo = @Periodo, @Carrera = @Carrera",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<int> SpIns_ComitePermanenciaResolucionAsync(
        string? codSolicitud, string? codAlumno, string? periodoCausal, DateTime fechaComite,
        string? resolucion, string? autoridad, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Solicitud", Size = 30, Value = codSolicitud ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "PeriodoCausal", Size = 10, Value = periodoCausal ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "FechaComite", Value = fechaComite.Date, SqlDbType = SqlDbType.DateTime },
            new SqlParameter { ParameterName = "Resolucion", Size = 20, Value = resolucion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Autoridad", Size = 50, Value = autoridad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "UsuarioGraba", Size = 50, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spIns_ComitePermanenciaResolucion] @Cod_Solicitud = @Cod_Solicitud, @Cod_Alumno = @Cod_Alumno, @PeriodoCausal = @PeriodoCausal, @FechaComite = @FechaComite, @Resolucion = @Resolucion, @Autoridad = @Autoridad, @UsuarioGraba = @UsuarioGraba",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    /// <summary>
    /// El procedimiento no retorna código de retorno sino un SELECT con <c>Resultado</c>
    /// (1 insertada, 0 duplicada, -1 primera observación vacía), así que se lee como escalar.
    /// </summary>
    public virtual async Task<int> SpIns_ObservacionComitePermanenciaResolucionAsync(
        string? codSolicitud, string? codAlumno, string? periodoCausal, string? observacion,
        string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var token = cancellationToken ?? default;
        var connection = context.Database.GetDbConnection();
        var opened = connection.State != ConnectionState.Open;
        if (opened) await context.Database.OpenConnectionAsync(token);
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandTimeout = 120;
            var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
            command.CommandText = "EXEC @returnValue = [dbo].[spIns_ObservacionComitePermanenciaResolucion] @Cod_Solicitud = @Cod_Solicitud, @Cod_Alumno = @Cod_Alumno, @PeriodoCausal = @PeriodoCausal, @Observacion = @Observacion, @UsuarioGraba = @UsuarioGraba";
            command.Parameters.Add(parameterreturnValue);
            command.Parameters.Add(new SqlParameter { ParameterName = "Cod_Solicitud", Size = 30, Value = codSolicitud ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar });
            command.Parameters.Add(new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar });
            command.Parameters.Add(new SqlParameter { ParameterName = "PeriodoCausal", Size = 10, Value = periodoCausal ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar });
            command.Parameters.Add(new SqlParameter { ParameterName = "Observacion", Size = 1000, Value = observacion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar });
            command.Parameters.Add(new SqlParameter { ParameterName = "UsuarioGraba", Size = 50, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar });
            var result = await command.ExecuteScalarAsync(token);
            returnValue?.SetValue(parameterreturnValue.Value is int code ? code : 0);
            return result is null or DBNull ? 0 : Convert.ToInt32(result, System.Globalization.CultureInfo.InvariantCulture);
        }
        finally
        {
            if (opened) await context.Database.CloseConnectionAsync();
        }
    }

    public virtual async Task<List<SpRecAuditoriaCausalEliminacionResult>?> SpRec_AuditoriaCausalEliminacionAsync(
        string? periodo, string? carrera, string? estadoAuditoria,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "EstadoAuditoria", Size = 30, Value = estadoAuditoria ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAuditoriaCausalEliminacionResult>(
            "EXEC @returnValue = [dbo].[spRec_AuditoriaCausalEliminacion] @Periodo = @Periodo, @Carrera = @Carrera, @EstadoAuditoria = @EstadoAuditoria",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCausalEliminacionResult>?> SpRec_AlumnosCausalEliminacionAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCausalEliminacionResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCausalEliminacion] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<int> SpPro_ConfirmarCausalEliminacionAsync(
        string? codAlumno, string? periodo,
        bool primerSemestre, bool semestreNormal, bool nuevasSemestre, bool semestreVerano,
        bool reprobo2, bool reprobo3, bool reprobo4, bool mas100, bool ausencia, bool mas8,
        string? usuario, string? pc, string? proceso, string? sitAcademica,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = codAlumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AproboMenosUdPrimerSem", Value = primerSemestre, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "AproboMenosUdSemNormal", Value = semestreNormal, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "AproboMenosUdNuevasSemestre", Value = nuevasSemestre, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "AproboMenosUdSemVerano", Value = semestreVerano, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Reprobo2vez", Value = reprobo2, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Reprobo3vez", Value = reprobo3, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Reprobo4vez", Value = reprobo4, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "ReproboMas100Ud", Value = mas100, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Ausencia", Value = ausencia, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "MasDe8Anios", Value = mas8, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "UsuarioConfirma", Size = 50, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "PC", Size = 100, Value = pc ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Proceso", Size = 50, Value = proceso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "SitAcademica", Size = 25, Value = sitAcademica ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spPro_ConfirmarCausalEliminacion] @Cod_Alumno = @Cod_Alumno, @Periodo = @Periodo, @AproboMenosUdPrimerSem = @AproboMenosUdPrimerSem, @AproboMenosUdSemNormal = @AproboMenosUdSemNormal, @AproboMenosUdNuevasSemestre = @AproboMenosUdNuevasSemestre, @AproboMenosUdSemVerano = @AproboMenosUdSemVerano, @Reprobo2vez = @Reprobo2vez, @Reprobo3vez = @Reprobo3vez, @Reprobo4vez = @Reprobo4vez, @ReproboMas100Ud = @ReproboMas100Ud, @Ausencia = @Ausencia, @MasDe8Anios = @MasDe8Anios, @UsuarioConfirma = @UsuarioConfirma, @PC = @PC, @Proceso = @Proceso, @SitAcademica = @SitAcademica",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpMod_Solicitud_ImpresaAsync(
        string? codSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Solicitud", Size = 20, Value = codSolicitud ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spMod_Solicitud_Impresa] @Cod_Solicitud = @Cod_Solicitud",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<List<SpRecSolicitudesXEstadoResult>?> SpRec_SolicitudesXEstadoAsync(
        string? carrera, string? estado, string? tipoSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Estado", Size = 30, Value = estado ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Solicitud", Size = 10, Value = tipoSolicitud ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecSolicitudesXEstadoResult>(
            "EXEC @returnValue = [dbo].[spRec_SolicitudesXEstado] @Carrera = @Carrera, @Estado = @Estado, @Tipo_Solicitud = @Tipo_Solicitud",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecSolicitudesXEstadoTipoResult>?> SpRec_SolicitudesXEstado_TipoAsync(
        string? carrera, string? estado, string? tipoSolicitud,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Carrera", Size = 10, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Estado", Size = 30, Value = estado ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Solicitud", Size = 10, Value = tipoSolicitud ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecSolicitudesXEstadoTipoResult>(
            "EXEC @returnValue = [dbo].[spRec_SolicitudesXEstado_Tipo] @Carrera = @Carrera, @Estado = @Estado, @Tipo_Solicitud = @Tipo_Solicitud",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecSolicitudesProcesadasAutomaticamenteSadResult>?> SpRec_SolicitudesProcesadasAutomaticamenteSadAsync(
        string? carrera, string? periodo, string? tipoSol, string? tramitacionAutomatizada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Carrera", Size = 255, Value = carrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TipoSol", Size = 255, Value = tipoSol ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TramitacionAutomatizada", Size = 255, Value = tramitacionAutomatizada ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecSolicitudesProcesadasAutomaticamenteSadResult>(
            "EXEC @returnValue = [dbo].[spRec_SolicitudesProcesadasAutomaticamenteSad] @Carrera = @Carrera, @Periodo = @Periodo, @TipoSol = @TipoSol, @TramitacionAutomatizada = @TramitacionAutomatizada",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAuthorPublicationsResult>?> SpRec_AcreditacionResumenPublicacionesXAutorAsync(
        string? desde, string? hasta, string? area,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        object[] parameters =
        [
            resultParameter,
            new SqlParameter("Desde", SqlDbType.VarChar, 4) { Value = desde ?? (object)DBNull.Value },
            new SqlParameter("Hasta", SqlDbType.VarChar, 4) { Value = hasta ?? (object)DBNull.Value },
            new SqlParameter("Area", SqlDbType.VarChar, 50) { Value = area ?? (object)DBNull.Value },
        ];
        var rows = await context.SqlQueryAsync<SpRecAuthorPublicationsResult>(
            "EXEC @returnValue = [dbo].[spRec_AcreditacionResumenPublicacionesXAutor] @Desde = @Desde, @Hasta = @Hasta, @Area = @Area",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 90);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecPublicationMasterResult>?> SpRec_PublicacionesAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var rows = await context.SqlQueryAsync<SpRecPublicationMasterResult>(
            "EXEC @returnValue = [dbo].[spRec_Publicaciones]", [resultParameter],
            cancellationToken ?? default, commandTimeoutSeconds: 90);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecAccreditationYearResult>?> SpRec_AcreditacionAñosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var rows = await context.SqlQueryAsync<SpRecAccreditationYearResult>(
            "EXEC @returnValue = [dbo].[spRec_AcreditacionAños]", [resultParameter], cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecDepartmentFacultyProductionResult>?> SpRec_AcreditacionResumenXDepartamentoAsync(
        string? desde, string? hasta, string? departamento,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        object[] parameters =
        [
            resultParameter,
            new SqlParameter("Desde", SqlDbType.VarChar, 10) { Value = desde ?? (object)DBNull.Value },
            new SqlParameter("Hasta", SqlDbType.VarChar, 10) { Value = hasta ?? (object)DBNull.Value },
            new SqlParameter("Departamento", SqlDbType.VarChar, 100) { Value = departamento ?? (object)DBNull.Value },
        ];
        var rows = await context.SqlQueryAsync<SpRecDepartmentFacultyProductionResult>(
            "EXEC @returnValue = [dbo].[spRec_AcreditacionResumenXDepartamento] @Desde = @Desde, @Hasta = @Hasta, @Departamento = @Departamento",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecDepartmentPublicationsResult>?> SpRec_PublicacionesxDepartamentoXPicAsync(
        string? desde, string? hasta, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        object[] parameters =
        [
            resultParameter,
            new SqlParameter("Desde", SqlDbType.Char, 5) { Value = desde ?? (object)DBNull.Value },
            new SqlParameter("Hasta", SqlDbType.Char, 5) { Value = hasta ?? (object)DBNull.Value },
        ];
        var rows = await context.SqlQueryAsync<SpRecDepartmentPublicationsResult>(
            "EXEC @returnValue = [dbo].[spRec_PublicacionesxDepartamentoXPic] @Desde = @Desde, @Hasta = @Hasta",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresadosProfesoresPeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyPeriodResult>(
            "[dbo].[spRec_EncuestaEgresadosProfesoresPeriodos]", null, null, returnValue, cancellationToken, withFilters: false);

    public virtual async Task<List<SpRecGraduateSurveyTeachersSampleResult>?> SpRec_EncuestaEgresadosProfesoresMuestraAsync(
        string? tipoAlumno, string? desde, string? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Tipo_Alumno", SqlDbType.VarChar, 20) { Value = tipoAlumno ?? (object)DBNull.Value },
            new SqlParameter("Desde", SqlDbType.VarChar, 5) { Value = desde ?? (object)DBNull.Value },
            new SqlParameter("Hasta", SqlDbType.VarChar, 5) { Value = hasta ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecGraduateSurveyTeachersSampleResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaEgresadosProfesoresMuestra] @Tipo_Alumno = @Tipo_Alumno, @Desde = @Desde, @Hasta = @Hasta",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresados_PeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyPeriodResult>(
            "[dbo].[spRec_EncuestaEgresados_Periodos]", null, null, returnValue, cancellationToken, withFilters: false);

    public virtual Task<List<SpRecGraduateSurveySampleResult>?> SpRec_EncuestaEgresados_EstadisticasAsync(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveySampleResult>(
            "[dbo].[spRec_EncuestaEgresados_Estadisticas]", periodo, tipoAlumno, returnValue, cancellationToken);

    public virtual Task<List<SpRecGraduateSurveyRatingResult>?> ReadGraduateSurveyRatingsAsync(
        GraduateSurveyRating rating, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var procedure = rating switch
        {
            GraduateSurveyRating.TeachingAbility => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta1]",
            GraduateSurveyRating.AcademicQualifications => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta2]",
            GraduateSurveyRating.PartTimeTeachers => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta3]",
            GraduateSurveyRating.TeachingAssistants => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta6]",
            GraduateSurveyRating.EconomicsAssistants => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta6ME]",
            GraduateSurveyRating.AdministrationAssistants => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta6MA]",
            GraduateSurveyRating.Faculty => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta8]",
            GraduateSurveyRating.Infrastructure => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta9]",
            GraduateSurveyRating.Education => "[dbo].[spRec_EncuestaEgresadosEstadisticasPreguntaGenerales]",
            GraduateSurveyRating.Tools => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta12]",
            GraduateSurveyRating.Comparisons => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta14]",
            _ => throw new ArgumentOutOfRangeException(nameof(rating)),
        };
        return ReadGraduateSurveyAsync<SpRecGraduateSurveyRatingResult>(procedure, periodo, tipoAlumno, returnValue, cancellationToken);
    }

    public virtual Task<List<SpRecGraduateSurveyRankingResult>?> ReadGraduateSurveyRankingAsync(
        GraduateSurveyRanking ranking, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var procedure = ranking switch
        {
            GraduateSurveyRanking.Theory => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta5_G1_Conocimientos]",
            GraduateSurveyRanking.ProfessionalPractice => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta5_G2_Conocimientos]",
            GraduateSurveyRanking.Teaching => "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta5_G3_Conocimientos]",
            _ => throw new ArgumentOutOfRangeException(nameof(ranking)),
        };
        return ReadGraduateSurveyAsync<SpRecGraduateSurveyRankingResult>(procedure, periodo, tipoAlumno, returnValue, cancellationToken);
    }

    public virtual Task<List<SpRecGraduateSurveyDissatisfactionResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta4Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyDissatisfactionResult>(
            "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta4]", periodo, tipoAlumno, returnValue, cancellationToken);

    public virtual Task<List<SpRecGraduateSurveyStudyPlanResult>?> ReadGraduateSurveyStudyPlanAsync(
        bool remove, string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyStudyPlanResult>(
            remove ? "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta7_Elimina]"
                : "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta7]", periodo, tipoAlumno, returnValue, cancellationToken);

    public virtual Task<List<SpRecGraduateSurveyCommunicationResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta13Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyCommunicationResult>(
            "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta13]", periodo, tipoAlumno, returnValue, cancellationToken);

    public virtual Task<List<SpRecGraduateSurveyCommentResult>?> SpRec_EncuestaEgresadosEstadisticasPregunta18Async(
        string? periodo, string? tipoAlumno,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
        ReadGraduateSurveyAsync<SpRecGraduateSurveyCommentResult>(
            "[dbo].[spRec_EncuestaEgresadosEstadisticasPregunta18]", periodo, tipoAlumno, returnValue, cancellationToken);

    private async Task<List<T>?> ReadGraduateSurveyAsync<T>(
        string procedure, string? periodo, string? tipoAlumno, OutputParameter<int>? returnValue,
        CancellationToken? cancellationToken, bool withFilters = true) where T : class
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        object[] parameters = withFilters
            ? [
                resultParameter,
                new SqlParameter("Periodo", SqlDbType.VarChar, 5) { Value = periodo ?? (object)DBNull.Value },
                new SqlParameter("Tipo_Alumno", SqlDbType.VarChar, 30) { Value = tipoAlumno ?? (object)DBNull.Value },
            ]
            : [resultParameter];
        var arguments = withFilters ? " @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno" : "";
        var rows = await context.SqlQueryAsync<T>(
            $"EXEC @returnValue = {procedure}{arguments}", parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecSituacionesAcademicasXTipoAlumnoResult>?> SpRec_SituacionesAcademicasXTipoAlumnoAsync(
        string? tipoAlumno, string? incluirTodos,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Tipo_Alumno", SqlDbType.VarChar, 30) { Value = tipoAlumno ?? (object)DBNull.Value },
            new SqlParameter("IncluirTodos", SqlDbType.VarChar, 2) { Value = incluirTodos ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecSituacionesAcademicasXTipoAlumnoResult>(
            "EXEC @returnValue = [dbo].[spRec_SituacionesAcademicasXTipoAlumno] @Tipo_Alumno = @Tipo_Alumno, @IncluirTodos = @IncluirTodos",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecAlumnosTodoResult>?> SpRec_AlumnosTodoAsync(
        string? tipoAlumno, string? situacion, string? motivo, string? mencion,
        string? periodoIngreso, string? periodoCursado, string? periodoEgreso, string? decreto,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("TipoAlumno", SqlDbType.VarChar, 30) { Value = tipoAlumno ?? (object)DBNull.Value },
            new SqlParameter("Situacion", SqlDbType.VarChar, 25) { Value = situacion ?? (object)DBNull.Value },
            new SqlParameter("Motivo", SqlDbType.VarChar, 50) { Value = motivo ?? (object)DBNull.Value },
            new SqlParameter("Mencion", SqlDbType.VarChar, 2) { Value = mencion ?? (object)DBNull.Value },
            new SqlParameter("PeriodoIngreso", SqlDbType.VarChar, 5) { Value = periodoIngreso ?? (object)DBNull.Value },
            new SqlParameter("PeriodoCursado", SqlDbType.VarChar, 5) { Value = periodoCursado ?? (object)DBNull.Value },
            new SqlParameter("PeriodoEgreso", SqlDbType.VarChar, 5) { Value = periodoEgreso ?? (object)DBNull.Value },
            new SqlParameter("Decreto", SqlDbType.VarChar, 30) { Value = decreto ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecAlumnosTodoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosTodo] @TipoAlumno = @TipoAlumno, @Situacion = @Situacion, @Motivo = @Motivo, @Mencion = @Mencion, "
                + "@PeriodoIngreso = @PeriodoIngreso, @PeriodoCursado = @PeriodoCursado, @PeriodoEgreso = @PeriodoEgreso, @Decreto = @Decreto",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecSeeRecordRequestPeriodResult>> SpRec_SAD_Periodos_Academicos_Listado_Solicitud_ActasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var rows = await context.SqlQueryAsync<SpRecSeeRecordRequestPeriodResult>(
            "EXEC @returnValue = [dbo].[spRec_SAD_Periodos_Academicos_Listado_Solicitud_Actas]",
            [resultParameter], cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecSeePendingRecordsResult>> SpRec_Informe_SEE_ListadoBaseActasPendientesAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            new SqlParameter("Periodo", SqlDbType.VarChar, 5) { Value = periodo ?? (object)DBNull.Value },
            resultParameter,
        };
        var rows = await context.SqlQueryAsync<SpRecSeePendingRecordsResult>(
            "EXEC @returnValue = [dbo].[spRec_Informe_SEE_ListadoBaseActasPendientes] @Periodo = @Periodo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecSeeRecordRequestBaseResult>> SpRec_Informe_SEE_ListadoBaseActasAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            new SqlParameter("Periodo", SqlDbType.VarChar, 5) { Value = periodo ?? (object)DBNull.Value },
            resultParameter,
        };

        // SQL returns FechaExamen twice. Give the empty column its own name for EF materialization.
        var rows = await context.SqlQueryAsync<SpRecSeeRecordRequestBaseResult>(
            """
            EXEC @returnValue = [dbo].[spRec_Informe_SEE_ListadoBaseActas] @Periodo = @Periodo
            WITH RESULT SETS ((
                Periodo varchar(20) NOT NULL, Nom_Catedra nvarchar(300) NULL, Cod_Catedra varchar(30) NOT NULL,
                Cod_Seccion varchar(2) NOT NULL, FechaExamen varchar(10) NOT NULL, FechaExamenManual varchar(1) NOT NULL,
                FechaTope varchar(1) NOT NULL, Cantidad int NOT NULL, Pendientes int NOT NULL, Nombre varchar(403) NULL,
                CorreoFen varchar(29) NOT NULL, CorreoPersonal varchar(255) NOT NULL
            ))
            """,
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecUndergraduateProfessorsResult>?> SpRec_Informe_NexoComunicacion_ProfesoresPregradoAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            new SqlParameter("Periodo", SqlDbType.VarChar, 5) { Value = periodo ?? (object)DBNull.Value },
            resultParameter,
        };
        var rows = await context.SqlQueryAsync<SpRecUndergraduateProfessorsResult>(
            "EXEC @returnValue = [dbo].[spRec_Informe_NexoComunicacion_ProfesoresPregrado] @Periodo = @Periodo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecOrganismosResult>> SpRec_SeleccionesDeportivasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var rows = await context.SqlQueryAsync<SpRecOrganismosResult>(
            "EXEC @returnValue = [dbo].[spRec_SeleccionesDeportivas]", [resultParameter], cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecOrganismoPeriodosResult>> SpRec_SeleccionesDeportivasPeriodosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var rows = await context.SqlQueryAsync<SpRecOrganismoPeriodosResult>(
            "EXEC @returnValue = [dbo].[spRec_SeleccionesDeportivasPeriodos]", [resultParameter], cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecSeleccionadosDeportivosResult>> SpRec_SeleccionadosDeportivosAsync(
        string? periodo, string? seleccion,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            new SqlParameter("Periodo", SqlDbType.VarChar, 50) { Value = periodo ?? (object)DBNull.Value },
            new SqlParameter("Seleccion", SqlDbType.VarChar, 50) { Value = seleccion ?? (object)DBNull.Value },
            resultParameter,
        };
        var rows = await context.SqlQueryAsync<SpRecSeleccionadosDeportivosResult>(
            "EXEC @returnValue = [dbo].[spRec_SeleccionadosDeportivos] @Periodo = @Periodo, @Seleccion = @Seleccion",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecTipoCargaAuditoriaResult>?> SpRec_TipoCargaAuditoriaAsync(
        string? catedra, string? profesor, string? username,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            new SqlParameter("Catedra", SqlDbType.NVarChar, 50) { Value = catedra ?? (object)DBNull.Value },
            new SqlParameter("Profesor", SqlDbType.NVarChar, 50) { Value = profesor ?? (object)DBNull.Value },
            new SqlParameter("Username", SqlDbType.NVarChar, 50) { Value = username ?? (object)DBNull.Value },
            resultParameter,
        };
        var rows = await context.SqlQueryAsync<SpRecTipoCargaAuditoriaResult>(
            "EXEC @returnValue = [dbo].[spRec_TipoCargaAuditoria] @Catedra = @Catedra, @Profesor = @Profesor, @Username = @Username",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecOrganismosResult>> SpRec_OrganismosAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Tipo", SqlDbType.VarChar, 50) { Value = tipo ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecOrganismosResult>(
            "EXEC @returnValue = [dbo].[spRec_Organismos] @Tipo = @Tipo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecOrganismoPeriodosResult>> SpRec_OrganismoPeriodosAsync(
        string? organismo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Organismo", SqlDbType.VarChar, 50) { Value = organismo ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecOrganismoPeriodosResult>(
            "EXEC @returnValue = [dbo].[spRec_OrganismoPeriodos] @Organismo = @Organismo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecOrganismosParticipantesResult>> SpRec_OrganismosParticipantesAsync(
        string? periodo, string? organismo, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Periodo", SqlDbType.VarChar, 50) { Value = periodo ?? (object)DBNull.Value },
            new SqlParameter("Organismo", SqlDbType.VarChar, 50) { Value = organismo ?? (object)DBNull.Value },
            new SqlParameter("Tipo", SqlDbType.VarChar, 50) { Value = tipo ?? (object)DBNull.Value },
        };
        // The legacy result contains Situacion twice. Give the second column its own name for EF.
        var rows = await context.SqlQueryAsync<SpRecOrganismosParticipantesResult>(
            """
            EXEC @returnValue = [dbo].[spRec_OrganismosParticipantes] @Periodo = @Periodo, @Organismo = @Organismo, @Tipo = @Tipo
            WITH RESULT SETS ((
                Nombre varchar(100), Periodo varchar(50), Organismo varchar(50), Cargo varchar(50),
                Observaciones varchar(500), Cod_Persona varchar(20), Cod_Alumno varchar(20), Situacion varchar(76),
                Carrera varchar(30), SituacionRepetida varchar(76), UdAprobadas int, UdReprobadas int,
                PeriodoAnterior varchar(50), PromedioPeriodoAnterior decimal(5,3), PromedioAcumulado decimal(5,3)
            ))
            """,
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecEjecutivosResult>?> SpRec_EjecutivosAsync(
        int? modo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Modo", SqlDbType.Int) { Value = modo ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecEjecutivosResult>(
            "EXEC @returnValue = [dbo].[spRec_Ejecutivos] @Modo = @Modo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecAlumnosConNotasPendientesResult>?> SpRec_AlumnosConNotasPendientesAsync(
        string? periodo, string? ejecutivo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var resultParameter = new SqlParameter("returnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var parameters = new object[]
        {
            resultParameter,
            new SqlParameter("Periodo", SqlDbType.VarChar, 5) { Value = periodo ?? (object)DBNull.Value },
            new SqlParameter("Ejecutivo", SqlDbType.VarChar, 30) { Value = ejecutivo ?? (object)DBNull.Value },
        };
        var rows = await context.SqlQueryAsync<SpRecAlumnosConNotasPendientesResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosConNotasPendientes] @Periodo = @Periodo, @Ejecutivo = @Ejecutivo",
            parameters, cancellationToken ?? default);
        returnValue?.SetValue(resultParameter.Value);
        return rows;
    }

    public virtual async Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
        string? limite, int? modo, string? conTodos, string? tipo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Limite", Size = 20, Value = limite ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modo", Value = modo ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "ConTodos", Size = 2, Value = conTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo", Size = 10, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecPeriodosAcademicosResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodosAcademicos] @Limite = @Limite, @Modo = @Modo, @ConTodos = @ConTodos, @Tipo = @Tipo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodoDisponibilidadResult>?> SpRec_PeriodoDisponibilidadAsync(
        string? uname,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Uname", Size = 20, Value = uname ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecPeriodoDisponibilidadResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodoDisponibilidad] @Uname = @Uname",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecFEProgramacionDocenteResult>?> SpRec_FE_ProgramacionDocenteAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecFEProgramacionDocenteResult>(
            "EXEC @returnValue = [dbo].[spRec_FE_ProgramacionDocente] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecFEDisponibilidadObservacionesResult>?> SpRec_FE_DisponibilidadObservacionesAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecFEDisponibilidadObservacionesResult>(
            "EXEC @returnValue = [dbo].[spRec_FE_DisponibilidadObservaciones] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodoDisponibilidadDatosXPeriodoResult>?> SpRec_PeriodoDisponibilidad_DatosXPeriodoAsync(
        string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecPeriodoDisponibilidadDatosXPeriodoResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodoDisponibilidad_DatosXPeriodo] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<int> SpMOD_FE_TipoModuloCatedrasAsync(
        string? codCatedra, string? codSeccion, int? tipoModulo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Catedra", Size = 15, Value = codCatedra ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Cod_Seccion", Size = 15, Value = codSeccion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo_Modulo", Value = tipoModulo ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spMOD_FE_TipoModuloCatedras] @Cod_Catedra = @Cod_Catedra, @Cod_Seccion = @Cod_Seccion, @Tipo_Modulo = @Tipo_Modulo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpMOD_FE_ModulosCascadaFinalAsync(
        int? id, string? moduloCascada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Id", Value = id ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "ModuloCascada", Size = 15, Value = moduloCascada ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spMOD_FE_ModulosCascadaFinal] @Id = @Id, @ModuloCascada = @ModuloCascada",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpINS_FE_ModulosCascadaFinalAsync(
        string? periodo, string? codPersona, int? idModulo, string? moduloCascada,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Cod_Persona", Size = 15, Value = codPersona ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "IdModulo", Value = idModulo ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "ModuloCascada", Size = 15, Value = moduloCascada ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spINS_FE_ModulosCascadaFinal] @Periodo = @Periodo, @Cod_Persona = @Cod_Persona, @IdModulo = @IdModulo, @ModuloCascada = @ModuloCascada",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpELI_DisponibilidadesAsync(
        string? codPersona, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Cod_Persona", Size = 15, Value = codPersona ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spELI_Disponibilidades] @Cod_Persona = @Cod_Persona, @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpMod_PeriodoDisponibilidad_DatosXPeriodoAsync(
        string? periodo, string? fechaInicio, string? fechaTermino, string? horaIncio,
        string? horaTermino, string? textoFechaCorreoDisponibilidad, bool? periodoProceso,
        string? textoFechaRezadadoCorreoDisponibilidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "FechaInicio", Size = 30, Value = fechaInicio ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "FechaTermino", Size = 30, Value = fechaTermino ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "HoraIncio", Size = 20, Value = horaIncio ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "HoraTermino", Size = 20, Value = horaTermino ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "TextoFechaCorreoDisponibilidad", Size = 100, Value = textoFechaCorreoDisponibilidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "PeriodoProceso", Value = periodoProceso ?? false, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "TextoFechaRezadadoCorreoDisponibilidad", Size = 100, Value = textoFechaRezadadoCorreoDisponibilidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spMod_PeriodoDisponibilidad_DatosXPeriodo] @Periodo = @Periodo, @FechaInicio = @FechaInicio, @FechaTermino = @FechaTermino, @HoraIncio = @HoraIncio, @HoraTermino = @HoraTermino, @TextoFechaCorreoDisponibilidad = @TextoFechaCorreoDisponibilidad, @PeriodoProceso = @PeriodoProceso, @TextoFechaRezadadoCorreoDisponibilidad = @TextoFechaRezadadoCorreoDisponibilidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<int> SpMOD_FE_BienvenidaAsync(
        string? periodo, string? codProfesor,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Cod_Profesor", Size = 10, Value = codProfesor ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var affected = await context.Database.ExecuteSqlRawAsync(
            "EXEC @returnValue = [dbo].[spMOD_FE_Bienvenida] @Periodo = @Periodo, @Cod_Profesor = @Cod_Profesor",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return affected;
    }

    public virtual async Task<List<SpRecTiposAlumnoResult>?> SpRec_TiposAlumnoAsync(
        string? incluirTodos, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "IncluirTodos", Size = 2, Value = incluirTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Usuario", Size = 20, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecTiposAlumnoResult>(
            "EXEC @returnValue = [dbo].[spRec_TiposAlumno] @IncluirTodos = @IncluirTodos, @Usuario = @Usuario",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecTiposAlumnosModalidadesResult>?> SpRec_TiposAlumnosModalidadesAsync(
        string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            parameterreturnValue,
            new SqlParameter { ParameterName = "Tipo", Size = 30, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        var result = await context.SqlQueryAsync<SpRecTiposAlumnosModalidadesResult>(
            "EXEC @returnValue = [dbo].[spRec_TiposAlumnosModalidades] @Tipo = @Tipo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEnrollmentCandidatesResult>?> SpRec_Alumnos_insc_masiva_catedra_dispAsync(string? tipo_Alumno, string? modalidad, string? añoIngreso, string? cod_Catedra, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            new SqlParameter
            {
                ParameterName = "Tipo_Alumno",
                Size = 30,
                Value = tipo_Alumno ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Modalidad",
                Size = 30,
                Value = modalidad ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "AñoIngreso",
                Size = 4,
                Value = añoIngreso ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Cod_Catedra",
                Size = 30,
                Value = cod_Catedra ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecEnrollmentCandidatesResult>("EXEC @returnValue = [dbo].[spRec_Alumnos_insc_masiva_catedra_disp] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @AñoIngreso = @AñoIngreso, @Cod_Catedra = @Cod_Catedra", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecEnrollmentYearsResult>?> SpRec_AnosAsync(string? incluirTodos, string? tipoAlumno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            new SqlParameter
            {
                ParameterName = "IncluirTodos",
                Size = 4,
                Value = incluirTodos ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "TipoAlumno",
                Size = 30,
                Value = tipoAlumno ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecEnrollmentYearsResult>("EXEC @returnValue = [dbo].[spRec_Años] @IncluirTodos = @IncluirTodos, @TipoAlumno = @TipoAlumno", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecEnrollmentCoursesResult>?> SpRec_CursosxPeriodoAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            new SqlParameter
            {
                ParameterName = "Periodo",
                Size = 5,
                Value = periodo ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Tipo_Alumno",
                Size = 30,
                Value = tipo_Alumno ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Modalidad",
                Size = 30,
                Value = modalidad ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecEnrollmentCoursesResult>("EXEC @returnValue = [dbo].[spRec_CursosxPeriodo] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecEnrollmentPeriodsResult>?> SpRec_PeriodosAcademicosFiltradosAsync(string? propiedad, string? filtro, string? orden, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            new SqlParameter
            {
                ParameterName = "Propiedad",
                Size = 20,
                Value = propiedad ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Filtro",
                Size = 100,
                Value = filtro ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Orden",
                Size = 20,
                Value = orden ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecEnrollmentPeriodsResult>("EXEC @returnValue = [dbo].[spRec_PeriodosAcademicosFiltrados] @Propiedad = @Propiedad, @Filtro = @Filtro, @Orden = @Orden", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<int> SpCre_MovInscAdministrativo_PostgradoAsync(string? cod_Alumno, string? periodo, string? cod_Catedra, string? cod_Seccion, string? accion, string? pc, string? extracurricular, string? mencionCurso, string? tipo_Catedra, int? eliminaAcademico, int? autorizadoPorAlumno, string? nota, string? situacion, string? observacionesNota, int? registroEspecial, string? usuario, string? calificadorElectivo, string? tipoCatedraSeleccionable, string? sistemaProcesa, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            new SqlParameter
            {
                ParameterName = "Cod_Alumno",
                Size = 20,
                Value = cod_Alumno ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Periodo",
                Size = 20,
                Value = periodo ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Cod_Catedra",
                Size = 30,
                Value = cod_Catedra ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Cod_Seccion",
                Size = 2,
                Value = cod_Seccion ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Accion",
                Size = 10,
                Value = accion ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Pc",
                Size = 100,
                Value = pc ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Extracurricular",
                Size = 2,
                Value = extracurricular ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "MencionCurso",
                Size = 2,
                Value = mencionCurso ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Tipo_Catedra",
                Size = 2,
                Value = tipo_Catedra ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "EliminaAcademico",
                Value = eliminaAcademico ?? Convert.DBNull,
                SqlDbType = SqlDbType.Int,
            },
            new SqlParameter
            {
                ParameterName = "AutorizadoPorAlumno",
                Value = autorizadoPorAlumno ?? Convert.DBNull,
                SqlDbType = SqlDbType.Int,
            },
            new SqlParameter
            {
                ParameterName = "Nota",
                Size = 5,
                Value = nota ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Situacion",
                Size = 10,
                Value = situacion ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "ObservacionesNota",
                Size = 1000,
                Value = observacionesNota ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "RegistroEspecial",
                Value = registroEspecial ?? Convert.DBNull,
                SqlDbType = SqlDbType.Int,
            },
            new SqlParameter
            {
                ParameterName = "Usuario",
                Size = 30,
                Value = usuario ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "CalificadorElectivo",
                Size = 10,
                Value = calificadorElectivo ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "TipoCatedraSeleccionable",
                Size = 1,
                Value = tipoCatedraSeleccionable ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "SistemaProcesa",
                Size = 15,
                Value = sistemaProcesa ?? Convert.DBNull,
                SqlDbType = SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.Database.ExecuteSqlRawAsync("EXEC @returnValue = [dbo].[spCre_MovInscAdministrativo_Postgrado] @Cod_Alumno = @Cod_Alumno, @Periodo = @Periodo, @Cod_Catedra = @Cod_Catedra, @Cod_Seccion = @Cod_Seccion, @Accion = @Accion, @Pc = @Pc, @Extracurricular = @Extracurricular, @MencionCurso = @MencionCurso, @Tipo_Catedra = @Tipo_Catedra, @EliminaAcademico = @EliminaAcademico, @AutorizadoPorAlumno = @AutorizadoPorAlumno, @Nota = @Nota, @Situacion = @Situacion, @ObservacionesNota = @ObservacionesNota, @RegistroEspecial = @RegistroEspecial, @Usuario = @Usuario, @CalificadorElectivo = @CalificadorElectivo, @TipoCatedraSeleccionable = @TipoCatedraSeleccionable, @SistemaProcesa = @SistemaProcesa", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecAlumnosSinEvaluacionDocenteResult>?> SpRec_Alumnos_Sin_Evaluacion_DocenteAsync(string? periodo, string? tipo_Alumno, string? modalidad, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "Periodo",
                Size = 20,
                Value = periodo ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Tipo_Alumno",
                Size = 30,
                Value = tipo_Alumno ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Modalidad",
                Size = 30,
                Value = modalidad ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecAlumnosSinEvaluacionDocenteResult>("EXEC @returnValue = [dbo].[spRec_Alumnos_Sin_Evaluacion_Docente] @Periodo = @Periodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecPeriodosAcademicosXTipoResult>?> SpRec_PeriodosAcademicosXTipoAsync(string? tipo, string? escuela, string? limite, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "Tipo",
                Size = 20,
                Value = tipo ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Escuela",
                Size = 20,
                Value = escuela ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Limite",
                Size = 20,
                Value = limite ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecPeriodosAcademicosXTipoResult>("EXEC @returnValue = [dbo].[spRec_PeriodosAcademicosXTipo] @Tipo = @Tipo, @Escuela = @Escuela, @Limite = @Limite", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecProgramacionDocenteXProgramaModalidadResult>?> SpRec_ProgramacionDocenteXProgramaModalidadAsync(string? periodo, string? tipoPeriodo, string? tipo_Alumno, string? modalidad, string? promocion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "Periodo",
                Size = 20,
                Value = periodo ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "TipoPeriodo",
                Size = 20,
                Value = tipoPeriodo ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Tipo_Alumno",
                Size = 30,
                Value = tipo_Alumno ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Modalidad",
                Size = 30,
                Value = modalidad ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Promocion",
                Size = 7,
                Value = promocion ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecProgramacionDocenteXProgramaModalidadResult>("EXEC @returnValue = [dbo].[spRec_ProgramacionDocenteXProgramaModalidad] @Periodo = @Periodo, @TipoPeriodo = @TipoPeriodo, @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @Promocion = @Promocion", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecPromocionesPostgradoTodosResult>?> SpRec_PromocionesPostgradoTodosAsync(OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue",
            Direction = System.Data.ParameterDirection.Output,
            SqlDbType = System.Data.SqlDbType.Int,
        };

        var sqlParameters = new []
        {
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecPromocionesPostgradoTodosResult>("EXEC @returnValue = [dbo].[spRec_PromocionesPostgradoTodos]", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecTiposAlumnoXEscuelaResult>?> SpRec_TiposAlumnoXEscuelaAsync(string? escuela, string? incluirTodos, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "Escuela",
                Size = 20,
                Value = escuela ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "IncluirTodos",
                Size = 2,
                Value = incluirTodos ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecTiposAlumnoXEscuelaResult>("EXEC @returnValue = [dbo].[spRec_TiposAlumnoXEscuela] @Escuela = @Escuela, @IncluirTodos = @IncluirTodos", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecDocentesDepartamentosResult>?> SpRec_DocentesDepartamentosAsync(string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "IncluirTodos",
                Size = 2,
                Value = incluirTodos ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Usuario",
                Size = 20,
                Value = usuario ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecDocentesDepartamentosResult>("EXEC @returnValue = [dbo].[spRec_DocentesDepartamentos] @IncluirTodos = @IncluirTodos, @Usuario = @Usuario", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecEvaPostgradoCursosDocentes2Result>?> SpRec_EvaPostgradoCursosDocentes2Async(string? año, string? departamento, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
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
                ParameterName = "Año",
                Size = 4,
                Value = año ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            new SqlParameter
            {
                ParameterName = "Departamento",
                Size = 70,
                Value = departamento ?? Convert.DBNull,
                SqlDbType = System.Data.SqlDbType.VarChar,
            },
            parameterreturnValue,
        };
        var _ = await context.SqlQueryAsync<SpRecEvaPostgradoCursosDocentes2Result>("EXEC @returnValue = [dbo].[spRec_EvaPostgradoCursosDocentes2] @Año = @Año, @Departamento = @Departamento", sqlParameters, cancellationToken ?? CancellationToken.None);

        returnValue?.SetValue(parameterreturnValue.Value);

        return _;
    }

    public virtual async Task<List<SpRecEncuestaIssCatedraSeccionResult>?> SpRec_EncuestaISSCatedraSeccionAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaIssCatedraSeccionResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaISSCatedraSeccion] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaIssEstadisticasMuestraResult>?> SpRec_EncuestaISSEstadisticasMuestraAsync(
        string? periodo, string? catedraSeccion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 30, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "CatedraSeccion", Size = 15, Value = catedraSeccion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaIssEstadisticasMuestraResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaISSEstadisticasMuestra] @Periodo = @Periodo, @CatedraSeccion = @CatedraSeccion",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEncuestaIssCategoriasResult>?> SpRec_EncuestaISSCategoriasAsync(
        string? periodo, string? catedraSeccion, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "CatedraSeccion", Size = 15, Value = catedraSeccion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEncuestaIssCategoriasResult>(
            "EXEC @returnValue = [dbo].[spRec_EncuestaISSCategorias] @Periodo = @Periodo, @CatedraSeccion = @CatedraSeccion",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEvaluacionIssEstadisticasResult>?> SpRec_EvaluacionISSEstadisticasAsync(
        string? periodo, string? catedra, string? seccion, int? categoria,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Catedra", Size = 10, Value = catedra ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Seccion", Size = 2, Value = seccion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Categoria", Value = categoria ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEvaluacionIssEstadisticasResult>(
            "EXEC @returnValue = [dbo].[spRec_EvaluacionISSEstadisticas] @Periodo = @Periodo, @Catedra = @Catedra, @Seccion = @Seccion, @Categoria = @Categoria",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEvaluacionIssObservacionesResult>?> SpRec_EvaluacionISSObservacionesAsync(
        string? periodo, string? catedra, string? seccion,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Catedra", Size = 10, Value = catedra ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Seccion", Size = 2, Value = seccion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEvaluacionIssObservacionesResult>(
            "EXEC @returnValue = [dbo].[spRec_EvaluacionISSObservaciones] @Periodo = @Periodo, @Catedra = @Catedra, @Seccion = @Seccion",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecEstadisticaEncuestaAlumniResult>?> SpRec_EstadisticaEncuestaAlumniAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[] { parameterreturnValue };
        var result = await context.SqlQueryAsync<SpRecEstadisticaEncuestaAlumniResult>(
            "EXEC @returnValue = [dbo].[spRec_EstadisticaEncuestaAlumni]", sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAfePorPeriodoTipoAlumnoResult>?> SpRec_AfePorPeriodoTipoAlumnoAsync(
        string? periodo, string? tipo, string? modalidad,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "tipo", Size = 20, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "modalidad", Size = 20, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAfePorPeriodoTipoAlumnoResult>(
            "EXEC @returnValue = [dbo].[spRec_AfePorPeriodoTipoAlumno] @periodo = @periodo, @tipo = @tipo, @modalidad = @modalidad",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecObtenerTareasAfeReporteResult>?> SpRec_ObtenerTareasAFEReporteAsync(
        string? periodo, OutputParameter<int>? returnValue = null,
        CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "periodo", Size = 20, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecObtenerTareasAfeReporteResult>(
            "EXEC @returnValue = [dbo].[SpRec_ObtenerTareasAFEReporte] @periodo = @periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpListAlumnosCumpleLicenciaturaResult>?> SpList_AlumnosCumpleLicenciaturaAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[] { parameterreturnValue };
        var result = await context.SqlQueryAsync<SpListAlumnosCumpleLicenciaturaResult>(
            "EXEC @returnValue = [SAD].[SpList_AlumnosCumpleLicenciatura]", sqlParameters,
            cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecReporteActividadesCursosPostgradoResult>?> SpRec_ReporteActividadesCursosPostgradoAsync(
        int? anno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Anno", Value = anno ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecReporteActividadesCursosPostgradoResult>(
            "EXEC @returnValue = [dbo].[spRec_ReporteActividadesCursosPostgrado] @Anno = @Anno",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosXPagoDerechoBasicoResult>?> SpRec_AlumnosXPago_Derecho_BasicoAsync(
        string? tipo_Alumno, string? modalidad, string? añoIngreso, string? año, string? pago,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Tipo_Alumno", Size = 30, Value = tipo_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Modalidad", Size = 30, Value = modalidad ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "AñoIngreso", Size = 4, Value = añoIngreso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Pago", Size = 20, Value = pago ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosXPagoDerechoBasicoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosXPago_Derecho_Basico] @Tipo_Alumno = @Tipo_Alumno, @Modalidad = @Modalidad, @AñoIngreso = @AñoIngreso, @Año = @Año, @Pago = @Pago",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<int> SpCre_AlumnosXPago_Derecho_BasicoAsync(
        string? cod_Alumno, string? año, bool? pago, string? usuario,
        CancellationToken? cancellationToken = default)
    {
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Cod_Alumno", Size = 20, Value = cod_Alumno ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Año", Size = 4, Value = año ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Pago", Value = pago ?? (object)DBNull.Value, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Usuario", Size = 20, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
        };
        return await context.Database.ExecuteSqlRawAsync(
            "EXEC [dbo].[spCre_AlumnosXPago_Derecho_Basico] @Cod_Alumno = @Cod_Alumno, @Año = @Año, @Pago = @Pago, @Usuario = @Usuario",
            sqlParameters, cancellationToken ?? default);
    }

    public virtual async Task<List<SpRecElectivosDeMencionSinPlanComunResult>?> SpRec_ElectivosDeMencionSinPlanComunAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecElectivosDeMencionSinPlanComunResult>(
            "EXEC @returnValue = [dbo].[spRec_ElectivosDeMencionSinPlanComun]",
            [parameterreturnValue], cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosSinPrioridadResult>?> SpRec_AlumnosSinPrioridadAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecAlumnosSinPrioridadResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosSinPrioridad]",
            [parameterreturnValue], cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodosActivosTomaRamosResult>?> SpRec_PeriodosActivosTomaRamosAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var result = await context.SqlQueryAsync<SpRecPeriodosActivosTomaRamosResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodosActivosTomaRamos]",
            [parameterreturnValue], cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecProcesosPeriodosResult>?> SpRec_ProcesosPeriodosAsync(
        string? tipoProceso, string? periodo, int? idProcesoPeriodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "TipoProceso", Size = 50, Value = tipoProceso ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "IdProcesoPeriodo", Value = idProcesoPeriodo ?? 0, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecProcesosPeriodosResult>(
            "EXEC @returnValue = [dbo].[spRec_ProcesosPeriodos] @TipoProceso = @TipoProceso, @Periodo = @Periodo, @IdProcesoPeriodo = @IdProcesoPeriodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecResPostulaAgregaXCursoResult>?> SpRec_ResPostulaAgregaXCursoAsync(
        string? periodo, string? origen, DateTime? desde, DateTime? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Origen", Size = 50, Value = origen ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Desde", Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.DateTime },
            new SqlParameter { ParameterName = "Hasta", Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.DateTime },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecResPostulaAgregaXCursoResult>(
            "EXEC @returnValue = [dbo].[spRec_ResPostulaAgregaXCurso] @Periodo = @Periodo, @Origen = @Origen, @Desde = @Desde, @Hasta = @Hasta",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecResPermutaXAlumnoResult>?> SpRec_ResPermutaXAlumnoAsync(
        string? periodo, DateTime? desde, DateTime? hasta,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Desde", Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.DateTime },
            new SqlParameter { ParameterName = "Hasta", Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.DateTime },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecResPermutaXAlumnoResult>(
            "EXEC @returnValue = [dbo].[spRec_ResPermutaXAlumno] @Periodo = @Periodo, @Desde = @Desde, @Hasta = @Hasta",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecResPermutaXCursoVacantesResult>?> SpRec_ResPermutaXCursoVacantesAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecResPermutaXCursoVacantesResult>(
            "EXEC @returnValue = [dbo].[spRec_ResPermutaXCursoVacantes] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCompletaronLibresResult>?> SpRec_AlumnosCompletaronLibresAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCompletaronLibresResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCompletaronLibres] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCompletaronElectivosResult>?> SpRec_AlumnosCompletaronElectivosAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCompletaronElectivosResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCompletaronElectivos] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAlumnosCambioMencionAutomaticoResult>?> SpRec_AlumnosCambioMencionAutomaticoAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAlumnosCambioMencionAutomaticoResult>(
            "EXEC @returnValue = [dbo].[spRec_AlumnosCambioMencionAutomatico] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecInscritasYaAprobadasResult>?> SpRec_InscritasYaAprobadasAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecInscritasYaAprobadasResult>(
            "EXEC @returnValue = [dbo].[spRec_InscritasYaAprobadas] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecInscritasSinRequisitosResult>?> SpRec_InscritasSinRequisitosAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecInscritasSinRequisitosResult>(
            "EXEC @returnValue = [dbo].[spRec_InscritasSinRequisitos] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecObligatoriasReprobadasNoInscritasSinSolicitudResult>?> SpRec_ObligatoriasReprobadasNoInscritasSinSolicitudAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecObligatoriasReprobadasNoInscritasSinSolicitudResult>(
            "EXEC @returnValue = [dbo].[spRec_ObligatoriasReprobadasNoInscritasSinSolicitud] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }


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


    public virtual async Task<List<SpRecCeremoniaTitulacionEstadisticasResult>?>
        SpRec_CeremoniaTitulacionEstadisticasAsync(
            string? periodo, OutputParameter<int>? returnValue = null,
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
        };
        var result = await context.SqlQueryAsync<SpRecCeremoniaTitulacionEstadisticasResult>(
            "EXEC @returnValue = [dbo].[spRec_CeremoniaTitulacionEstadisticas] @Periodo = @Periodo",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecDocentesPartTimeResult>?> SpRec_Docentes_PartTimeAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = System.Data.ParameterDirection.Output,
            SqlDbType = SqlDbType.Int,
        };
        var result = await context.SqlQueryAsync<SpRecDocentesPartTimeResult>(
            "EXEC @returnValue = [dbo].[spRec_Docentes_PartTime]", [parameterreturnValue],
            cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }


    public virtual async Task<List<SpRecEstadosLicenciaturaResult>?> SpRec_EstadosLicenciaturaAsync(
        string? tipoCarrera, int? expediente, string? mencion, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = System.Data.ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var parameters = new object[]
        {
            new SqlParameter { ParameterName = "TipoCarrera", Size = 10, Value = tipoCarrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Expediente", Value = expediente ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "Mencion", Size = 10, Value = mencion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEstadosLicenciaturaResult>(
            "EXEC @returnValue = [dbo].[spRec_EstadosLicenciatura] @TipoCarrera = @TipoCarrera, @Expediente = @Expediente, @Mencion = @Mencion, @Periodo = @Periodo",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }


    public virtual async Task<List<SpRecEstadosTituloResult>?> SpRec_EstadosTituloAsync(
        string? tipoCarrera, int? expediente, string? mencion, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter { ParameterName = "returnValue", Direction = System.Data.ParameterDirection.Output, SqlDbType = SqlDbType.Int };
        var parameters = new object[]
        {
            new SqlParameter { ParameterName = "TipoCarrera", Size = 10, Value = tipoCarrera ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Expediente", Value = expediente ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "Mencion", Size = 10, Value = mencion ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Periodo", Size = 10, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecEstadosTituloResult>(
            "EXEC @returnValue = [dbo].[spRec_EstadosTitulo] @TipoCarrera = @TipoCarrera, @Expediente = @Expediente, @Mencion = @Mencion, @Periodo = @Periodo",
            parameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecSalasResult>?> SpRec_SalasAsync(
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var result = await context.SqlQueryAsync<SpRecSalasResult>(
            "EXEC @returnValue = [dbo].[spRec_Salas]", [parameterreturnValue], cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecUsoDeSalasResult>?> SpRec_UsodeSalasAsync(
        string? desde, string? hasta, string? sala, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Desde", Size = 20, Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Hasta", Size = 20, Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Sala", Size = 20, Value = sala ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Escuela", Size = 20, Value = escuela ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecUsoDeSalasResult>(
            "EXEC @returnValue = [dbo].[spRec_UsodeSalas] @Desde = @Desde, @Hasta = @Hasta, @Sala = @Sala, @Escuela = @Escuela",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecAsistenciaProfesorResult>?> SpRec_AsistenciaProfesorAsync(
        string? desde, string? hasta, string? profesor, string? escuela,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Desde", Size = 20, Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Hasta", Size = 20, Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Profesor", Size = 20, Value = profesor ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Escuela", Size = 20, Value = escuela ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecAsistenciaProfesorResult>(
            "EXEC @returnValue = [dbo].[spRec_AsistenciaProfesor] @Desde = @Desde, @Hasta = @Hasta, @Profesor = @Profesor, @Escuela = @Escuela",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecDocentesResult>?> SpRec_DocentesAsync(
        bool? conSeleccionar, string? periodo,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "ConSeleccionar", Value = conSeleccionar ?? (object)DBNull.Value, SqlDbType = SqlDbType.Bit },
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecDocentesResult>(
            "EXEC @returnValue = [dbo].[spRec_Docentes] @ConSeleccionar = @ConSeleccionar, @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecPeriodosAcademicosIntegralResult>?> SpRec_PeriodosAcademicosIntegralAsync(
        string? limite, string? tipo, string? periodoExtraordinario, int? incluirTodosLosPeriodos, string? conTodos,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Limite", Size = 20, Value = limite ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Tipo", Size = 100, Value = tipo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "PeriodoExtraordinario", Size = 2, Value = periodoExtraordinario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "IncluirTodosLosPeriodos", Value = incluirTodosLosPeriodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            new SqlParameter { ParameterName = "ConTodos", Size = 2, Value = conTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecPeriodosAcademicosIntegralResult>(
            "EXEC @returnValue = [dbo].[spRec_PeriodosAcademicosIntegral] @Limite = @Limite, @Tipo = @Tipo, @PeriodoExtraordinario = @PeriodoExtraordinario, @IncluirTodosLosPeriodos = @IncluirTodosLosPeriodos, @ConTodos = @ConTodos",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecProfesoresPartTimeResult>> SpRec_ProfeSores_PartTimeAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecProfesoresPartTimeResult>(
            "EXEC @returnValue = [dbo].[spRec_ProfeSores_PartTime] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecFacturacionArancelVeranoResult>> SpRec_FacturacionArancelVeranoAsync(
        string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecFacturacionArancelVeranoResult>(
            "EXEC @returnValue = [dbo].[sprec_FacturacionArancelVerano] @Periodo = @Periodo",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecInformeAlumnosDeportistasResult>> SpRec_InformeAlumnosDeportistasAsync(
        string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = null)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "DisciplinaId", Value = disciplinaId ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecInformeAlumnosDeportistasResult>(
            "EXEC @returnValue = [dbo].[spRec_InformeAlumnosDeportistas] @Periodo = @Periodo, @DisciplinaId = @DisciplinaId",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecInformeAlumnosDeportistasAcademicoResult>> SpRec_InformeAlumnosDeportistasAcademicoAsync(
        string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = null)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Periodo", Size = 5, Value = periodo ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "DisciplinaId", Value = disciplinaId ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecInformeAlumnosDeportistasAcademicoResult>(
            "EXEC @returnValue = [dbo].[spRec_InformeAlumnosDeportistasAcademico] @Periodo = @Periodo, @DisciplinaId = @DisciplinaId",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 120);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecDocentesCargasResult>?> SpRec_Docentes_CargasAsync(
        string? desde, string? hasta, string? departamento, int? horas,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "Desde", Size = 5, Value = desde ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Hasta", Size = 5, Value = hasta ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Departamento", Size = 100, Value = departamento ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Horas", Value = horas ?? (object)DBNull.Value, SqlDbType = SqlDbType.Int },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecDocentesCargasResult>(
            "EXEC @returnValue = [dbo].[spRec_Docentes_Cargas] @Desde = @Desde, @Hasta = @Hasta, @Departamento = @Departamento, @Horas = @Horas",
            sqlParameters, cancellationToken ?? default, commandTimeoutSeconds: 300);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

    public virtual async Task<List<SpRecDocentesDepartamentosSinDecanatoResult>?> SpRec_DocentesDepartamentosSinDecanatoAsync(
        string? incluirTodos, string? usuario,
        OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
    {
        var parameterreturnValue = new SqlParameter
        {
            ParameterName = "returnValue", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.Int,
        };
        var sqlParameters = new object[]
        {
            new SqlParameter { ParameterName = "IncluirTodos", Size = 2, Value = incluirTodos ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            new SqlParameter { ParameterName = "Usuario", Size = 20, Value = usuario ?? (object)DBNull.Value, SqlDbType = SqlDbType.VarChar },
            parameterreturnValue,
        };
        var result = await context.SqlQueryAsync<SpRecDocentesDepartamentosSinDecanatoResult>(
            "EXEC @returnValue = [dbo].[spRec_DocentesDepartamentosSinDecanato] @IncluirTodos = @IncluirTodos, @Usuario = @Usuario",
            sqlParameters, cancellationToken ?? default);
        returnValue?.SetValue(parameterreturnValue.Value);
        return result;
    }

}
