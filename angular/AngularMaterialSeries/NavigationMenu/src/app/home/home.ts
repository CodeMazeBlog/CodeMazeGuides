import { Component } from '@angular/core';
import { MatTabChangeEvent, MatTabsModule } from '@angular/material/tabs';

@Component({
  imports: [MatTabsModule],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {
  public executeSelectedChange = (event: MatTabChangeEvent) => {
    console.log(event);
  }
}
