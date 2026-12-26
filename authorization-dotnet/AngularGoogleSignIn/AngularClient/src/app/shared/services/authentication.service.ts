import { HttpClient } from '@angular/common/http';
import { Service, inject } from '@angular/core';
import { SocialAuthService, SocialUser } from '@abacritt/angularx-social-login';
import { JwtHelperService } from '@auth0/angular-jwt';
import { Subject } from 'rxjs';

import { ExternalAuthDto } from '../../_interfaces/externalAuth/externalAuthDto.model';
import { ForgotPasswordDto } from '../../_interfaces/resetPassword/forgotPasswordDto.model';
import { ResetPasswordDto } from '../../_interfaces/resetPassword/resetPasswordDto.model';
import { AuthResponseDto } from '../../_interfaces/response/authResponseDto.model';
import { RegistrationResponseDto } from '../../_interfaces/response/registrationResponseDto.model';
import { TwoFactorDto } from '../../_interfaces/twoFactor/twoFactorDto.model';
import { UserForAuthenticationDto } from '../../_interfaces/user/userForAuthenticationDto.model';
import { UserForRegistrationDto } from '../../_interfaces/user/userForRegistrationDto.model';
import { EnvironmentUrlService } from './environment-url.service';

@Service()
export class AuthenticationService {
  private http = inject(HttpClient);
  private envUrl = inject(EnvironmentUrlService);
  private jwtHelper = inject(JwtHelperService);
  private externalAuthService = inject(SocialAuthService);

  private authChangeSub = new Subject<boolean>();
  private extAuthChangeSub = new Subject<SocialUser>();
  public authChanged = this.authChangeSub.asObservable();
  public extAuthChanged = this.extAuthChangeSub.asObservable();
  public isExternalAuth = false;

  constructor() {
    this.externalAuthService.authState.subscribe((user: SocialUser | null) => {
      this.isExternalAuth = user !== null;

      if (user) {
        this.extAuthChangeSub.next(user);
      }
    })
  }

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

  public isUserAuthenticated = (): boolean => {
    const token = localStorage.getItem('token');

    return token !== null && !this.jwtHelper.isTokenExpired(token);
  }

  public isUserAdmin = (): boolean => {
    const token = localStorage.getItem('token');
    const decodedToken = token ? this.jwtHelper.decodeToken(token) : null;
    const role = decodedToken?.['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];

    return Array.isArray(role) ? role.includes('Administrator') : role === 'Administrator';
  }

  public forgotPassword = (route: string, body: ForgotPasswordDto) => {
    return this.http.post(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public resetPassword = (route: string, body: ResetPasswordDto) => {
    return this.http.post(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public confirmEmail = (route: string, token: string, email: string) => {
    return this.http.get(this.createCompleteRoute(route, this.envUrl.urlAddress), { params: { token, email } });
  }

  public twoStepLogin = (route: string, body: TwoFactorDto) => {
    return this.http.post<AuthResponseDto>(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public externalLogin = (route: string, body: ExternalAuthDto) => {
    return this.http.post<AuthResponseDto>(this.createCompleteRoute(route, this.envUrl.urlAddress), body);
  }

  public signOutExternal = () => {
    this.externalAuthService.signOut();
  }

  private createCompleteRoute = (route: string, envAddress: string) => {
    return `${envAddress}/${route}`;
  }
}
