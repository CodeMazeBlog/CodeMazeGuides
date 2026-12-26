import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ResetPasswordDto } from '../../_interfaces/resetPassword/resetPasswordDto.model';
import { PasswordConfirmationValidatorService } from '../../shared/custom-validators/password-confirmation-validator.service';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-reset-password',
  styleUrl: './reset-password.css',
  templateUrl: './reset-password.html',
})
export class ResetPassword implements OnInit {
  resetPasswordForm!: FormGroup;
  showSuccess = signal(false);
  showError = signal(false);
  errorMessage = signal('');

  private token = '';
  private email = '';

  private authService = inject(AuthenticationService);
  private passConfValidator = inject(PasswordConfirmationValidatorService);
  private route = inject(ActivatedRoute);

  ngOnInit(): void {
    this.resetPasswordForm = new FormGroup({
      password: new FormControl('', [Validators.required]),
      confirm: new FormControl('')
    });

    const password = this.resetPasswordForm.get('password')!;
    const confirm = this.resetPasswordForm.get('confirm')!;
    confirm.setValidators([Validators.required, this.passConfValidator.validateConfirmPassword(password)]);
    password.valueChanges.subscribe(() => confirm.updateValueAndValidity());

    this.token = this.route.snapshot.queryParams['token'];
    this.email = this.route.snapshot.queryParams['email'];
  }

  public validateControl = (controlName: string) => {
    const control = this.resetPasswordForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  public hasError = (controlName: string, errorName: string) => {
    return this.resetPasswordForm.get(controlName)?.hasError(errorName) ?? false;
  }

  public resetPassword = (resetPasswordFormValue: any) => {
    this.showError.set(false);
    this.showSuccess.set(false);
    const resetPass = { ...resetPasswordFormValue };

    const resetPassDto: ResetPasswordDto = {
      password: resetPass.password,
      confirmPassword: resetPass.confirm,
      token: this.token,
      email: this.email
    };

    this.authService.resetPassword('api/accounts/resetpassword', resetPassDto)
    .subscribe({
      next: (_) => this.showSuccess.set(true),
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
