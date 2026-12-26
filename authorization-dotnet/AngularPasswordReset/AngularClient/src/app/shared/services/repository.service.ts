import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';

import { Claim } from '../../_interfaces/claim.model';
import { Company } from '../../_interfaces/company.model';
import { EnvironmentUrlService } from './environment-url.service';

@Service()
export class RepositoryService {
  private http = inject(HttpClient);
  private envUrl = inject(EnvironmentUrlService);

  public getData = (route: string) => {
    return this.http.get<Company[]>(this.createCompleteRoute(route, this.envUrl.urlAddress));
  }

  public getClaims = (route: string) => {
    return this.http.get<Claim[]>(this.createCompleteRoute(route, this.envUrl.urlAddress));
  }

  private createCompleteRoute = (route: string, envAddress: string) => {
    return `${envAddress}/${route}`;
  }
}
