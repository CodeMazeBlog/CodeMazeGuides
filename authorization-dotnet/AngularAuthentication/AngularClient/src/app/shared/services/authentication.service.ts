import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { Subject } from 'rxjs';

import { AuthResponseDto } from '../../_interfaces/response/authResponseDto.model';
import { RegistrationResponseDto } from '../../_interfaces/response/registrationResponseDto.model';
import { UserForAuthenticationDto } from '../../_interfaces/user/userForAuthenticationDto.model';
import { UserForRegistrationDto } from '../../_interfaces/user/userForRegistrationDto.model';
import { EnvironmentUrlService } from './environment-url.service';

@Service()
export class AuthenticationService {
  private http = inject(HttpClient);
  private envUrl = inject(EnvironmentUrlService);

  private authChangeSub = new Subject<boolean>();
  public authChanged = this.authChangeSub.asObservable();

  public registerUser = (route: string, body: UserForRegistrationDto) => {
    return this.http.post<RegistrationResponseDto>(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public loginUser = (route: string, body: UserForAuthenticationDto) => {
    return this.http.post<AuthResponseDto>(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public logout = () => {
    localStorage.removeItem('token');
    this.sendAuthStateChangeNotification(false);
  }

  public sendAuthStateChangeNotification = (isAuthenticated: boolean) => {
    this.authChangeSub.next(isAuthenticated);
  }

  private createCompleteRoute = (route: string, envAddress: string) => {
    return `${envAddress}/${route}`;
  }
}
