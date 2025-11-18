import { inject, Injectable } from '@angular/core';
import { EnvService } from '../env-service/env.service';
import { HttpClient } from '@angular/common/http';
import { DeviceApplication } from '../../interfaces/DeviceApplication';
import { Observable } from 'rxjs';
import { ɵFormGroupValue, ɵTypedOrUntyped } from '@angular/forms';

@Injectable({
  providedIn: 'root',
})
export class DeviceApplicationService {
  private restClient: HttpClient = inject(HttpClient);
  private envService: EnvService = inject(EnvService);

  public getAllApplicationsByDeviceId(idDevice: number): Observable<DeviceApplication[]> {
    return this.restClient.get<DeviceApplication[]>(this.envService.getConfig()?.API_URL + `/device-applications/${idDevice}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public addApplicationsByDeviceId(idDevice: number, data: DeviceApplication[]): Observable<any> {
    return this.restClient.post(this.envService.getConfig()?.API_URL + `/device-applications/${idDevice}`, data, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public updateApplicationsByDeviceId(idDevice: number, data: DeviceApplication[]): Observable<any> {
    return this.restClient.put(this.envService.getConfig()?.API_URL + `/device-applications/${idDevice}`, data, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public deleteApplication(id: number): Observable<any> {
    return this.restClient.delete(this.envService.getConfig()?.API_URL + `/device-applications/${id}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public isDeviceApplicationValid(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>): boolean {
    for (let item of value) {
      if (!item.username || !item.password || parseInt(item.idApplicationType) <= 0 || !item.name) {
        return false;
      }
    }
    return true;
  }

  public mapToDeviceApplicationList(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>): DeviceApplication[] {
    let data: DeviceApplication[] = [];
    for (let item of value) {
      let devApp: DeviceApplication = {
        name: item.name,
        idApplicationType: parseInt(item.idApplicationType),
        username: item.username,
        password: item.password,
        url: item.url,
      };

      if (item.id !== undefined && item.id !== -1) {
        devApp.id = item.id;
      }
      data.push(devApp);
    }
    return data;
  }
}
