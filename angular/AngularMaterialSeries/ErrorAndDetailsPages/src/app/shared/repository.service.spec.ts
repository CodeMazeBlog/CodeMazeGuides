import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { environment } from '../../environments/environment';
import { RepositoryService } from './repository.service';

describe('RepositoryService', () => {
  let repository: RepositoryService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(RepositoryService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const body = { name: 'Ana Novak' };

  const calls = [
    { method: 'GET', send: () => repository.getData('api/owner'), body: null },
    { method: 'POST', send: () => repository.create('api/owner', body), body },
    { method: 'PUT', send: () => repository.update('api/owner', body), body },
    { method: 'DELETE', send: () => repository.delete('api/owner'), body: null },
  ];

  for (const call of calls) {
    it(`should send a ${call.method} request to the address from the environment file`, () => {
      call.send().subscribe();

      const request = http.expectOne(`${environment.urlAddress}/api/owner`).request;
      expect(request.method).toBe(call.method);
      expect(request.body).toBe(call.body);
    });
  }

  it('should send a body as JSON without a header of our own', () => {
    repository.create('api/owner', body).subscribe();

    const request = http.expectOne(`${environment.urlAddress}/api/owner`).request;
    expect(request.detectContentTypeHeader()).toBe('application/json');
  });
});
