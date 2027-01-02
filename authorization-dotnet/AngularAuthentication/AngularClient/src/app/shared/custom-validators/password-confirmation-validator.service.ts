import { Service } from '@angular/core';
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

@Service()
export class PasswordConfirmationValidatorService {
  public validateConfirmPassword = (passwordControl: AbstractControl): ValidatorFn => {
    return (confirmationControl: AbstractControl): ValidationErrors | null => {
      const confirmValue = confirmationControl.value;
      const passwordValue = passwordControl.value;

      if (confirmValue === '') {
        return null;
      }

      if (confirmValue !== passwordValue) {
        return { mustMatch: true };
      }

      return null;
    };
  }
}
