import { JwtHelperService } from '@auth0/angular-jwt';
import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { EnvService } from '../env-service/env.service';
import { Observable } from 'rxjs';
import { CredentalsDTO } from '../../interfaces/CredentalsDTO';

@Injectable({
  providedIn: 'root',
})
export class LoginService {
  private isLoggedIn: boolean = false;
  private readonly http: HttpClient = inject(HttpClient);
  private readonly envSerice: EnvService = inject(EnvService);
  private jwtHelperService: JwtHelperService = new JwtHelperService();

  public login(credentails: CredentalsDTO): Observable<any> {
    // GET access token from localstorage and check if it's valid
    let token = localStorage.getItem('jwt');
    this.checkJwt(token);

    if (this.isLoggedIn) {
      return new Observable<any>();
    }

    // jwt has expired, or it doesn't exist - get a new one
    let body = this.createBody(credentails);

    return this.http.post<string>(<string>this.envSerice.getConfig()?.KEYCLOAK_LOGIN_URL, body, {
      headers: new HttpHeaders().set('Content-Type', 'application/x-www-form-urlencoded'),
    });
  }

  private checkJwt(token: string | null): void {
    if (!token) {
      return;
    }

    let data = this.jwtHelperService.decodeToken(token);

    if (this.jwtHelperService.isTokenExpired(token)) {
      this.isLoggedIn = false;
    }
  }

  public interceptToken(data: any): void {
    localStorage.setItem('jwt', data.access_token);
    this.isLoggedIn = true;
  }

  private createBody(credentails: CredentalsDTO): URLSearchParams {
    let body = new URLSearchParams();
    body.set('client_id', <string>this.envSerice.getConfig()?.KEYCLOAK_CLIENT_ID);
    body.set('grant_type', 'password');
    body.set('username', credentails.username);
    body.set('password', credentails.password);
    return body;
  }

  public isUserLoggedIn(): boolean {
    return this.isLoggedIn;
  }
}
