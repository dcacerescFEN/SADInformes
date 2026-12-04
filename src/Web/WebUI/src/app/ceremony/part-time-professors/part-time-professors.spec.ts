import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { PartTimeProfessors } from './part-time-professors';

const BASE = '/api/reports/ceremony/part-time-professors';

describe('Profesores Part-Time', () => {
  let http: HttpTestingController;
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PartTimeProfessors],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => { http.verify(); TestBed.resetTestingModule(); });

  it('carga los profesores, muestra las columnas y exporta', async () => {
    const fixture = TestBed.createComponent(PartTimeProfessors);
    fixture.detectChanges();
    http.expectOne(BASE + '/report').flush({ success: true, data: [
      { rut: '1-9', name: 'PROFESOR UNO', username: 'puno', mailFen: 'puno@fen.uchile.cl', mailPersonal: '' },
    ] });
    await fixture.whenStable();
    fixture.detectChanges();
    const root: HTMLElement = fixture.nativeElement;
    expect([...root.querySelectorAll('thead th')].map(th => th.textContent?.trim()))
      .toEqual(['Rut', 'Nombre', 'Uname', 'Mail Fen', 'Mail Personal']);
    expect(root.textContent).toContain('PROFESOR UNO');
    expect(root.querySelector('app-search input')).not.toBeNull();
    root.querySelector<HTMLButtonElement>('[data-action="export"]')!.click();
    http.expectOne(req => req.url === BASE + '/export')
      .flush(new Blob(['x'], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' }));
  });
});
