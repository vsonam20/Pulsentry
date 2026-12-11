import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '../../../environments/environment';
import { LandingComponent } from './landing.component';

describe('LandingComponent', () => {
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LandingComponent],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('displays healthy API and SQL Server status from /api/health', () => {
    const fixture = TestBed.createComponent(LandingComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/health`);
    expect(req.request.method).toBe('GET');
    req.flush({
      service: 'UptimeGuard.API',
      status: 'Healthy',
      databaseStatus: 'Connected',
      timestampUtc: '2026-12-11T21:00:00Z',
      environment: 'Development'
    });

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('UptimeGuard.API');
    expect(compiled.textContent).toContain('Connected');
  });

  it('displays an error message when backend API is unreachable', () => {
    const fixture = TestBed.createComponent(LandingComponent);
    fixture.detectChanges();

    const req = httpMock.expectOne(`${environment.apiBaseUrl}/health`);
    req.error(new ProgressEvent('NetworkError'));

    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Unable to reach the UptimeGuard backend API');
  });
});
