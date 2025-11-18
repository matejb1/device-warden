import { inject, Injectable } from '@angular/core';
import { EnvService } from '../env-service/env.service';
import { HttpClient } from '@angular/common/http';
import { ApplicationType } from '../../interfaces/ApplicationType';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ApplicationTypeService {
  private envService: EnvService = inject(EnvService);
  private restClient: HttpClient = inject(HttpClient);

  public getApplicationTypes(): Observable<ApplicationType[]> {
    return this.restClient.get<ApplicationType[]>(this.envService.getConfig()?.API_URL + '/application-type', {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }
}
