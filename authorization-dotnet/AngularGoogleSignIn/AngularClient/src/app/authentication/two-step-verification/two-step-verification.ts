import { Location } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { AuthResponseDto } from '../../_interfaces/response/authResponseDto.model';
import { TwoFactorDto } from '../../_interfaces/twoFactor/twoFactorDto.model';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-two-step-verification',
  styleUrl: './two-step-verification.css',
  templateUrl: './two-step-verification.html',
})
export class TwoStepVerification implements OnInit {
  private provider = '';
  private email = '';
  private returnUrl = '/';
  private loginToken = '';

  twoStepForm!: FormGroup;
  showError = signal(false);
  errorMessage = signal('');

  private authService = inject(AuthenticationService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private location = inject(Location);

  ngOnInit(): void {
    this.twoStepForm = new FormGroup({
      twoFactorCode: new FormControl('', [Validators.required])
    });

    this.provider = this.route.snapshot.queryParams['provider'];
    this.email = this.route.snapshot.queryParams['email'];
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/';

    const state = this.location.getState() as { loginToken?: string } | null;
    this.loginToken = state?.loginToken ?? '';

    if (!this.loginToken) {
      this.router.navigate(['/authentication/login'], { queryParams: { returnUrl: this.returnUrl } });
    }
  }

  validateControl = (controlName: string) => {
    const control = this.twoStepForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  hasError = (controlName: string, errorName: string) => {
    return this.twoStepForm.get(controlName)?.hasError(errorName) ?? false;
  }

  loginUser = (twoStepFormValue: any) => {
    this.showError.set(false);
    const formValue = { ...twoStepFormValue };

    const twoFactorDto: TwoFactorDto = {
      email: this.email,
      provider: this.provider,
      token: formValue.twoFactorCode,
      loginToken: this.loginToken
    };

    this.authService.twoStepLogin('api/accounts/twostepverification', twoFactorDto)
    .subscribe({
      next: (res: AuthResponseDto) => {
        localStorage.setItem('token', res.token);
        this.authService.sendAuthStateChangeNotification(res.isAuthSuccessful);
        this.router.navigateByUrl(this.returnUrl);
      },
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
