import { Component, inject } from '@angular/core';
import { LoginService } from '../../service/login-service/login.service';
import { CredentalsDTO } from '../../interfaces/CredentalsDTO';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  private formBuilder: FormBuilder = inject(FormBuilder);
  private readonly loginService: LoginService = inject(LoginService);
  private router: Router = inject(Router);

  checkoutForm: FormGroup = this.formBuilder.group({
    username: new FormControl(''),
    password: new FormControl(''),
  });

  protected onSubmit(): void {
    let credentials: CredentalsDTO = {
      username: this.checkoutForm.value.username,
      password: this.checkoutForm.value.password,
    };
    if (!this.loginService.isUserLoggedIn()) {
      this.loginService.login(credentials).subscribe((data: any) => {
        this.loginService.interceptToken(data);
        this.router.navigate(['/home']);
      });
    }
  }
}
