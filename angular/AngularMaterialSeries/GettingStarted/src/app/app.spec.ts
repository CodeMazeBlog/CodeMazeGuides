import { TestBed } from '@angular/core/testing';

import { App } from './app';

describe('App', () => {
  it('should show the home component inside the layout', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    const wrapper = fixture.nativeElement.querySelector('app-layout .flex-wrapper') as HTMLElement;
    expect(wrapper.querySelector('app-home')).not.toBeNull();
    expect(wrapper.textContent).toContain('Welcome to the Material Angular OwnerAccount Application');
  });
});
