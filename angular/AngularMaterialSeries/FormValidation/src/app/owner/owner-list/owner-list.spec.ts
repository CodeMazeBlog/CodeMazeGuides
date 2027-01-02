import { HarnessLoader } from '@angular/cdk/testing';
import { TestbedHarnessEnvironment } from '@angular/cdk/testing/testbed';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MatButtonHarness } from '@angular/material/button/testing';
import { MatInputHarness } from '@angular/material/input/testing';
import { MatPaginatorHarness } from '@angular/material/paginator/testing';
import { MatSortHarness } from '@angular/material/sort/testing';
import { MatTableHarness } from '@angular/material/table/testing';
import { Router, provideRouter } from '@angular/router';

import { environment } from '../../../environments/environment';
import { OwnerList } from './owner-list';

// The sample data of the API, dates as text, the way they arrive over HTTP.
const owners = [
  { id: '24fd81f8-d58a-4bcc-9f35-dc6cd5641906', name: 'John Keen', dateOfBirth: '1980-12-05T00:00:00', address: '61 Wellfield Road' },
  { id: '261e1685-cf26-494c-b17c-3546e65f5620', name: 'Anna Bosh', dateOfBirth: '1974-11-14T00:00:00', address: '27 Colored Row' },
  { id: 'a3c1880c-674c-4d18-8f91-5d3608a2c937', name: 'Sam Query', dateOfBirth: '1990-04-22T00:00:00', address: '91 Western Roads' },
  { id: 'f98e4d74-0f68-4aac-89fd-047f1aaca6b6', name: 'Martin Miller', dateOfBirth: '1983-05-21T00:00:00', address: '3 Edgar Buildings' },
];

describe('OwnerList', () => {
  let fixture: ComponentFixture<OwnerList>;
  let loader: HarnessLoader;

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });

    fixture = TestBed.createComponent(OwnerList);
    loader = TestbedHarnessEnvironment.loader(fixture);
    await fixture.whenStable();
    TestBed.inject(HttpTestingController).expectOne(`${environment.urlAddress}/api/owner`).flush(owners);
  });

  const showAllRows = async () => (await loader.getHarness(MatPaginatorHarness)).setPageSize(20);

  const names = async () => {
    const table = await loader.getHarness(MatTableHarness);

    return (await table.getCellTextByColumnName())['name'].text;
  };

  const filterBy = async (text: string) => (await loader.getHarness(MatInputHarness)).setValue(text);

  it('should show the owners from the server', async () => {
    const table = await loader.getHarness(MatTableHarness);
    const rows = await table.getCellTextByIndex();

    expect(rows[0].slice(0, 3)).toEqual(['John Keen', 'Dec 5, 1980', '61 Wellfield Road']);
  });

  it('should sort ascending, then descending, then not at all', async () => {
    await showAllRows();
    const [nameHeader] = await (await loader.getHarness(MatSortHarness)).getSortHeaders({ label: 'Name' });

    await nameHeader.click();
    expect(await names()).toEqual(['Anna Bosh', 'John Keen', 'Martin Miller', 'Sam Query']);

    await nameHeader.click();
    expect(await names()).toEqual(['Sam Query', 'Martin Miller', 'John Keen', 'Anna Bosh']);

    await nameHeader.click();
    expect(await names()).toEqual(['John Keen', 'Anna Bosh', 'Sam Query', 'Martin Miller']);
  });

  it('should sort the date of birth by time, not by the text in the cell', async () => {
    await showAllRows();
    const [dateHeader] = await (await loader.getHarness(MatSortHarness)).getSortHeaders({ label: 'Date of Birth' });

    await dateHeader.click();
    expect(await names()).toEqual(['Anna Bosh', 'John Keen', 'Martin Miller', 'Sam Query']);
  });

  it('should filter by the text that the user sees in the row', async () => {
    await showAllRows();

    await filterBy(' KEEN ');
    expect(await names()).toEqual(['John Keen']);

    await filterBy('Dec 5');
    expect(await names()).toEqual(['John Keen']);

    await filterBy('western');
    expect(await names()).toEqual(['Sam Query']);
  });

  it('should not find an owner by the id', async () => {
    await filterBy('fd81');

    const table = await loader.getHarness(MatTableHarness);
    expect(await table.getRows()).toHaveLength(0);
  });

  it('should show two owners per page and move to the next page', async () => {
    const paginator = await loader.getHarness(MatPaginatorHarness);
    expect(await names()).toEqual(['John Keen', 'Anna Bosh']);
    expect(await paginator.getRangeLabel()).toBe('1 \u2013 2 of 4');

    await paginator.goToNextPage();
    expect(await names()).toEqual(['Sam Query', 'Martin Miller']);
  });

  it('should open the details page of the clicked owner', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    const [details] = await loader.getAllHarnesses(MatButtonHarness.with({ selector: '[aria-label="Details"]' }));
    await details.click();

    expect(navigate).toHaveBeenCalledWith([`/owner/details/${owners[0].id}`]);
  });

  it('should open the error page when the server fails', async () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    fixture.componentInstance.getAllOwners();
    TestBed.inject(HttpTestingController)
      .expectOne(`${environment.urlAddress}/api/owner`)
      .flush(null, { status: 500, statusText: 'Internal Server Error' });

    expect(navigate).toHaveBeenCalledWith(['/500']);
  });
});
