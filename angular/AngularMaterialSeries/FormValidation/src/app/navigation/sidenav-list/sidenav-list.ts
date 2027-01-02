import { Component, EventEmitter, Output } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { RouterLink } from '@angular/router';

@Component({
  imports: [MatIconModule, MatListModule, MatMenuModule, RouterLink],
  selector: 'app-sidenav-list',
  styleUrl: './sidenav-list.css',
  templateUrl: './sidenav-list.html',
})
export class SidenavList {
  @Output() sidenavClose = new EventEmitter<void>();

  public onSidenavClose = () => {
    this.sidenavClose.emit();
  }
}
