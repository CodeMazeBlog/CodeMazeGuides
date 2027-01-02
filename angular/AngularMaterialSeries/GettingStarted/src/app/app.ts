import { Component, signal } from '@angular/core';

import { Home } from './home/home';
import { Layout } from './layout/layout';

@Component({
  imports: [Home, Layout],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('ang-material-owneraccount');
}
