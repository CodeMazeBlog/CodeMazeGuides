import { Routes } from '@angular/router';

import { OwnerCreate } from './owner-create/owner-create';
import { OwnerDetails } from './owner-details/owner-details';
import { OwnerList } from './owner-list/owner-list';

export const routes: Routes = [
  { path: 'owners', component: OwnerList },
  { path: 'details/:id', component: OwnerDetails },
  { path: 'create', component: OwnerCreate }
];
