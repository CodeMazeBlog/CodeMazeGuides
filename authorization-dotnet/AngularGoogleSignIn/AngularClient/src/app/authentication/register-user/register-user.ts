import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

import { UserForRegistrationDto } from '../../_interfaces/user/userForRegistrationDto.model';
import { PasswordConfirmationValidatorService } from '../../shared/custom-validators/password-confirmation-validator.service';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-register-user',
  styleUrl: './register-user.css',
  templateUrl: './register-user.html',
})
export class RegisterUser implements OnInit {
  registerForm!: FormGroup;
  errorMessage = signal('');
  showError = signal(false);

  private authService = inject(AuthenticationService);
  private passConfValidator = inject(PasswordConfirmationValidatorService);
  private router = inject(Router);

  ngOnInit(): void {
    this.registerForm = new FormGroup({
      firstName: new FormControl(''),
      lastName: new FormControl(''),
      email: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [Validators.required]),
      confirm: new FormControl('')
    });

    const password = this.registerForm.get('password')!;
    const confirm = this.registerForm.get('confirm')!;
    confirm.setValidators([Validators.required, this.passConfValidator.validateConfirmPassword(password)]);
    password.valueChanges.subscribe(() => confirm.updateValueAndValidity());
  }

  public validateControl = (controlName: string) => {
    const control = this.registerForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  public hasError = (controlName: string, errorName: string) => {
    return this.registerForm.get(controlName)?.hasError(errorName) ?? false;
  }

  public registerUser = (registerFormValue: any) => {
    this.showError.set(false);
    const formValues = { ...registerFormValue };

    const user: UserForRegistrationDto = {
      firstName: formValues.firstName,
      lastName: formValues.lastName,
      email: formValues.email,
      password: formValues.password,
      confirmPassword: formValues.confirm
    };

    this.authService.registerUser('api/accounts/registration', user)
    .subscribe({
      next: (_) => this.router.navigate(['/authentication/login']),
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
