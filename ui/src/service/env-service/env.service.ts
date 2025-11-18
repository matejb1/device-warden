import { inject, Injectable, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Config } from '../../interfaces/config';
import { map, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class EnvService {
  private config: Config | undefined;
  private readonly restClient: HttpClient = inject(HttpClient);

  public loadConfig(): Observable<Config> {
    return this.restClient.get<Config>('/config.json').pipe(map((cfg) => (this.config = cfg)));
  }

  public getConfig(): Config | undefined {
    return this.config;
  }
}
