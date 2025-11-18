import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { EnvService } from '../env-service/env.service';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ShortcutService {
  private restClient: HttpClient = inject(HttpClient);
  private envService: EnvService = inject(EnvService);

  public getShortcutFile(idRemoteProtocol: number): Observable<any> {
    let headers: HttpHeaders = new HttpHeaders()
      .set('Content-Type', 'application/json')
      .set('Authorization', 'Bearer ' + localStorage.getItem('jwt'));
    return this.restClient.get<any>(this.envService.getConfig()?.API_URL + `/shortcuts/${idRemoteProtocol}`, {
      responseType: 'text' as 'json',
      headers: headers,
    });
  }
}
