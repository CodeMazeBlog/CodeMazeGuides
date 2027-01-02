import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';

import { environment } from '../../environments/environment';

@Service()
export class RepositoryService {
  private http = inject(HttpClient);

  public getData = <T>(route: string) => {
    return this.http.get<T>(this.createCompleteRoute(route, environment.urlAddress));
  }

  public create = <T>(route: string, body: unknown) => {
    return this.http.post<T>(this.createCompleteRoute(route, environment.urlAddress), body);
  }

  public update = (route: string, body: unknown) => {
    return this.http.put(this.createCompleteRoute(route, environment.urlAddress), body);
  }

  public delete = (route: string) => {
    return this.http.delete(this.createCompleteRoute(route, environment.urlAddress));
  }

  private createCompleteRoute = (route: string, envAddress: string) => {
    return `${envAddress}/${route}`;
  }
}
