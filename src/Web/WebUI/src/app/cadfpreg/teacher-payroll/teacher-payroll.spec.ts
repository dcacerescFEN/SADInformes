import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { FormControlName } from '@angular/forms';
import { By } from '@angular/platform-browser';
import { TeacherPayroll } from './teacher-payroll';

const BASE = '/api/reports/cadfpreg/teacher-payroll';

describe('Nómina Pago Docentes', () => {
  afterEach(() => vi.unstubAllGlobals());

  it('consulta el nuevo período y permite buscar y desplegar datos ocultos al ajustar el ancho', async () => {
    let resize!: (width: number) => void;
    const disconnect = vi.fn();
    vi.stubGlobal('ResizeObserver', class {
      constructor(notify: ResizeObserverCallback) {
        resize = width => notify([{ contentRect: { width } } as ResizeObserverEntry], this as unknown as ResizeObserver);
      }
      observe() {}
      disconnect = disconnect;
    });
    TestBed.configureTestingModule({
      imports: [TeacherPayroll],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(TeacherPayroll);
    fixture.detectChanges();
    http.expectOne(BASE + '/filters').flush({
      success: true,
      data: {
        defaultPeriod: '20241',
        periods: [{ value: '20241', text: '2024' }, { value: '20251', text: '2025' }],
      },
    });
    const first = http.expectOne(BASE + '/report?period=20241');
    fixture.debugElement.query(By.directive(FormControlName)).injector.get(FormControlName).control.setValue('20251');
    expect(first.cancelled).toBe(true);
    fixture.detectChanges();

    const root: HTMLElement = fixture.nativeElement;
    root.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    http.expectOne(BASE + '/report?period=20251').flush({
      success: true,
      data: {
        rows: [{
          rut: '1-9', firstName: 'Ana', middleName: null, firstSurname: 'Pérez', secondSurname: null,
          email: 'ana@fen.uchile.cl', degree: null, department: 'Economía', rank: 'PART TIME', period: '20251',
          courses: [
            { code: '01', section: '1', name: 'Economía', core: 'CORE', area: 'Negocios', payment: 'COMPLETO', hours: 42, oneClassPerWeek: 'SÍ' },
            { code: '02', section: '1', name: 'Estadística', core: '-', area: 'Negocios', payment: 'MEDIO PAGO', hours: 21, oneClassPerWeek: '' },
          ],
        }, {
          rut: '2-7', firstName: 'Beto', middleName: null, firstSurname: 'Lagos', secondSurname: null,
          email: 'beto@fen.uchile.cl', degree: null, department: 'Economía', rank: 'PART TIME', period: '20251',
          courses: [{ code: '01', section: '1', name: 'Economía', core: 'CORE', area: 'Negocios', payment: 'COMPLETO',
            hours: 42, oneClassPerWeek: 'SÍ' }],
        }],
      },
    });
    await fixture.whenStable();
    fixture.detectChanges();

    expect(root.querySelector('thead')?.textContent).toContain('Cátedra (2)');
    expect(root.querySelectorAll('thead tr')).toHaveLength(1);
    const headings = [...root.querySelectorAll('thead th')].map(cell => cell.textContent?.trim());
    expect(headings.slice(0, 13)).toEqual([
      'Rut', 'Nombre(1)', 'Nombre(2)', 'Apellido(1)', 'Apellido(2)', 'Correo', 'Grado Académico',
      'Departamento', 'Jerarquía', 'Periodo', 'Código Cátedra (1)', 'Código Sección (1)', 'Cátedra (1)',
    ]);
    expect([...root.querySelectorAll('.page-header [role="group"] button')].map(button => button.textContent?.trim()))
      .toEqual(['CSV', 'Excel', 'PDF']);
    expect(root.querySelector('.form-section .justify-content-end app-search')).not.toBeNull();
    for (const label of ['Nombre(2)', 'Apellido(2)']) {
      const button = [...root.querySelectorAll('thead .table-sort-button')]
        .find(button => button.querySelector('span')?.textContent === label)!;
      expect(button.querySelector('span + i.bi-arrow-down-up')).not.toBeNull();
      expect(getComputedStyle(button).display).toBe('inline-flex');
    }
    const rows = root.querySelectorAll('tbody tr');
    expect(rows).toHaveLength(2);
    expect(rows[0].textContent).toContain('Estadística');
    expect(rows[0].textContent).toContain('MEDIO PAGO');

    resize(248);
    await fixture.whenStable();
    const headers = [...root.querySelectorAll('thead th')].map(cell => cell.textContent?.trim());
    expect(headers).toEqual(['Detalle', 'Rut', 'Apellido(1)']);
    const buttons = root.querySelectorAll<HTMLButtonElement>('.table-detail-toggle');
    const firstButton = buttons[0];
    const secondButton = buttons[1];
    const firstDetail = root.querySelector<HTMLElement>('#' + firstButton.getAttribute('aria-controls'))!;
    const secondDetail = root.querySelector<HTMLElement>('#' + secondButton.getAttribute('aria-controls'))!;
    expect(firstButton.getAttribute('aria-expanded')).toBe('false');
    expect(firstButton.querySelector('.bi-caret-right-fill')).not.toBeNull();
    expect(firstDetail.hidden).toBe(true);
    firstButton.focus();
    expect(document.activeElement).toBe(firstButton);
    firstButton.click();
    await fixture.whenStable();
    expect(firstButton.getAttribute('aria-expanded')).toBe('true');
    expect(firstButton.querySelector('.bi-caret-down-fill')).not.toBeNull();
    expect(firstDetail.textContent).toContain('Estadística');
    expect(firstDetail.textContent).toContain('Cátedra 2');
    expect(firstDetail.textContent).toContain('MEDIO PAGO');
    expect(firstDetail.textContent).not.toContain('Apellido(1)');
    expect(secondDetail.hidden).toBe(true);
    secondButton.click();
    await fixture.whenStable();
    expect(secondDetail.hidden).toBe(false);
    expect(secondDetail.textContent).not.toContain('Cátedra 2');
    firstButton.click();
    await fixture.whenStable();
    expect(firstDetail.hidden).toBe(true);

    resize(1800);
    await fixture.whenStable();
    expect(root.querySelectorAll('thead tr')).toHaveLength(1);
    expect(root.querySelector('thead')?.textContent).toContain('Código Cátedra (1)');
    expect(root.querySelector('thead')?.textContent).not.toContain('Código Cátedra (2)');

    resize(248);
    await fixture.whenStable();
    const search = root.querySelector<HTMLInputElement>('app-search input')!;
    search.value = 'Estadística';
    search.dispatchEvent(new Event('input'));
    await fixture.whenStable();
    expect(root.querySelectorAll('tbody .table-detail-toggle')).toHaveLength(1);
    expect(root.querySelector('tbody .table-detail-toggle')?.getAttribute('aria-label')).toContain('1-9');

    resize(5000);
    await fixture.whenStable();
    expect(root.querySelector('.table-detail-toggle')).toBeNull();
    expect(root.querySelector('thead')?.textContent).toContain('Cátedra (2)');
    expect(root.querySelector('tbody')?.textContent).toContain('Estadística');
    http.verify();
    fixture.destroy();
    expect(disconnect).toHaveBeenCalled();
  });
});
