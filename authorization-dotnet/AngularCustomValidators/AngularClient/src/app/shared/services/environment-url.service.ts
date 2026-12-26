import { Service } from '@angular/core';

import { environment } from '../../../environments/environment';

@Service()
export class EnvironmentUrlService {
  public urlAddress: string = environment.urlAddress;
}
