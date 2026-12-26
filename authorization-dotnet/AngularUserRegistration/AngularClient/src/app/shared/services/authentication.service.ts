import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';

import { RegistrationResponseDto } from '../../_interfaces/response/registrationResponseDto.model';
import { UserForRegistrationDto } from '../../_interfaces/user/userForRegistrationDto.model';
import { EnvironmentUrlService } from './environment-url.service';

@Service()
export class AuthenticationService {
  private http = inject(HttpClient);
  private envUrl = inject(EnvironmentUrlService);

  public registerUser = (route: string, body: UserForRegistrationDto) => {
    return this.http.post<RegistrationResponseDto>(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  private createCompleteRoute = (route: string, envAddress: string) => {
    return `${envAddress}/${route}`;
  }
}
