import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { EnvService } from '../env-service/env.service';
import { RemoteProtocol } from '../../interfaces/RemoteProtocol';
@Injectable({
  providedIn: 'root',
})
export class RemoteProtocolService {
  private restClient: HttpClient = inject(HttpClient);
  private envService: EnvService = inject(EnvService);

  public getRemoteProtocols(): Observable<RemoteProtocol[]> {
    return this.restClient.get<RemoteProtocol[]>(this.envService.getConfig()?.API_URL + '/remote-protocol', {
      headers: {
        Authorization: 'Bearer ' + localStorage.getItem('jwt'),
      },
    });
  }
}
