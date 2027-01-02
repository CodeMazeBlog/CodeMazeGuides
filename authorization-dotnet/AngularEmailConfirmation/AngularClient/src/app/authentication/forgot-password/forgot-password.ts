import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { ForgotPasswordDto } from '../../_interfaces/resetPassword/forgotPasswordDto.model';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-forgot-password',
  styleUrl: './forgot-password.css',
  templateUrl: './forgot-password.html',
})
export class ForgotPassword implements OnInit {
  forgotPasswordForm!: FormGroup;
  successMessage = signal('');
  errorMessage = signal('');
  showSuccess = signal(false);
  showError = signal(false);

  private authService = inject(AuthenticationService);

  ngOnInit(): void {
    this.forgotPasswordForm = new FormGroup({
      email: new FormControl('', [Validators.required, Validators.email])
    });
  }

  public validateControl = (controlName: string) => {
    const control = this.forgotPasswordForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  public hasError = (controlName: string, errorName: string) => {
    return this.forgotPasswordForm.get(controlName)?.hasError(errorName) ?? false;
  }

  public forgotPassword = (forgotPasswordFormValue: any) => {
    this.showError.set(false);
    this.showSuccess.set(false);
    const forgotPass = { ...forgotPasswordFormValue };

    const forgotPassDto: ForgotPasswordDto = {
      email: forgotPass.email
    };

    this.authService.forgotPassword('api/accounts/forgotpassword', forgotPassDto)
    .subscribe({
      next: (_) => {
        this.successMessage.set('If the account exists, the link has been sent, please check your email to reset your password.');
        this.showSuccess.set(true);
      },
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
