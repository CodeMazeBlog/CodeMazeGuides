import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';

import { Company } from '../../_interfaces/company.model';
import { RepositoryService } from '../../shared/services/repository.service';

@Component({
  imports: [],
  selector: 'app-companies',
  styleUrl: './companies.css',
  templateUrl: './companies.html',
})
export class Companies implements OnInit {
  public companies = signal<Company[]>([]);

  private repository = inject(RepositoryService);

  ngOnInit(): void {
    this.getCompanies();
  }

  getCompanies = () => {
    const apiAddress: string = 'api/companies';
    this.repository.getData(apiAddress)
    .subscribe({
      next: (com: Company[]) => this.companies.set(com),
      error: (err: HttpErrorResponse) => console.log(err)
    })
  }
}
