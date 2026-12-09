import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { PublicationMaster } from './publication-master';

const BASE = '/api/reports/accreditation/publication-master';

describe('Maestro de Publicaciones', () => {
  it('muestra el catálogo y ofrece la descarga solo en filas con PDF verificado', () => {
    TestBed.configureTestingModule({
      imports: [PublicationMaster],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(PublicationMaster);
    const root: HTMLElement = fixture.nativeElement;
    const fields = { journal: '', year: '2024', authors: '', detail: '', pic: '', stics: '', forthcoming: null };
    fixture.detectChanges();
    http.expectOne(BASE + '/report').flush({ success: true, data: {
      documentsVerified: false,
      rows: [
        { ...fields, id: 4, title: 'Con PDF', hasDocument: true, forthcoming: true },
        { ...fields, id: 5, title: 'PDF pendiente', hasDocument: null, forthcoming: false },
        { ...fields, id: 6, title: 'PDF faltante', hasDocument: false },
      ],
    } });
    fixture.detectChanges();

    expect(root.querySelector('.page-header button.btn-create')?.textContent?.trim()).toBe('Exportar Excel');
    expect(root.querySelector('app-table tbody')?.textContent).toContain('Sin verificar');
    expect(root.querySelector('app-table tbody')?.textContent).toContain('Sin archivo');
    expect(root.querySelectorAll('button[aria-label="Descargar PDF"]')).toHaveLength(1);
    const pdf = root.querySelector<HTMLButtonElement>('button[aria-label="Descargar PDF"]')!;
    expect(pdf.classList.contains('btn-outline-danger')).toBe(true);
    const rows = root.querySelectorAll('app-table tbody tr');
    expect(rows[0].querySelector('.table-boolean-status .bi-check-circle-fill')).toBeTruthy();
    expect(rows[1].querySelector('.table-boolean-status .bi-x-circle-fill')).toBeTruthy();
    expect(rows[2].querySelector('.bi-check-circle-fill, .bi-x-circle-fill')).toBeNull();
    pdf.click();
    http.expectOne(BASE + '/4/document').flush(new Blob(), { status: 404, statusText: 'Not Found' });
    fixture.detectChanges();
    expect(root.querySelector('[role="alert"]')?.textContent).toContain('No se pudo descargar el PDF');
    http.verify();
  });
});
