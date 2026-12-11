import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth-guard';
import { POSTGRADUATE_REPORTS } from './postgraduate/postgraduate-catalogue';
import { ACADEMIC_ENROLLMENT_REPORTS } from './academic-enrollment/academic-enrollment-catalogue';
import { REQUESTS_REPORTS } from './requests/requests-catalogue';
import { TEACHER_PAYROLL_REPORT } from './cadfpreg/cadfpreg-catalogue';
import { PENDING_RECORDS_REPORT, RECORD_REQUEST_BASE_REPORT } from './see/see-catalogue';
import {
  SEE_UNDERGRADUATE_PROFESSORS_REPORT, UNDERGRADUATE_PROFESSORS_REPORT,
} from './nexocomunicacion/nexocomunicacion-catalogue';
import {
  CLASS_ATTENDANCE_REPORT, PROFESSOR_ATTENDANCE_REPORT, ROOM_USAGE_REPORT, TEACHING_LOAD_REPORT,
} from './teaching-management/teaching-management-catalogue';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: '/academic-enrollment/electives-without-common-plan',
  },
  ...([
    { section: 'nexocomunicacion', report: UNDERGRADUATE_PROFESSORS_REPORT },
    { section: 'see', report: SEE_UNDERGRADUATE_PROFESSORS_REPORT },
  ] as const).map(({ section, report }) => ({
    path: section + '/' + report.slug,
    canActivate: [authGuard],
    data: { section, report },
    loadComponent: () => import('./nexocomunicacion/undergraduate-professors/undergraduate-professors')
      .then(module => module.UndergraduateProfessors),
  })),
  ...[RECORD_REQUEST_BASE_REPORT, PENDING_RECORDS_REPORT].map(report => ({
    path: 'see/' + report.slug,
    canActivate: [authGuard],
    data: { report },
    loadComponent: () => import('./see/act-records/act-records').then(module => module.ActRecords),
  })),
  {
    path: 'see/part-time-professors',
    canActivate: [authGuard],
    loadComponent: () => import('./see/part-time-professors/part-time-professors')
      .then(module => module.SeePartTimeProfessors),
  },
  ...POSTGRADUATE_REPORTS.map(report => ({
    path: 'postgraduate/' + report.slug,
    canActivate: [authGuard],
    data: { report },
    loadComponent: () => report.slug === 'mass-enrollment'
      ? import('./postgraduate/mass-enrollment/mass-enrollment').then((module) => module.MassEnrollment)
      : report.slug === 'exit-survey-enrollment'
      ? import('./postgraduate/exit-survey-enrollment/exit-survey-enrollment').then((module) => module.ExitSurveyEnrollment)
      : report.slug === 'exit-survey-statistics'
      ? import('./postgraduate/exit-survey-statistics/exit-survey-statistics').then((module) => module.ExitSurveyStatistics)
      : report.slug === 'entry-survey-statistics'
      ? import('./postgraduate/entry-survey-statistics/entry-survey-statistics').then((module) => module.EntrySurveyStatistics)
      : report.slug === 'course-teacher-evaluation'
      ? import('./postgraduate/course-teacher-evaluation/course-teacher-evaluation').then((module) => module.CourseTeacherEvaluation)
      : report.slug === 'personal-data'
      ? import('./postgraduate/personal-data/personal-data').then((module) => module.PersonalData)
      : report.slug === 'thesis-registration'
      ? import('./postgraduate/thesis-registration/thesis-registration').then((module) => module.ThesisRegistration)
      : report.slug === 'iss-statistics'
      ? import('./postgraduate/iss-statistics/iss-statistics').then((module) => module.IssStatistics)
      : report.slug === 'alumni-survey-statistics'
      ? import('./postgraduate/alumni-survey-statistics/alumni-survey-statistics').then((module) => module.AlumniSurveyStatistics)
      : report.slug === 'afe-report'
      ? import('./postgraduate/afe-report/afe-report').then((module) => module.AfeReport)
      : report.slug === 'undergraduate-licenciatura'
      ? import('./postgraduate/licenciatura/licenciatura').then((module) => module.Licenciatura)
      : report.slug === 'course-activities'
      ? import('./postgraduate/course-activities/course-activities').then((module) => module.CourseActivities)
      : report.slug === 'nce'
      ? import('./postgraduate/nce/nce').then((module) => module.Nce)
      : report.slug === 'basic-right-payment'
      ? import('./postgraduate/basic-right-payment/basic-right-payment').then((module) => module.BasicRightPayment)
      : report.slug === 'weighted-ranking'
      ? import('./postgraduate/weighted-ranking/weighted-ranking').then((module) => module.WeightedRanking)
      : report.slug === 'enrolled-students'
      ? import('./postgraduate/enrolled-students/enrolled-students').then((module) => module.EnrolledStudents)
      : report.slug === 'teacher-validities'
      ? import('./postgraduate/teacher-validities/teacher-validities').then((module) => module.TeacherValidities)
      : report.slug === 'area-courses'
      ? import('./postgraduate/area-courses/area-courses').then((module) => module.AreaCourses)
      : report.slug === 'sad-sigma'
      ? import('./postgraduate/sad-sigma/sad-sigma').then((module) => module.SadSigma)
      : report.slug === 'thesis-defenses'
      ? import('./postgraduate/thesis-defenses/thesis-defenses').then((module) => module.ThesisDefenses)
      : report.slug === 'sigma-tutorships'
      ? import('./postgraduate/ayudantia-sigma/ayudantia-sigma').then((module) => module.AyudantiaSigma)
      : report.slug === 'sad-vti-updates'
      ? import('./postgraduate/sad-vti-updates/sad-vti-updates').then((module) => module.SadVtiUpdates)
      : report.slug === 'student-requests'
      ? import('./postgraduate/student-requests/student-requests').then((module) => module.StudentRequests)
      : report.slug === 'courses-by-students'
      ? import('./postgraduate/courses-by-students/courses-by-students').then((module) => module.CoursesByStudents)
      : report.slug === 'unanswered-teacher-survey'
      ? import('./postgraduate/unanswered-teacher-survey/unanswered-teacher-survey').then((module) => module.UnansweredTeacherSurvey)
      : report.slug === 'teacher-courses'
      ? import('./postgraduate/teacher-courses/teacher-courses').then((module) => module.TeacherCourses)
      : report.slug === 'teaching-schedule'
      ? import('./postgraduate/teaching-schedule/teaching-schedule').then((module) => module.TeachingSchedule)
      : report.available
        ? import('./postgraduate/teacher-survey/teacher-survey').then((module) => module.TeacherSurvey)
        : import('./postgraduate/postgraduate-placeholder').then((module) => module.PostgraduatePlaceholder),
  })),
  ...ACADEMIC_ENROLLMENT_REPORTS.filter(report => !report.routePath).map(report => ({
    path: 'academic-enrollment/' + report.slug,
    canActivate: [authGuard],
    data: { report, origin: report.slug === 'add-results-by-course' ? 'AGREGA' : 'INSCRIPCION' },
    loadComponent: () => report.slug === 'electives-without-common-plan'
      ? import('./academic-enrollment/electives-without-common-plan/electives-without-common-plan')
        .then((module) => module.ElectivesWithoutCommonPlan)
      : report.slug === 'students-without-priority'
        ? import('./academic-enrollment/students-without-priority/students-without-priority')
          .then((module) => module.StudentsWithoutPriority)
        : report.slug === 'postulation-results-by-course'
          ? import('./academic-enrollment/postulation-results-by-course/postulation-results-by-course')
            .then((module) => module.PostulationResultsByCourse)
          : report.slug === 'add-results-by-course'
            ? import('./academic-enrollment/postulation-results-by-course/postulation-results-by-course')
              .then((module) => module.PostulationResultsByCourse)
            : report.slug === 'permutation-results-by-student'
            ? import('./academic-enrollment/permutation-results-by-student/permutation-results-by-student')
              .then((module) => module.PermutationResultsByStudent)
            : report.slug === 'permutation-rejections-by-course'
              ? import('./academic-enrollment/permutation-rejections-by-course/permutation-rejections-by-course')
                .then((module) => module.PermutationRejectionsByCourse)
              : report.slug === 'students-completed-free-courses'
                ? import('./academic-enrollment/students-completed-free-courses/students-completed-free-courses')
                  .then((module) => module.StudentsCompletedFreeCourses)
                : report.slug === 'students-completed-electives'
                  ? import('./academic-enrollment/students-completed-electives/students-completed-electives')
                    .then((module) => module.StudentsCompletedElectives)
                  : report.slug === 'automatic-mention-changes'
                    ? import('./academic-enrollment/automatic-mention-changes/automatic-mention-changes')
                      .then((module) => module.AutomaticMentionChanges)
                    : report.slug === 'enrolled-approved-courses'
                      ? import('./academic-enrollment/enrolled-approved-courses/enrolled-approved-courses')
                        .then((module) => module.EnrolledApprovedCourses)
                      : report.slug === 'enrolled-without-requirements'
                        ? import('./academic-enrollment/enrolled-without-requirements/enrolled-without-requirements')
                          .then((module) => module.EnrolledWithoutRequirements)
                        : report.slug === 'failed-mandatory-not-enrolled'
                          ? import('./academic-enrollment/failed-mandatory-not-enrolled/failed-mandatory-not-enrolled')
                            .then((module) => module.FailedMandatoryNotEnrolled)
                          : report.slug === 'enrollment-teaching-schedule'
                            ? import('./academic-enrollment/enrollment-teaching-schedule/enrollment-teaching-schedule')
                              .then((module) => module.EnrollmentTeachingSchedule)
                            : report.slug.startsWith('teaching-schedule-')
                              ? import('./academic-enrollment/teaching-schedule-decreto/teaching-schedule-decreto')
                                .then((module) => module.TeachingScheduleDecreto)
                              : report.slug === 'course-crossing'
                                ? import('./academic-enrollment/course-crossing/course-crossing')
                                  .then((module) => module.CourseCrossing)
                                : report.slug === 'courses-for-room-assignment'
                                  ? import('./academic-enrollment/courses-for-room-assignment/courses-for-room-assignment')
                                    .then((module) => module.CoursesForRoomAssignment)
                                  : report.slug === 'students-without-photo'
                                    ? import('./academic-enrollment/students-without-photo/students-without-photo')
                                      .then((module) => module.StudentsWithoutPhoto)
                                    : report.slug === 'course-load-reduction'
                                      ? import('./academic-enrollment/course-load-reduction/course-load-reduction')
                                        .then((module) => module.CourseLoadReduction)
                                      : report.slug === 'teacher-availability'
                                        ? import('./academic-enrollment/teacher-availability/teacher-availability')
                                          .then((module) => module.TeacherAvailability)
                                        : report.slug === 'teacher-availability-observations'
                                          ? import('./academic-enrollment/teacher-availability-observations/teacher-availability-observations')
                                            .then((module) => module.TeacherAvailabilityObservations)
                                          : import('./postgraduate/postgraduate-placeholder').then((module) => module.PostgraduatePlaceholder),
  })),
  {
    path: 'ceremony/registration-status',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/registration-status/registration-status')
      .then((module) => module.CeremonyRegistrationStatus),
  },
  {
    path: 'ceremony/registration-status/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/registration-status/registration-status-edit')
      .then((module) => module.CeremonyRegistrationStatusEdit),
  },
  {
    path: 'ceremony/registration-status/add',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/registration-status/registration-status-add')
      .then((module) => module.CeremonyRegistrationStatusAdd),
  },
  {
    path: 'ceremony/registration-summary',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/registration-summary/registration-summary')
      .then((module) => module.CeremonyRegistrationSummary),
  },
  {
    path: 'ceremony/part-time-professors',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/part-time-professors/part-time-professors')
      .then((module) => module.PartTimeProfessors),
  },
  {
    path: 'ceremony/license-files',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/license-files/license-files')
      .then((module) => module.LicenseFiles),
  },
  {
    path: 'ceremony/title-files',
    canActivate: [authGuard],
    loadComponent: () => import('./ceremony/title-files/title-files')
      .then((module) => module.TitleFiles),
  },
  {
    path: 'requests/print-detail',
    canActivate: [authGuard],
    loadComponent: () => import('./requests/print-detail/print-detail')
      .then((module) => module.RequestPrintDetail),
  },
  {
    path: 'regulation/graduates-over-3-years',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/graduates-over-3-years/graduates-over-3-years')
      .then((module) => module.GraduatesOver3Years),
  },
  {
    path: 'regulation/unopened-files',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/unopened-files/unopened-files')
      .then((module) => module.UnopenedFiles),
  },
  {
    path: 'regulation/opened-files-by-period',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/opened-files-by-period/opened-files-by-period')
      .then((module) => module.OpenedFilesByPeriod),
  },
  {
    path: 'regulation/ranking',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/ranking/ranking')
      .then((module) => module.Ranking),
  },
  {
    path: 'regulation/causal-elimination-audit',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/causal-elimination-audit/causal-elimination-audit')
      .then((module) => module.CausalEliminationAudit),
  },
  {
    path: 'regulation/causal-elimination',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/causal-elimination/causal-elimination')
      .then((module) => module.CausalElimination),
  },
  {
    path: 'regulation/permanence-committee',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/permanence-committee/permanence-committee')
      .then((module) => module.PermanenceCommittee),
  },
  {
    path: 'regulation/permanence-committee/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./regulation/permanence-committee/permanence-committee-edit')
      .then((module) => module.PermanenceCommitteeEdit),
  },
  {
    path: 'accreditation/department-publications',
    canActivate: [authGuard],
    loadComponent: () => import('./accreditation/department-publications/department-publications')
      .then((module) => module.DepartmentPublications),
  },
  {
    path: 'accreditation/department-faculty-production',
    canActivate: [authGuard],
    loadComponent: () => import('./accreditation/department-faculty-production/department-faculty-production')
      .then((module) => module.DepartmentFacultyProduction),
  },
  {
    path: 'accreditation/author-publications',
    canActivate: [authGuard],
    loadComponent: () => import('./accreditation/author-publications/author-publications')
      .then((module) => module.AuthorPublications),
  },
  {
    path: 'accreditation/publication-master',
    canActivate: [authGuard],
    loadComponent: () => import('./accreditation/publication-master/publication-master')
      .then((module) => module.PublicationMaster),
  },
  {
    path: 'others/pending-grades',
    canActivate: [authGuard],
    loadComponent: () => import('./others/pending-grades/pending-grades')
      .then((module) => module.PendingGrades),
  },
  {
    path: 'others/selective-student-lists',
    canActivate: [authGuard],
    loadComponent: () => import('./others/selective-student-lists/selective-student-lists')
      .then((module) => module.SelectiveStudentLists),
  },
  {
    path: 'others/extracurricular-organizations',
    canActivate: [authGuard],
    loadComponent: () => import('./others/extracurricular-organizations/extracurricular-organizations')
      .then((module) => module.ExtracurricularOrganizations),
  },
  {
    path: 'others/health-form',
    canActivate: [authGuard],
    loadComponent: () => import('./others/health-form/health-form').then(module => module.HealthForm),
  },
  {
    path: 'others/academic-load-audit',
    canActivate: [authGuard],
    loadComponent: () => import('./others/academic-load-audit/academic-load-audit')
      .then(module => module.AcademicLoadAudit),
  },
  {
    path: 'others/graduate-survey-statistics',
    canActivate: [authGuard],
    loadComponent: () => import('./others/graduate-survey-statistics/graduate-survey-statistics')
      .then((module) => module.GraduateSurveyStatistics),
  },
  {
    path: 'others/graduate-survey-teachers',
    canActivate: [authGuard],
    loadComponent: () => import('./others/graduate-survey-teachers/graduate-survey-teachers')
      .then((module) => module.GraduateSurveyTeachers),
  },
  {
    path: 'others/sports-team-students',
    canActivate: [authGuard],
    loadComponent: () => import('./others/sports-team-students/sports-team-students')
      .then(module => module.SportsTeamStudents),
  },
  {
    path: 'others/student-athletes',
    canActivate: [authGuard],
    loadComponent: () => import('./others/student-athletes/student-athletes')
      .then(module => module.StudentAthletes),
  },
  {
    path: 'others/student-athletes-academic',
    canActivate: [authGuard],
    data: { academic: true },
    loadComponent: () => import('./others/student-athletes/student-athletes')
      .then(module => module.StudentAthletes),
  },
  {
    path: 'others/summer-tuition-billing',
    canActivate: [authGuard],
    loadComponent: () => import('./others/summer-tuition-billing/summer-tuition-billing')
      .then(module => module.SummerTuitionBilling),
  },
  {
    path: 'others/honor-roll',
    canActivate: [authGuard],
    loadComponent: () => import('./others/honor-roll/honor-roll')
      .then((module) => module.HonorRoll),
  },
  ...REQUESTS_REPORTS.map(report => ({
    path: 'requests/' + report.slug,
    canActivate: [authGuard],
    data: {
      report,
      requestType: report.slug === 'non-printed-seminar-homologation-magister'
        ? '65'
        : report.slug === 'non-printed-other-types'
          ? 'OTROS'
          : report.slug === 'pending-requests' ? '%' : '67',
    },
    loadComponent: () => report.slug === 'automatic-processing-requests'
      ? import('./requests/automatic-processing-requests/automatic-processing-requests')
        .then((module) => module.AutomaticProcessingRequests)
      : report.slug === 'unresolved-permanence'
        ? import('./requests/unresolved-permanence/unresolved-permanence')
          .then((module) => module.UnresolvedPermanence)
        : import('./requests/requests-by-status/requests-by-status')
          .then((module) => module.RequestsByStatus),
  })),
  {
    path: 'academic-enrollment/teacher-availability/:teacherCode/edit',
    canActivate: [authGuard],
    loadComponent: () => import('./academic-enrollment/teacher-availability-editor/teacher-availability-editor')
      .then((module) => module.TeacherAvailabilityEditor),
  },
  {
    path: 'academic-enrollment/teacher-availability/settings',
    canActivate: [authGuard],
    loadComponent: () => import('./academic-enrollment/teacher-availability-settings/teacher-availability-settings')
      .then((module) => module.TeacherAvailabilitySettings),
  },
  {
    path: 'teaching-management/' + ROOM_USAGE_REPORT.slug,
    canActivate: [authGuard],
    data: { report: ROOM_USAGE_REPORT },
    loadComponent: () => import('./teaching-management/room-usage/room-usage')
      .then((module) => module.RoomUsage),
  },
  {
    path: 'teaching-management/' + PROFESSOR_ATTENDANCE_REPORT.slug,
    canActivate: [authGuard],
    data: { report: PROFESSOR_ATTENDANCE_REPORT },
    loadComponent: () => import('./teaching-management/professor-attendance/professor-attendance')
      .then((module) => module.ProfessorAttendance),
  },
  {
    path: 'teaching-management/' + TEACHING_LOAD_REPORT.slug,
    canActivate: [authGuard],
    data: { report: TEACHING_LOAD_REPORT },
    loadComponent: () => import('./teaching-management/teaching-load/teaching-load')
      .then((module) => module.TeachingLoad),
  },
  {
    path: 'teaching-management/' + CLASS_ATTENDANCE_REPORT.slug,
    canActivate: [authGuard],
    data: { report: CLASS_ATTENDANCE_REPORT },
    loadComponent: () => import('./teaching-management/class-attendance/class-attendance')
      .then((module) => module.ClassAttendance),
  },
  {
    path: 'cadfpreg/' + TEACHER_PAYROLL_REPORT.slug,
    canActivate: [authGuard],
    data: { report: TEACHER_PAYROLL_REPORT },
    loadComponent: () => import('./cadfpreg/teacher-payroll/teacher-payroll').then(module => module.TeacherPayroll),
  },
  { path: '**', redirectTo: '/academic-enrollment/electives-without-common-plan' },
];
