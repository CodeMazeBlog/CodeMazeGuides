import { Component } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';

@Component({
  imports: [MatButtonModule, MatDialogModule],
  selector: 'app-success-dialog',
  styleUrl: './success-dialog.css',
  templateUrl: './success-dialog.html',
})
export class SuccessDialog {}
