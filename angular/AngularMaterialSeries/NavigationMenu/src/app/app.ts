import { Component, signal } from '@angular/core';
import { MatSidenavModule } from '@angular/material/sidenav';
import { RouterOutlet } from '@angular/router';

import { Layout } from './layout/layout';
import { Header } from './navigation/header/header';
import { SidenavList } from './navigation/sidenav-list/sidenav-list';

@Component({
  imports: [Header, Layout, MatSidenavModule, RouterOutlet, SidenavList],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('ang-material-owneraccount');
}
