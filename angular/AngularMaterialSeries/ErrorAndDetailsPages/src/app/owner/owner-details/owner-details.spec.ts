import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { MatAccordionHarness } from '@angular/material/expansion/testing';
import { MatSelectHarness } from '@angular/material/select/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';

import { environment } from '../../../environments/environment';
import { routes } from '../owner.routes';
import { OwnerDetails } from './owner-details';

const owner = {
  id: '24fd81f8-d58a-4bcc-9f35-dc6cd5641906',
  name: 'John Keen',
  dateOfBirth: '1980-12-05T00:00:00',
  address: '61 Wellfield Road',
};

const accounts = [
  { id: '371b93f2-f8c5-4a32-894a-fc672741aa5b', dateCreated: '1999-05-04T00:00:00', accountType: 'Domestic' },
  { id: '670775db-ecc0-4b90-a9ab-37cd0d8e2801', dateCreated: '1999-12-21T00:00:00', accountType: 'Savings' },
  { id: 'aa15f658-04bb-4f73-82af-82db49d0fbef', dateCreated: '1999-05-12T00:00:00', accountType: 'Foreign' },
];

describe('OwnerDetails', () => {
  let harness: RouterTestingHarness;
  let loader: HarnessLoader;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter(routes)],
    });

    harness = await RouterTestingHarness.create();
    await harness.navigateByUrl(`/details/${owner.id}`, OwnerDetails);
    loader = TestbedHarnessEnvironment.loader(harness.fixture);
  });

  const answerWith = async (body: object) => {
    TestBed.inject(HttpTestingController)
      .expectOne(`${environment.urlAddress}/api/owner/${owner.id}/account`)
      .flush(body);
    await harness.fixture.whenStable();
  };

  const page = () => harness.routeNativeElement?.textContent;

  it('should show no type of user before the owner arrives', async () => {
    expect(page()).not.toContain('Type of user');

    await answerWith({ ...owner, accounts });
    expect(page()).toContain('John Keen');
    expect(page()).toContain('Dec 5, 1980');
  });

  it('should show an advanced user for more than two accounts', async () => {
    await answerWith({ ...owner, accounts });

    expect(page()).toContain('Advanced user');
  });

  it('should show a beginner user for two accounts', async () => {
    await answerWith({ ...owner, accounts: accounts.slice(0, 2) });
    expect(page()).toContain('Beginner user.');
  });

  it('should show a beginner user when the answer has no accounts', async () => {
    await answerWith(owner);

    expect(page()).toContain('Beginner user.');
  });

  it('should show and hide the accounts with the select', async () => {
    await answerWith({ ...owner, accounts });
    expect(await loader.getAllHarnesses(MatAccordionHarness)).toHaveLength(0);

    const select = await loader.getHarness(MatSelectHarness);
    await select.clickOptions({ text: 'Show' });

    const accordion = await loader.getHarness(MatAccordionHarness);
    const panels = await accordion.getExpansionPanels();
    expect(await Promise.all(panels.map(panel => panel.getTitle()))).toEqual(['1. Account', '2. Account', '3. Account']);

    await panels[1].expand();
    expect(await panels[1].getTextContent()).toContain('Savings');

    await select.clickOptions({ text: `Don't Show` });
    expect(await loader.getAllHarnesses(MatAccordionHarness)).toHaveLength(0);
  });
});
