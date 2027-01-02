import { Component, OnInit, inject, signal } from '@angular/core';

import { Claim } from '../_interfaces/claim.model';
import { RepositoryService } from '../shared/services/repository.service';

@Component({
  imports: [],
  selector: 'app-privacy',
  styleUrl: './privacy.css',
  templateUrl: './privacy.html',
})
export class Privacy implements OnInit {
  public claims = signal<Claim[]>([]);

  private repository = inject(RepositoryService);

  ngOnInit(): void {
    this.getClaims();
  }

  public getClaims = () => {
    this.repository.getClaims('api/companies/privacy')
    .subscribe({
      next: (res: Claim[]) => this.claims.set(res),
      error: (err: Error) => console.log(err.message)
    })
  }
}
