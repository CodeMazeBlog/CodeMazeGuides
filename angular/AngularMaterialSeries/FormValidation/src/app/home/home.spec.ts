import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatTabGroupHarness } from '@angular/material/tabs/testing';

import { Home } from './home';

describe('Home', () => {
  let fixture: ComponentFixture<Home>;
  let loader: HarnessLoader;

  beforeEach(() => {
    fixture = TestBed.createComponent(Home);
    loader = TestbedHarnessEnvironment.loader(fixture);
  });

  it('should show three tabs with the first one selected', async () => {
    const tabGroup = await loader.getHarness(MatTabGroupHarness);
    const labels = await Promise.all((await tabGroup.getTabs()).map(tab => tab.getLabel()));

    expect(labels).toEqual([
      'Material Components',
      'Consume .NET Core Web API',
      'Fully responsive navigation menu',
    ]);
    expect(await (await tabGroup.getSelectedTab()).getLabel()).toBe('Material Components');
  });

  it('should log the event object when the active tab changes', async () => {
    const log = vi.spyOn(console, 'log').mockImplementation(() => {});

    const tabGroup = await loader.getHarness(MatTabGroupHarness);
    expect(log).not.toHaveBeenCalled();

    await tabGroup.selectTab({ label: 'Consume .NET Core Web API' });

    expect(log).toHaveBeenCalledTimes(1);
    expect(log.mock.calls[0][0].index).toBe(1);
    expect(log.mock.calls[0][0].tab.textLabel).toBe('Consume .NET Core Web API');
  });
});
