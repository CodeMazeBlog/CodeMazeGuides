import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { AuthenticationService } from '../../shared/services/authentication.service';

@Component({
  imports: [RouterLink],
  selector: 'app-email-confirmation',
  styleUrl: './email-confirmation.css',
  templateUrl: './email-confirmation.html',
})
export class EmailConfirmation implements OnInit {
  showSuccess = signal(false);
  showError = signal(false);
  errorMessage = signal('');

  private authService = inject(AuthenticationService);
  private route = inject(ActivatedRoute);

  ngOnInit(): void {
    this.confirmEmail();
  }

  private confirmEmail = () => {
    const token = this.route.snapshot.queryParams['token'];
    const email = this.route.snapshot.queryParams['email'];

    this.authService.confirmEmail('api/accounts/emailconfirmation', token, email)
    .subscribe({
      next: (_) => this.showSuccess.set(true),
      error: (err: Error) => {
        this.errorMessage.set(err.message);
        this.showError.set(true);
      }
    })
  }
}
