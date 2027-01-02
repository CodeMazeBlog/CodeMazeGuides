import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { Companies } from './companies';

describe('Companies', () => {
  it('shows the companies from the API', async () => {
    TestBed.configureTestingModule({ providers: [provideHttpClientTesting()] });
    const fixture = TestBed.createComponent(Companies);
    fixture.detectChanges();

    TestBed.inject(HttpTestingController)
      .expectOne(req => req.url.endsWith('/api/companies'))
      .flush([{ id: '1', name: 'IT_Solutions Ltd', fullAddress: '583 Wall Dr. Gwynn Oak, MD 21207 USA' }]);
    await fixture.whenStable();

    const row = fixture.nativeElement.querySelector('tbody tr') as HTMLElement;
    expect(row.textContent).toContain('IT_Solutions Ltd');
    expect(row.textContent).toContain('583 Wall Dr. Gwynn Oak, MD 21207 USA');
  });
});
