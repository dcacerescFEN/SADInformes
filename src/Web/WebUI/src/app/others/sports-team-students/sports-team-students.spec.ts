import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { SportsTeamStudents } from './sports-team-students';

const BASE = '/api/reports/others/sports-team-students';

describe('Alumnos Seleccionados Deportivos', () => {
  it('carga el período inicial y descarta la consulta al cambiar la selección', () => {
    TestBed.configureTestingModule({
      imports: [SportsTeamStudents],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: NavigationService, useValue: {
          studentDetailUrl: (code: string, section: string) => `https://alumnos.test/students/detail/${code}/${section}`,
        } },
      ],
    });
    const fixture = TestBed.createComponent(SportsTeamStudents);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: {
        periods: [{ value: 'TODOS', text: 'Todos' }, { value: '20262', text: '20262' }],
        teams: [{ value: 'TODAS', text: 'Todas' }, { value: 'Vóleibol', text: 'Vóleibol' }],
        defaultPeriod: '20262', defaultTeam: 'TODAS',
      },
    });
    const initial = http.expectOne(BASE + '/report?period=20262&team=TODAS');
    fixture.componentInstance['form'].controls.team.setValue('Vóleibol');
    expect(initial.cancelled).toBe(true);
    fixture.detectChanges();
    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    http.expectOne(request => request.url === BASE + '/report' && request.params.get('team') === 'Vóleibol').flush({
      success: true,
      data: {
        defaultPhotoUrl: 'https://fotos.test/perfilNN.jpg',
        rows: Array.from({ length: 11 }, (_, index) => ({
          name: 'Alumno ' + index, studentCode: 'A' + index, team: 'Vóleibol',
          photoUrl: 'https://fotos.test/P1.jpg', previousAverage: null, cumulativeAverage: 5.625,
        })),
      },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    expect(root.querySelector('app-table a[href$="/A0/extracurricular"]')?.textContent?.trim()).toBe('A0');
    expect(root.querySelector('app-table tbody')?.textContent).toContain('5.6');
    const photo = root.querySelector<HTMLImageElement>('app-table img')!;
    photo.dispatchEvent(new Event('error'));
    expect(photo.getAttribute('src')).toBe('https://fotos.test/perfilNN.jpg');
    http.verify();
  });
});
