import { Component, OnDestroy, signal } from '@angular/core';
import { MatCheckboxChange, MatCheckboxModule } from '@angular/material/checkbox';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  imports: [MatCheckboxModule, MatProgressSpinnerModule],
  selector: 'app-server-error',
  styleUrl: './server-error.css',
  templateUrl: './server-error.html',
})
export class ServerError implements OnDestroy {
  public reportedError = false;
  public errorPercentage = signal(0);
  private timer?: ReturnType<typeof setInterval>;

  ngOnDestroy() {
    this.stopTimer();
  }

  public checkChanged = (event: MatCheckboxChange) => {
    this.reportedError = event.checked;

    this.reportedError ? this.startTimer() : this.stopTimer();
  }

  private startTimer = () => {
    this.timer = setInterval(() => {
      this.errorPercentage.update(percentage => percentage + 1);

      if (this.errorPercentage() === 100) {
        clearInterval(this.timer);
      }
    }, 30);
  }

  private stopTimer = () => {
    clearInterval(this.timer);
    this.errorPercentage.set(0);
  }
}
