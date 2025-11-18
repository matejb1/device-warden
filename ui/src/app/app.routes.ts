import { Routes } from '@angular/router';
import { LoginComponent } from '../components/login/login.component';
import { StartupComponent } from '../components/startup/startup.component';
import { HomeComponent } from '../components/home/home.component';
import { AddDeviceComponent } from '../components/add-device/add-device.component';
import { RemoteFormComponent } from '../components/remote-form/remote-form.component';
import { ApplicationFormComponent } from '../components/application-form/application-form.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'home', component: HomeComponent },
  { path: 'add-device', component: AddDeviceComponent },
  { path: 'edit-device/:id', component: AddDeviceComponent },
  { path: 'remote-access/:id', component: RemoteFormComponent },
  { path: 'applications/:id', component: ApplicationFormComponent },
  { path: '', component: StartupComponent },
];
