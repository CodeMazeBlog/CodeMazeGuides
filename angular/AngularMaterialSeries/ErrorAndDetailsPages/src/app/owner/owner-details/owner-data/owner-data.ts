import { DatePipe } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { MatCardModule } from '@angular/material/card';
import { MatSelectChange, MatSelectModule } from '@angular/material/select';

import { Owner } from '../../../_interface/owner.model';

@Component({
  imports: [DatePipe, MatCardModule, MatSelectModule],
  selector: 'app-owner-data',
  styleUrl: './owner-data.css',
  templateUrl: './owner-data.html',
})
export class OwnerData {
  @Input({ required: true }) public owner!: Owner;
  @Output() selectEmitt = new EventEmitter<string>();

  public selectOptions = [{ name: 'Show', value: 'show' }, { name: `Don't Show`, value: '' }];

  public onChange = (event: MatSelectChange) => {
    this.selectEmitt.emit(event.value);
  }
}
