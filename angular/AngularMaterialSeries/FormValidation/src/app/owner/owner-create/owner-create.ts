import { Location, formatDate } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { provideNativeDateAdapter } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

import { Owner } from '../../_interface/owner.model';
import { OwnerForCreation } from '../../_interface/ownerForCreation.model';
import { SuccessDialog } from '../../shared/dialogs/success-dialog/success-dialog';
import { ErrorHandlerService } from '../../shared/error-handler.service';
import { RepositoryService } from '../../shared/repository.service';

@Component({
  imports: [
    MatButtonModule,
    MatCardModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
  ],
  providers: [provideNativeDateAdapter()],
  selector: 'app-owner-create',
  styleUrl: './owner-create.css',
  templateUrl: './owner-create.html',
})
export class OwnerCreate implements OnInit {
  public ownerForm!: FormGroup;

  private dialogConfig: MatDialogConfig = {
    width: '400px',
    disableClose: true
  };

  private location = inject(Location);
  private repository = inject(RepositoryService);
  private dialog = inject(MatDialog);
  private errorService = inject(ErrorHandlerService);

  ngOnInit() {
    this.ownerForm = new FormGroup({
      name: new FormControl('', [Validators.required, Validators.maxLength(60)]),
      dateOfBirth: new FormControl(new Date()),
      address: new FormControl('', [Validators.required, Validators.maxLength(100)])
    });
  }

  public hasError = (controlName: string, errorName: string) => {
    return this.ownerForm.controls[controlName].hasError(errorName);
  }

  public onCancel = () => {
    this.location.back();
  }

  public createOwner = (ownerFormValue: any) => {
    if (this.ownerForm.valid) {
      this.executeOwnerCreation(ownerFormValue);
    }
  }

  private executeOwnerCreation = (ownerFormValue: any) => {
    const owner: OwnerForCreation = {
      name: ownerFormValue.name,
      dateOfBirth: formatDate(ownerFormValue.dateOfBirth, 'yyyy-MM-dd', 'en-US'),
      address: ownerFormValue.address
    }

    const apiUrl = 'api/owner';
    this.repository.create<Owner>(apiUrl, owner)
    .subscribe({
      next: () => {
        const dialogRef = this.dialog.open(SuccessDialog, this.dialogConfig);

        //we are subscribing on the [mat-dialog-close] attribute as soon as we click on the dialog button
        dialogRef.afterClosed()
        .subscribe(() => {
          this.location.back();
        });
      },
      error: (error: HttpErrorResponse) => {
        this.errorService.handleError(error);
      }
    })
  }
}
