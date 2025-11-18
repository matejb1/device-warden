import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DeviceType } from '../../interfaces/DeviceType';
import { EnvService } from '../env-service/env.service';

@Injectable({
  providedIn: 'root',
})
export class DeviceTypeService {
  private envService: EnvService = inject(EnvService);
  private restClient: HttpClient = inject(HttpClient);

  public getAllDeviceTypes(): Observable<DeviceType[]> {
    return this.restClient.get<DeviceType[]>(this.envService.getConfig()?.API_URL + '/device-type', {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }
}
