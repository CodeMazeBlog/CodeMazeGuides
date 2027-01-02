import { Component, EventEmitter, Output } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterLink } from '@angular/router';

@Component({
  imports: [MatButtonModule, MatIconModule, MatToolbarModule, RouterLink],
  selector: 'app-header',
  styleUrl: './header.css',
  templateUrl: './header.html',
})
export class Header {
  @Output() public sidenavToggle = new EventEmitter<void>();

  public onToggleSidenav = () => {
    this.sidenavToggle.emit();
  }
}
