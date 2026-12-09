import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';
import { routes } from '../../app.routes';
import { UndergraduateProfessors } from './undergraduate-professors';

describe('Profesores de Pregrado', () => {
  it.each(['nexocomunicacion', 'see'])('consulta y exporta desde %s', section => {
    const route = routes.find(item => item.path === section + '/undergraduate-professors')!;
    TestBed.configureTestingModule({
      imports: [UndergraduateProfessors],
      providers: [
        provideHttpClient(), provideHttpClientTesting(),
        { provide: ActivatedRoute, useValue: { snapshot: { data: route.data } } },
      ],
    });
    const fixture = TestBed.createComponent(UndergraduateProfessors);
    const http = TestBed.inject(HttpTestingController);
    const root: HTMLElement = fixture.nativeElement;
    const base = '/api/reports/' + section + '/undergraduate-professors';
    fixture.detectChanges();
    http.expectOne(base + '/filters').flush({
      success: true, data: { periods: ['20262', '20261'], defaultPeriod: '20261' },
    });
    http.expectOne(base + '/report?period=20261').flush({
      success: true,
      data: { rows: Array.from({ length: 11 }, (_, index) => ({
        firstName: 'Docente ' + index, courseCode: 'DOC100', sectionCode: '01',
      })) },
    });
    fixture.detectChanges();
    expect(root.querySelectorAll('app-table th')).toHaveLength(10);
    expect(root.querySelectorAll('app-table tbody tr')).toHaveLength(10);
    root.querySelector<HTMLButtonElement>('.page-header .btn-create')!.click();
    const exportRequest = http.expectOne(base + '/export?period=20261');
    expect(exportRequest.request.responseType).toBe('blob');
    fixture.componentInstance['period'].setValue('20262');
    expect(exportRequest.cancelled).toBe(true);
    http.expectOne(base + '/report?period=20262').flush({ success: true, data: { rows: [] } });
    fixture.detectChanges();
    expect(root.querySelector<HTMLButtonElement>('.page-header .btn-create')?.disabled).toBe(true);
    http.verify();
  });
});
