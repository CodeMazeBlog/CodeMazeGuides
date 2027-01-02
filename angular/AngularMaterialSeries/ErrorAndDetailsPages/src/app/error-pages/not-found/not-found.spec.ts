import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { routes } from '../../app.routes';
import { NotFound } from './not-found';

describe('NotFound', () => {
  it('should show the not found page for an address without a route', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter(routes)] });

    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/something', NotFound);

    expect(TestBed.inject(Router).url).toBe('/404');
    expect(harness.routeNativeElement?.textContent).toContain('404 We are searching for your page...');
    expect(harness.routeNativeElement?.querySelector('mat-progress-bar')).not.toBeNull();
  });
});
