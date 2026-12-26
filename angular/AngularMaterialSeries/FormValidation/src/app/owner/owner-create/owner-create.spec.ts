import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { Location } from '@angular/common';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatButtonHarness } from '@angular/material/button/testing';
import { MATERIAL_ANIMATIONS } from '@angular/material/core';
import { MatDatepickerToggleHarness } from '@angular/material/datepicker/testing';
import { MatDialogHarness } from '@angular/material/dialog/testing';
import { MatFormFieldHarness } from '@angular/material/form-field/testing';
import { MatInputHarness } from '@angular/material/input/testing';

import { environment } from '../../../environments/environment';
import { OwnerCreate } from './owner-create';

describe('OwnerCreate', () => {
  let fixture: ComponentFixture<OwnerCreate>;
  let loader: HarnessLoader;
  let back: ReturnType<typeof vi.spyOn>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: MATERIAL_ANIMATIONS, useValue: { animationsDisabled: true } },
      ],
    });

    back = vi.spyOn(TestBed.inject(Location), 'back').mockImplementation(() => {});
    fixture = TestBed.createComponent(OwnerCreate);
    loader = TestbedHarnessEnvironment.loader(fixture);
  });

  const button = (text: string) => loader.getHarness(MatButtonHarness.with({ text }));

  const type = async (id: string, text: string) => {
    const input = await loader.getHarness(MatInputHarness.with({ selector: `#${id}` }));
    await input.setValue(text);
    await input.blur();
  };

  const errorsOf = async (label: string) =>
    (await loader.getHarness(MatFormFieldHarness.with({ floatingLabelText: label }))).getTextErrors();

  const createOwner = async (): Promise<TestRequest> => {
    await type('name', 'Ana Novak');
    await type('address', '12 Main Street');
    await (await button('Create')).click();

    return TestBed.inject(HttpTestingController).expectOne(`${environment.urlAddress}/api/owner`);
  };

  const dialog = async () => {
    const [opened] = await TestbedHarnessEnvironment.documentRootLoader(fixture).getAllHarnesses(MatDialogHarness);

    return opened;
  };

  it('should show the validation messages and keep the Create button disabled', async () => {
    await type('name', '');
    expect(await errorsOf(`Owner's name`)).toEqual(['Name is required']);

    await type('name', 'a'.repeat(61));
    expect(await errorsOf(`Owner's name`)).toEqual(['You have more than 60 characters']);

    await type('address', 'a'.repeat(101));
    expect(await errorsOf(`Owner's address`)).toEqual(['You have more than 100 characters']);

    expect(await (await button('Create')).isDisabled()).toBe(true);
  });

  it('should send the picked day without a time', async () => {
    const toggle = await loader.getHarness(MatDatepickerToggleHarness);
    await toggle.openCalendar();
    await (await toggle.getCalendar()).selectCell({ text: '15' });

    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0');

    const { request } = await createOwner();
    expect(request.method).toBe('POST');
    expect(request.body).toEqual({
      name: 'Ana Novak',
      dateOfBirth: `${now.getFullYear()}-${month}-15`,
      address: '12 Main Street',
    });
  });

  it('should show the success dialog and go back after OK', async () => {
    (await createOwner()).flush({ id: '1' }, { status: 201, statusText: 'Created' });

    const success = await dialog();
    expect(await success.getTitleText()).toBe('Success message');
    expect(await success.getContentText()).toBe('Action completed successfully');
    expect(back).not.toHaveBeenCalled();

    await (await success.getHarness(MatButtonHarness.with({ text: 'OK' }))).click();
    expect(back).toHaveBeenCalledTimes(1);
  });

  it('should show the error dialog and stay on the form', async () => {
    (await createOwner()).flush('Name is required', { status: 400, statusText: 'Bad Request' });

    const error = await dialog();
    expect(await error.getTitleText()).toBe('Error message');
    expect(await error.getContentText()).toBe('Name is required');

    await (await error.getHarness(MatButtonHarness.with({ text: 'OK' }))).click();
    expect(await dialog()).toBeUndefined();
    expect(back).not.toHaveBeenCalled();
  });

  it('should go back when the user clicks Cancel', async () => {
    await (await button('Cancel')).click();

    expect(back).toHaveBeenCalledTimes(1);
  });
});
