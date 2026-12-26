import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';

import { Layout } from './layout';

@Component({
  imports: [Layout],
  template: '<app-layout>Application works.</app-layout>',
})
class Host {}

describe('Layout', () => {
  it('should show the projected content inside the wrapper', async () => {
    const fixture = TestBed.createComponent(Host);
    await fixture.whenStable();

    const wrapper = fixture.nativeElement.querySelector('.flex-wrapper') as HTMLElement;
    expect(wrapper.textContent?.trim()).toBe('Application works.');
  });
});
