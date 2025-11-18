import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { AsyncPipe } from '@angular/common';
import { Observable } from 'rxjs';
import { DeviceType } from '../../interfaces/DeviceType';
import { DeviceTypeService } from '../../service/device-type-service/device-type.service';
import { OsService } from '../../service/os-service/os.service';
import { Os } from '../../interfaces/Os';
import { DeviceService } from '../../service/device-service/device.service';
import { Device } from '../../interfaces/Device';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-add-device',
  imports: [ReactiveFormsModule, AsyncPipe, RouterLink],
  templateUrl: './add-device.component.html',
  styleUrl: './add-device.component.css',
})
export class AddDeviceComponent implements OnInit {
  private formBuilder: FormBuilder = inject(FormBuilder);
  private deviceTypeSerivce: DeviceTypeService = inject(DeviceTypeService);
  private osService: OsService = inject(OsService);
  private deviceService: DeviceService = inject(DeviceService);
  private router: Router = inject(Router);
  private route: ActivatedRoute = inject(ActivatedRoute);

  protected isEditComponent: boolean = false;

  protected deviceTypeList: Observable<DeviceType[]> = this.deviceTypeSerivce.getAllDeviceTypes();
  protected osList: Observable<Os[]> = this.osService.getOslist();
  protected device: Device | null = null;

  protected idDevice: number = this.route.snapshot.params['id'];

  protected addDevForm: FormGroup = this.formBuilder.group({
    hostname: new FormControl(''),
    ip: new FormControl(''),
    is_serial: new FormControl(false),
    description: new FormControl(''),
    specification: new FormControl(''),
    idDeviceType: new FormControl(-1),
    idOs: new FormControl(-1),
  });

  ngOnInit(): void {
    if (this.idDevice) {
      this.isEditComponent = true;
      this.deviceService.getDeviceById(this.idDevice).subscribe((data) => {
        this.device = data;
        this.bindEditFormDeviceData();
      });
    }
  }

  protected onSubmit() {
    if (!this.isEditComponent) {
      this.onSubmitAddDevice();
    } else {
      this.onSubmitEditDevice();
    }
  }

  private onSubmitAddDevice(): void {
    if (confirm('Are you sure about to add a new device?') && this.isAddDeviceFormValid()) {
      let dev: Device = this.deviceService.mapFormDataToDeviceDto(this.addDevForm.value);
      this.deviceService.addDevice(dev).subscribe(() => this.router.navigate(['/home']));
    }
  }

  private onSubmitEditDevice(): void {
    if (confirm('Are you sure about to edit a this device?') && this.isAddDeviceFormValid()) {
      let dev: Device = this.deviceService.mapFormDataToDeviceDto(this.addDevForm.value);
      this.deviceService.editDevice(this.idDevice, dev).subscribe(() => this.router.navigate(['/home']));
    }
  }

  protected isAddDeviceFormValid(): boolean {
    return this.deviceService.isAddDeviceFormValid(this.addDevForm.value);
  }

  private bindEditFormDeviceData(): void {
    if (!this.device) {
      return;
    }
    this.addDevForm.controls['hostname'].setValue(this.device.hostname);
    this.addDevForm.controls['ip'].setValue(this.device.ip);
    this.addDevForm.controls['is_serial'].setValue(this.device.is_serial);
    this.addDevForm.controls['description'].setValue(this.device.description);
    this.addDevForm.controls['specification'].setValue(this.device.specification);
    this.addDevForm.controls['idDeviceType'].setValue(this.device.idDeviceType);
    this.addDevForm.controls['idOs'].setValue(this.device.idOs);
  }
}
