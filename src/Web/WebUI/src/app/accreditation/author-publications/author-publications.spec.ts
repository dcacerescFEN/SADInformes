import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { NavigationService } from '../../core/navigation/navigation-service';
import { AuthorPublications } from './author-publications';

const BASE = '/api/reports/accreditation/author-publications';

describe('Resumen de Publicaciones por Autor', () => {
  it('muestra el vínculo, el valor ajustado y el total del rango en la tabla compartida', () => {
    TestBed.configureTestingModule({
      imports: [AuthorPublications],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: NavigationService, useValue: {
          teacherPublicationsUrl: (code: string) => 'https://docentes.example.test/publicaciones?codPersona=' + code,
        } },
      ],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(AuthorPublications);
    const root: HTMLElement = fixture.nativeElement;
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({ success: true, data: { years: ['2024'] } });
    http.expectOne(request => request.url === BASE + '/report').flush({ success: true, data: {
      metrics: ['Prj'],
      rows: [{ personCode: 'A_01', name: 'Autora 1', values: [{ count: 2, weighted: 1.5 }] }],
      totals: [{ count: 2, weighted: 1.5 }],
    } });
    fixture.detectChanges();

    expect(root.querySelector('app-table tbody a')?.getAttribute('href'))
      .toBe('https://docentes.example.test/publicaciones?codPersona=A_01');
    expect(root.querySelector('app-table tbody .table-subtext')?.textContent).toBe('(1,5)');
    expect(root.querySelector('app-table tfoot .table-subtext')?.textContent).toBe('(1,5)');
    expect(root.querySelector('app-table tfoot th')?.textContent).toContain('Docentes: 1');
    expect(root.querySelector('.page-header button.btn-create')?.textContent?.trim()).toBe('Exportar Excel');
    http.verify();
  });
});
