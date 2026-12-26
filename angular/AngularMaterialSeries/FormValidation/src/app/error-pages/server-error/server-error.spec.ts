import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatCheckboxHarness } from '@angular/material/checkbox/testing';
import { MatProgressSpinnerHarness } from '@angular/material/progress-spinner/testing';

import { ServerError } from './server-error';

describe('ServerError', () => {
  let fixture: ComponentFixture<ServerError>;
  let loader: HarnessLoader;

  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['setInterval', 'clearInterval'] });

    fixture = TestBed.createComponent(ServerError);
    loader = TestbedHarnessEnvironment.loader(fixture);
  });

  afterEach(() => vi.useRealTimers());

  const heading = async () => {
    await fixture.whenStable();

    return fixture.nativeElement.querySelector('h1')?.textContent;
  };

  it('should count to 100 percent on the page and stop there', async () => {
    const checkbox = await loader.getHarness(MatCheckboxHarness);
    await checkbox.check();
    expect(await heading()).toBe('0%');

    vi.advanceTimersByTime(30 * 50);
    expect(await heading()).toBe('50%');
    expect(await (await loader.getHarness(MatProgressSpinnerHarness)).getValue()).toBe(50);

    vi.advanceTimersByTime(30 * 100);
    expect(await heading()).toBe('100%');
    expect(vi.getTimerCount()).toBe(0);
  });

  it('should start again from zero after the checkbox is cleared', async () => {
    const checkbox = await loader.getHarness(MatCheckboxHarness);
    await checkbox.check();
    vi.advanceTimersByTime(30 * 50);

    await checkbox.uncheck();
    expect(vi.getTimerCount()).toBe(0);

    await checkbox.check();
    expect(await heading()).toBe('0%');
  });

  it('should stop the timer when the user leaves the page', async () => {
    await (await loader.getHarness(MatCheckboxHarness)).check();
    expect(vi.getTimerCount()).toBe(1);

    fixture.destroy();
    expect(vi.getTimerCount()).toBe(0);
  });
});
