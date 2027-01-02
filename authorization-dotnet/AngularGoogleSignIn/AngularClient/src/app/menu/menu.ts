import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CollapseDirective } from 'ngx-bootstrap/collapse';

import { AuthenticationService } from '../shared/services/authentication.service';

@Component({
  imports: [RouterLink, RouterLinkActive, CollapseDirective],
  selector: 'app-menu',
  styleUrl: './menu.css',
  templateUrl: './menu.html',
})
export class Menu {
  isExpanded = false;
  isUserAuthenticated = signal(false);

  private authService = inject(AuthenticationService);
  private router = inject(Router);

  constructor() {
    this.authService.authChanged
    .subscribe(res => {
      this.isUserAuthenticated.set(res);
    })
  }

  public logout = () => {
    this.authService.logout();

    if (this.authService.isExternalAuth) {
      this.authService.signOutExternal();
    }

    this.router.navigate(['/']);
  }
}
