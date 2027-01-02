import { Routes } from '@angular/router';

import { OwnerDetails } from './owner-details/owner-details';
import { OwnerList } from './owner-list/owner-list';

export const routes: Routes = [
  { path: 'owners', component: OwnerList },
  { path: 'details/:id', component: OwnerDetails }
];
