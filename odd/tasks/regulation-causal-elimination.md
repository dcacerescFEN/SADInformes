# Aplicación de reglamento · Causal de eliminación

Séptimo informe de la migración de `Aplicación de reglamento`: `SAD/Informes/AplicacionReglamento/CausalEliminacion.aspx`.

## Specs

S1. La sección usa `REPORT_VIEW_REGULATION` (legacy `informes aplicación reglamento`). La lectura exige además `REPORT_ACCESS`; confirmar/editar exige `REPORT_EDIT_CAUSAL_CONFIRMATION` (legacy `ICP - EDITAR CONFIRMACION CAUSAL ELIMINACION`).

S2. La consulta es por período y usa `spRec_AlumnosCausalEliminacion`.

S3. Los períodos salen de `spRec_PeriodosAcademicos '20040', 0, 'NO', 'SEMESTRAL'`.

S4. La tabla muestra Código, Nombre, Carrera, Situación, las 10 causales, Acciones, Responsable y Fecha Confirmación.

S5. Confirmar guarda la revisión con `spPro_ConfirmarCausalEliminacion` usando `CONFIRMACION CAUSAL ELIMINACION`; si hay causales deja la situación `EN CAUSAL DE ELIMINACION`, si no, vacía. No Confirmar guarda todas las causales en falso.

S6. Editar una confirmación existente usa `EDICION CONFIRMACION CAUSAL ELIMINACION`, solo con el permiso de edición y solo si la fila está confirmada con al menos una causal.

S7. La escritura registra usuario e IP; la API toma el usuario autenticado y la IP de la conexión.

S8. Al confirmar con causales, si el alumno no estaba ya confirmado, se envía una notificación por correo al correo FEN (`Uname@fen.uchile.cl`). El envío es best-effort: si falla, la confirmación queda guardada y se informa el estado.

S9. El código enlaza a la ficha nueva de SADAlumnos; el legacy usaba `modo=35` (Informe académico comisión), ruta nueva `students/detail/:id/grade-reports/commission-academic-report`.

S10. Pruebas backend y Angular; documentación y verificación integral.

## Tasks

| ID | Specs | Route | Estado |
| --- | --- | --- | --- |
| T1 | S1-S3 | Permiso, backend lectura, filtros y pruebas | done |
| T2 | S5-S8 | Backend confirmar/editar, auditoría, correo y pruebas | done |
| T3 | S4-S6, S9 | Frontend catálogo, ruta, tabla, modal, acciones y pruebas | done |
| T4 | S1-S10 | Documentación y verificación integral | done |

## Log

L1 (usuario): "continua con CausalEliminacion.aspx"
L2 (usuario): eligió "Todo, con notificación por correo".

L3 (implementación): lectura y escritura con `spPro_ConfirmarCausalEliminacion`, permisos separados, auditoría usuario/IP, tabla de 10 causales y modal de confirmar/editar; correo best-effort al correo FEN con cuerpo HTML simple.

L4 (verificación): backend 751/751; Angular 543/543; build correcto.

L5 (UI): Confirmar y No Confirmar pasaron a botones solo-icono con tooltip/aria-label; No Confirmar usa `btn-outline-danger` para modo oscuro. Las columnas de causales mantienen las abreviaturas legacy.

L6 (correo/UI): se incorporó la plantilla HTML legacy con logo y pie incrustados, asunto y textos originales, y copia al correo personal cuando corresponde. Se agregó debajo de la tabla el bloque de abreviaturas del legacy.

L7 (auditoría): se incorporó `IAuthService`/`AuthService` con `AuditUserName` (`actor_username` o `preferred_username`), igual que SADAlumnos; el endpoint de confirmación dejó de usar `User.Identity.Name` directo. Se restauró la suite `CausalEliminationTests`.

L8 (rendimiento): `CurrentRow` dejó de ejecutar el SP completo; ahora consulta directamente `CausalEliminacionRevision` por el índice `(Periodo, Cod_Alumno)` antes de confirmar/editar.
