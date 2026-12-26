import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

import { AuthResponseDto } from '../../_interfaces/response/authResponseDto.model';
import { UserForAuthenticationDto } from '../../_interfaces/user/userForAuthenticationDto.model';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login implements OnInit {
  private returnUrl = '/';

  loginForm!: FormGroup;
  errorMessage = signal('');
  showError = signal(false);

  private authService = inject(AuthenticationService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  ngOnInit(): void {
    this.loginForm = new FormGroup({
      username: new FormControl('', [Validators.required]),
      password: new FormControl('', [Validators.required])
    });

    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';
  }

  validateControl = (controlName: string) => {
    const control = this.loginForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  hasError = (controlName: string, errorName: string) => {
    return this.loginForm.get(controlName)?.hasError(errorName) ?? false;
  }

  loginUser = (loginFormValue: any) => {
    this.showError.set(false);
    const login = { ...loginFormValue };

    const userForAuth: UserForAuthenticationDto = {
      email: login.username,
      password: login.password
    };

    this.authService.loginUser('api/accounts/login', userForAuth)
    .subscribe({
      next: (res: AuthResponseDto) => {
        if (res.is2StepVerificationRequired) {
          this.router.navigate(['/authentication/twostepverification'], {
            queryParams: { returnUrl: this.returnUrl, provider: res.provider, email: userForAuth.email },
            state: { loginToken: res.loginToken }
          });
        }
        else {
          localStorage.setItem('token', res.token);
          this.authService.sendAuthStateChangeNotification(res.isAuthSuccessful);
          this.router.navigateByUrl(this.returnUrl);
        }
      },
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
