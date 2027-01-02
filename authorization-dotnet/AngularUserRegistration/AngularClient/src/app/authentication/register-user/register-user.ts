import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';

import { UserForRegistrationDto } from '../../_interfaces/user/userForRegistrationDto.model';
import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-register-user',
  styleUrl: './register-user.css',
  templateUrl: './register-user.html',
})
export class RegisterUser implements OnInit {
  registerForm!: FormGroup;

  private authService = inject(AuthenticationService);

  ngOnInit(): void {
    this.registerForm = new FormGroup({
      firstName: new FormControl(''),
      lastName: new FormControl(''),
      email: new FormControl('', [Validators.required, Validators.email]),
      password: new FormControl('', [Validators.required]),
      confirm: new FormControl('')
    });
  }

  public validateControl = (controlName: string) => {
    const control = this.registerForm.get(controlName);

    return control !== null && control.invalid && control.touched;
  }

  public hasError = (controlName: string, errorName: string) => {
    return this.registerForm.get(controlName)?.hasError(errorName) ?? false;
  }

  public registerUser = (registerFormValue: any) => {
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
      next: (_) => console.log('Successful registration'),
      error: (err: HttpErrorResponse) => console.log(err.error.errors)
    })
  }
}
