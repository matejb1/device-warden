import { inject, Injectable } from '@angular/core';
import { EnvService } from '../env-service/env.service';
import { ɵFormGroupValue, ɵTypedOrUntyped } from '@angular/forms';
import { DeviceRemoteProtocol } from '../../interfaces/DeviceRemoteProtocol';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class DeviceRemoteProtocolService {
  private envService: EnvService = inject(EnvService);
  private restClient: HttpClient = inject(HttpClient);

  public getRemoteProtocolsPerDevice(idDevice: number): Observable<DeviceRemoteProtocol[]> {
    return this.restClient.get<DeviceRemoteProtocol[]>(this.envService.getConfig()?.API_URL + `/device-remote-protocol/${idDevice}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public addRemoteProtocolsPerDevice(idDevice: number, data: DeviceRemoteProtocol[]): Observable<any> {
    return this.restClient.post(this.envService.getConfig()?.API_URL + `/device-remote-protocol/${idDevice}`, data, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public updateRemoteProtocolsPerDevice(idDevice: number, data: DeviceRemoteProtocol[]): Observable<any> {
    return this.restClient.put(this.envService.getConfig()?.API_URL + `/device-remote-protocol/${idDevice}`, data, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public deleteDeviceRemoteProtocol(id: number): Observable<any> {
    return this.restClient.delete(this.envService.getConfig()?.API_URL + `/device-remote-protocol/${id}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public isRemoteProtocolDataValid(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>): boolean {
    for (let item of value) {
      if (!item.username || !item.password || parseInt(item.idRemoteProtocol) <= 0) {
        return false;
      }
    }
    return true;
  }

  public mapToDeviceRemoteProtocolList(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>): DeviceRemoteProtocol[] {
    let data: DeviceRemoteProtocol[] = [];

    for (let item of value) {
      let devRP: DeviceRemoteProtocol = {
        idRemoteProtocol: item.idRemoteProtocol,
        username: item.username,
        password: item.password,
      };

      if (item.id && item.id !== -1) {
        devRP.id = item.id;
      }
      data.push(devRP);
    }
    return data;
  }
}
