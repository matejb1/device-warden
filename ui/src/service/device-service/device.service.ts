import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EnvService } from '../env-service/env.service';
import { Device } from '../../interfaces/Device';
import { ɵFormGroupValue, ɵTypedOrUntyped } from '@angular/forms';

@Injectable({
  providedIn: 'root',
})
export class DeviceService {
  private readonly restClient: HttpClient = inject(HttpClient);
  private readonly envService: EnvService = inject(EnvService);

  public allDevices: Observable<Device[]> = this.restClient.get<Device[]>(this.envService.getConfig()?.API_URL + '/devices', {
    headers: {
      Authorization: 'Bearer ' + localStorage.getItem('jwt'),
    },
  });

  public getDeviceById(id: number): Observable<Device> {
    return this.restClient.get<Device>(this.envService.getConfig()?.API_URL + `/devices/${id}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public addDevice(device: Device): Observable<any> {
    return this.restClient.post(this.envService.getConfig()?.API_URL + '/devices', device, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public editDevice(id: number, device: Device): Observable<any> {
    return this.restClient.put(this.envService.getConfig()?.API_URL + `/devices/${id}`, device, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public deleteDevice(id: number): Observable<any> {
    return this.restClient.delete(this.envService.getConfig()?.API_URL + `/devices/${id}`, {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }

  public isAddDeviceFormValid(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>) {
    return value.hostname && parseInt(value.idDeviceType) > 0 && parseInt(value.idOs) > 0;
  }

  public mapFormDataToDeviceDto(value: ɵTypedOrUntyped<any, ɵFormGroupValue<any>, any>, id?: number): Device {
    let device: Device = {
      hostname: value.hostname,
      ip: value.ip,
      is_serial: value.is_serial,
      idDeviceType: parseInt(value.idDeviceType),
      idOs: parseInt(value.idOs),
      description: value.description,
      specification: value.specification,
    };

    if (typeof id !== 'undefined') {
      device.id = id;
    }

    return device;
  }
}
