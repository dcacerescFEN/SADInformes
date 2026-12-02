// 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable enable

namespace Domain.Entities.Sad.Sp
{
    public sealed class SpRecCeremoniaTitulacionEstadoAlumnosResult
    {
        
        public string? Nombre { get; set; }
        
        public string? Rut { get; set; }
        
        public string Mencion { get; set; } = default!;
        
        public string Estado { get; set; } = default!;
        
        public string Profesor1 { get; set; } = default!;
        
        public string Profesor2 { get; set; } = default!;
        
        public string Profesor3 { get; set; } = default!;
        
        public string Cod_Profesor1 { get; set; } = default!;
        
        public string Cod_Profesor2 { get; set; } = default!;
        
        public string Cod_Profesor3 { get; set; } = default!;
        public int EntradasAdicionales { get; set; }
        
        public string? PeriodoFuturo { get; set; }
        
        public string Fecha { get; set; } = default!;
        
        public string? CorreoFen { get; set; }
        
        public string? CorreoPersonal { get; set; }
        
        public string? Celular { get; set; }
        
        public string Periodo { get; set; } = default!;
        
        public string Cod_Alumno { get; set; } = default!;
        
        public string PC { get; set; } = default!;
        
        public string Navegador { get; set; } = default!;
        
        public string Usuario { get; set; } = default!;
        
        public string? txtDireccion { get; set; }
        
        public string? txtComuna { get; set; }
        
        public string? txtCodPostal { get; set; }
        
        public string? txtOtroProfesor { get; set; }
        
        public string? txtNombreInvitado1 { get; set; }
        
        public string? txtApellidoInvitado1 { get; set; }
        
        public string? txtCorreoInvitado1 { get; set; }
        
        public string? txtVinculoInvitado1 { get; set; }
        
        public string? txtNombreInvitado2 { get; set; }
        
        public string? txtApellidoInvitado2 { get; set; }
        
        public string? txtCorreoInvitado2 { get; set; }
        
        public string? txtVinculoInvitado2 { get; set; }
        
        public string? txtNombreInvitado3 { get; set; }
        
        public string? txtApellidoInvitado3 { get; set; }
        
        public string? txtCorreoInvitado3 { get; set; }
        
        public string? txtVinculoInvitado3 { get; set; }
        
        public string? nota { get; set; }
        public int? txtNroTelefono { get; set; }
        
        public string? FechaResolucion { get; set; }
        
        public string? PromocionCeremonia { get; set; }
        public string? Tipo_Alumno { get; set; }
        public string? FechaActualizacionFuncionario { get; set; }
    }

}
