import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

import { Owner } from '../../_interface/owner.model';
import { ErrorHandlerService } from '../../shared/error-handler.service';
import { RepositoryService } from '../../shared/repository.service';
import { AccountData } from './account-data/account-data';
import { OwnerData } from './owner-data/owner-data';

@Component({
  imports: [AccountData, OwnerData],
  selector: 'app-owner-details',
  styleUrl: './owner-details.css',
  templateUrl: './owner-details.html',
})
export class OwnerDetails implements OnInit {
  public owner = signal<Owner | undefined>(undefined);
  public showAccounts = '';

  private repository = inject(RepositoryService);
  private activeRoute = inject(ActivatedRoute);
  private errorHandler = inject(ErrorHandlerService);

  ngOnInit() {
    this.getOwnerDetails();
  }

  private getOwnerDetails = () => {
    const id: string = this.activeRoute.snapshot.params['id'];
    const apiUrl: string = `api/owner/${id}/account`;

    this.repository.getData<Owner>(apiUrl)
    .subscribe({
      next: (owner) => {
        this.owner.set(owner);
      },
      error: (error: HttpErrorResponse) => {
        this.errorHandler.handleError(error);
      }
    })
  }
}
