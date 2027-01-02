import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatButtonHarness } from '@angular/material/button/testing';
import { MatMenuHarness } from '@angular/material/menu/testing';
import { MatNavListHarness } from '@angular/material/list/testing';
import { MatSidenavHarness } from '@angular/material/sidenav/testing';
import { Router, provideRouter } from '@angular/router';

import { App } from './app';
import { routes } from './app.routes';

describe('App', () => {
  let fixture: ComponentFixture<App>;
  let loader: HarnessLoader;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideRouter(routes)],
    });

    fixture = TestBed.createComponent(App);
    loader = TestbedHarnessEnvironment.loader(fixture);
    await TestBed.inject(Router).navigateByUrl('/');
  });

  const openSidenav = async () => {
    await (await loader.getHarness(MatButtonHarness.with({ ancestor: 'app-header' }))).click();

    return loader.getHarness(MatSidenavHarness);
  };

  it('should redirect the empty path to the home component', async () => {
    await fixture.whenStable();

    expect(TestBed.inject(Router).url).toBe('/home');
    expect(fixture.nativeElement.querySelector('app-layout main app-home')).not.toBeNull();
  });

  it('should open and close the side navigation with the menu button', async () => {
    const sidenav = await loader.getHarness(MatSidenavHarness);
    expect(await sidenav.isOpen()).toBe(false);

    await openSidenav();
    expect(await sidenav.isOpen()).toBe(true);

    fixture.nativeElement.querySelector('app-header button').click();
    expect(await sidenav.isOpen()).toBe(false);
  });

  it('should close the side navigation after a click on a link', async () => {
    const sidenav = await openSidenav();

    const navList = await loader.getHarness(MatNavListHarness);
    const [home] = await navList.getItems({ title: 'Home' });
    await home.click();

    expect(await sidenav.isOpen()).toBe(false);
  });

  it('should close the side navigation after a click on a menu option', async () => {
    const sidenav = await openSidenav();

    const menu = await loader.getHarness(MatMenuHarness);
    await menu.open();
    const items = await menu.getItems();
    expect(await Promise.all(items.map(item => item.getText()))).toEqual(['View profile', 'Add contact']);

    await items[0].click();
    expect(await sidenav.isOpen()).toBe(false);
  });
});
