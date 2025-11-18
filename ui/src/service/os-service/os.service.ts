import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { EnvService } from '../env-service/env.service';
import { Os } from '../../interfaces/Os';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class OsService {
  private readonly restClient: HttpClient = inject(HttpClient);
  private readonly envSerice: EnvService = inject(EnvService);

  public getOslist(): Observable<Os[]> {
    return this.restClient.get<Os[]>(this.envSerice.getConfig()?.API_URL + '/os', {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }
}
