import { DatePipe } from '@angular/common';
import { Component, Input } from '@angular/core';
import { MatExpansionModule } from '@angular/material/expansion';

import { Account } from '../../../_interface/account.model';

@Component({
  imports: [DatePipe, MatExpansionModule],
  selector: 'app-account-data',
  styleUrl: './account-data.css',
  templateUrl: './account-data.html',
})
export class AccountData {
  @Input() public accounts: Account[] = [];
}
