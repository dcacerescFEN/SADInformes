namespace Domain.Constants;

public static class Permission
{
    public const string REPORT_ACCESS = "REPORT_ACCESS_REPORT_MODULE";

    /// <summary>
    /// Acceso único a los informes de Postgrado. Reemplaza los permisos por informe
    /// y se evalúa en Keycloak como PERMISSION_REPORT_VIEW_POSTGRADUATE.
    /// </summary>
    public const string REPORT_VIEW_POSTGRADUATE = "REPORT_VIEW_POSTGRADUATE";

    public const string REPORT_VIEW_AVAILABILITY = "REPORT_VIEW_AVAILABILITY";
    public const string REPORT_SEND_AVAILABILITY_EMAIL = "REPORT_SEND_AVAILABILITY_EMAIL";
    public const string REPORT_EDIT_AVAILABILITY = "REPORT_EDIT_AVAILABILITY";
    public const string REPORT_VIEW_REQUESTS = "REPORT_VIEW_REQUESTS";
    public const string REPORT_PRINT_REQUESTS = "REPORT_PRINT_REQUESTS";
    public const string REPORT_EDIT_REQUEST_VALIDATION = "REPORT_EDIT_REQUEST_VALIDATION";

    /// <summary>
    /// Consulta los informes de Aplicación de reglamento. Se evalúa en Keycloak
    /// como PERMISSION_REPORT_VIEW_REGULATION.
    /// </summary>
    public const string REPORT_VIEW_CEREMONY = "REPORT_VIEW_CEREMONY";
    public const string REPORT_EDIT_CEREMONY = "REPORT_EDIT_CEREMONY";
    public const string REPORT_VIEW_REGULATION = "REPORT_VIEW_REGULATION";
    public const string REPORT_VIEW_TEACHING_MANAGEMENT = "REPORT_VIEW_TEACHING_MANAGEMENT";
    public const string REPORT_VIEW_CADFPREG = "REPORT_VIEW_CADFPREG";
    public const string REPORT_VIEW_NEXOCOMUNICACION = "REPORT_VIEW_NEXOCOMUNICACION";
    public const string REPORT_VIEW_SEE = "REPORT_VIEW_SEE";
    public const string REPORT_EDIT_CLASS_ATTENDANCE = "REPORT_EDIT_CLASS_ATTENDANCE";

    /// <summary>
    /// Confirma o edita la causal de eliminación de un alumno en Aplicación de
    /// reglamento. Se evalúa en Keycloak como PERMISSION_REPORT_EDIT_CAUSAL_CONFIRMATION
    /// y reemplaza al permiso SAD legado «ICP - EDITAR CONFIRMACION CAUSAL ELIMINACION».
    /// </summary>
    public const string REPORT_EDIT_CAUSAL_CONFIRMATION = "REPORT_EDIT_CAUSAL_CONFIRMATION";

    /// <summary>
    /// Graba o edita la evaluación del Comité de Permanencia en Aplicación de
    /// reglamento. Se evalúa en Keycloak como PERMISSION_REPORT_EDIT_PERMANENCE_COMMITTEE
    /// y reemplaza al permiso SAD legado «IECP - EDITAR EVALUACION COMITE PERMANENCIA».
    /// </summary>
    public const string REPORT_EDIT_PERMANENCE_COMMITTEE = "REPORT_EDIT_PERMANENCE_COMMITTEE";

    /// <summary>
    /// Consulta el Cuadro de Honor de Aplicación de reglamento. Se evalúa en Keycloak
    /// como PERMISSION_REPORT_VIEW_HONOR_ROLL y reemplaza al permiso SAD legado
    /// «cuadro de honor».
    /// </summary>
    public const string REPORT_VIEW_HONOR_ROLL = "REPORT_VIEW_HONOR_ROLL";

    public const string REPORT_VIEW_PENDING_GRADES = "REPORT_VIEW_PENDING_GRADES";
    public const string REPORT_VIEW_ACCREDITATION = "REPORT_VIEW_ACCREDITATION";
    public const string REPORT_VIEW_DEPARTMENT_PUBLICATIONS = "REPORT_VIEW_DEPARTMENT_PUBLICATIONS";
    public const string REPORT_VIEW_GRADUATE_SURVEY_STATISTICS = "REPORT_VIEW_GRADUATE_SURVEY_STATISTICS";
    public const string REPORT_VIEW_GRADUATE_SURVEY_TEACHERS = "REPORT_VIEW_GRADUATE_SURVEY_TEACHERS";
    public const string REPORT_VIEW_SELECTIVE_STUDENT_LISTS = "REPORT_VIEW_SELECTIVE_STUDENT_LISTS";
    public const string REPORT_VIEW_EXTRACURRICULAR_ORGANIZATIONS = "REPORT_VIEW_EXTRACURRICULAR_ORGANIZATIONS";
    public const string REPORT_VIEW_HEALTH_FORM = "REPORT_VIEW_HEALTH_FORM";
    public const string REPORT_VIEW_ACADEMIC_LOAD_AUDIT = "REPORT_VIEW_ACADEMIC_LOAD_AUDIT";
    public const string REPORT_VIEW_SPORTS_TEAM_STUDENTS = "REPORT_VIEW_SPORTS_TEAM_STUDENTS";
    public const string REPORT_VIEW_STUDENT_ATHLETES = "REPORT_VIEW_STUDENT_ATHLETES";
    public const string REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC = "REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC";
    public const string REPORT_VIEW_SUMMER_TUITION_BILLING = "REPORT_VIEW_SUMMER_TUITION_BILLING";

    /// <summary>
    /// Consulta los informes de la sección Otros. Se evalúa en Keycloak como
    /// PERMISSION_REPORT_VIEW_OTHER y reemplaza al permiso SAD legado «informes otros».
    /// </summary>
    public const string REPORT_VIEW_OTHER = "REPORT_VIEW_OTHER";
}
