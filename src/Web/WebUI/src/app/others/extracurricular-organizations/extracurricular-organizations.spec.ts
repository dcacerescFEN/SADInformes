import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { ExtracurricularOrganizations } from './extracurricular-organizations';

const BASE = '/api/reports/others/extracurricular-organizations';
const all = { value: 'TODOS', text: 'Todos' };
const organizations = [all, { value: 'Proyecto A', text: 'Proyecto A' }, { value: 'Proyecto B', text: 'Proyecto B' }];
const initialFilters = { success: true, data: { organizations, periods: [all] } };

describe('Alumnos Participantes en Organismos Extracurriculares', () => {
  it('cancela consultas anteriores al cambiar de organismo y conserva foto, enlace y promedios', () => {
    TestBed.configureTestingModule({
      imports: [ExtracurricularOrganizations],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: NavigationService, useValue: {
          studentDetailUrl: (code: string, section: string) => `https://alumnos.test/students/detail/${code}/${section}`,
        } },
      ],
    });
    const fixture = TestBed.createComponent(ExtracurricularOrganizations);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    const form = fixture.componentInstance['form'];
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush(initialFilters);

    form.controls.organization.setValue('Proyecto A');
    const stale = http.expectOne(request => request.params.get('organization') === 'Proyecto A');
    form.controls.organization.setValue('Proyecto B');
    expect(stale.cancelled).toBe(true);
    http.expectOne(request => request.params.get('organization') === 'Proyecto B').flush({
      success: true, data: { organizations, periods: [all, { value: '20262', text: '20262' }] },
    });

    form.controls.period.setValue('20262');
    fixture.detectChanges();
    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    const staleReport = http.expectOne(request => request.url === BASE + '/report' && request.params.get('period') === '20262');
    form.controls.period.setValue('TODOS');
    expect(staleReport.cancelled).toBe(true);
    fixture.detectChanges();
    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    http.expectOne(request => request.url === BASE + '/report' && request.params.get('period') === 'TODOS').flush({
      success: true, data: {
        defaultPhotoUrl: 'https://fotos.test/perfilNN.jpg',
        rows: [{ name: 'Ana Pérez', photoUrl: 'https://fotos.test/P1.jpg', studentCode: '001', previousAverage: 5.625 }],
      },
    });
    fixture.detectChanges();

    expect(root.querySelector('app-table tbody a[href$="/001/extracurricular"]')?.textContent?.trim()).toBe('001');
    expect(root.querySelector('app-table tbody')?.textContent).toContain('5.6');
    const photo = root.querySelector<HTMLImageElement>('app-table img')!;
    expect(photo.getAttribute('src')).toBe('https://fotos.test/P1.jpg');
    photo.dispatchEvent(new Event('error'));
    expect(photo.getAttribute('src')).toBe('https://fotos.test/perfilNN.jpg');
    http.verify();
  });
});
