import { Component, inject } from '@angular/core';
import { NavbarComponent } from '../navbar/navbar.component';
import { DeviceService } from '../../service/device-service/device.service';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { Device } from '../../interfaces/Device';
import { AsyncPipe } from '@angular/common';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';

@Component({
  selector: 'app-home',
  imports: [RouterLink, AsyncPipe],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css',
})
export class HomeComponent {
  private readonly deviceService: DeviceService = inject(DeviceService);
  protected deviceList: Observable<Device[]> = this.deviceService.allDevices;

  public deleteDeviceComponent(id?: number): void {
    if (typeof id !== 'undefined' && confirm('Are you sure to delete device?')) {
      this.deviceService.deleteDevice(id).subscribe((data) => {
        window.location.reload();
      });
    }
  }
}
