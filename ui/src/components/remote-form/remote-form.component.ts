import { Component, ElementRef, inject, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormControl, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RemoteProtocolService } from '../../service/remote-protocol/remote-protocol.service';
import { RemoteProtocol } from '../../interfaces/RemoteProtocol';
import { DeviceRemoteProtocolService } from '../../service/device-remote-protocol/device-remote-protocol.service';
import { ActivatedRoute } from '@angular/router';
import { DeviceRemoteProtocol } from '../../interfaces/DeviceRemoteProtocol';
import { ShortcutService } from '../../service/shortcut-service/shortcut.service';

@Component({
  selector: 'app-remote-form',
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './remote-form.component.html',
  styleUrl: './remote-form.component.css',
})
export class RemoteFormComponent implements OnInit {
  private remoteProtocolService: RemoteProtocolService = inject(RemoteProtocolService);
  private deviceRemoteProtocolService: DeviceRemoteProtocolService = inject(DeviceRemoteProtocolService);
  private shortcutService: ShortcutService = inject(ShortcutService);
  private formBuilder: FormBuilder = inject(FormBuilder);
  private route: ActivatedRoute = inject(ActivatedRoute);
  private elementRef: ElementRef = inject(ElementRef);

  protected idDevice: number = this.route.snapshot.params['id'];

  protected isEditComponent: boolean = false;
  protected remoteProtocolList: RemoteProtocol[] | undefined;
  protected deviceRemoteProtocolList: DeviceRemoteProtocol[] | undefined;

  protected remoteProtocolFormGroup: FormGroup = this.formBuilder.group({
    remoteProtocolDataList: this.formBuilder.array([]),
  });

  ngOnInit() {
    this.remoteProtocolService.getRemoteProtocols().subscribe((data) => (this.remoteProtocolList = data));
    this.deviceRemoteProtocolService.getRemoteProtocolsPerDevice(this.idDevice).subscribe((data) => {
      if (data.length > 0) {
        this.deviceRemoteProtocolList = data;
        this.isEditComponent = true;
        this.bindRemoteFormData();
      }
    });
  }

  protected addRemoteCredential(): void {
    this.getDataRemoteProtocolListFormData().push(this.generateNewRemoteProtocolData());
  }

  protected getDataRemoteProtocolListFormData(): FormArray {
    return this.remoteProtocolFormGroup.get('remoteProtocolDataList') as FormArray;
  }

  private generateNewRemoteProtocolData(): FormGroup {
    return this.formBuilder.group({
      id: new FormControl(-1),
      username: new FormControl(''),
      password: new FormControl(''),
      idRemoteProtocol: new FormControl(-1),
    });
  }

  protected deleteRemoteCredential(id: number): void {
    console.log();
    console.log(id);
    if (
      !this.isEditComponent ||
      (this.deviceRemoteProtocolList !== undefined && this.isEditComponent && id >= this.deviceRemoteProtocolList.length)
    ) {
      this.getDataRemoteProtocolListFormData().removeAt(id);
    } else {
      this.deviceRemoteProtocolService
        .deleteDeviceRemoteProtocol(<number>this.deviceRemoteProtocolList?.[id].id)
        .subscribe((data) => location.reload());
    }
  }

  protected onSubmit(): void {
    if (!this.isEditComponent && confirm('Are you sure about to add a new remote credentials?') && this.isRemoteProtocolCredentialFormValid()) {
      let data: DeviceRemoteProtocol[] = this.deviceRemoteProtocolService.mapToDeviceRemoteProtocolList(
        this.remoteProtocolFormGroup.value.remoteProtocolDataList,
      );
      this.deviceRemoteProtocolService.addRemoteProtocolsPerDevice(this.idDevice, data).subscribe((data) => location.reload());
    } else {
      let data: DeviceRemoteProtocol[] = this.deviceRemoteProtocolService.mapToDeviceRemoteProtocolList(
        this.remoteProtocolFormGroup.value.remoteProtocolDataList,
      );
      this.deviceRemoteProtocolService.updateRemoteProtocolsPerDevice(this.idDevice, data).subscribe((data) => location.reload());
    }
  }

  protected isRemoteProtocolCredentialFormValid(): boolean {
    return this.deviceRemoteProtocolService.isRemoteProtocolDataValid(this.remoteProtocolFormGroup.value.remoteProtocolDataList);
  }

  private bindRemoteFormData(): void {
    if (!this.deviceRemoteProtocolList) {
      return;
    }
    let formArray: FormArray = this.getDataRemoteProtocolListFormData();

    for (let i = 0; i < this.deviceRemoteProtocolList.length; i++) {
      formArray.push(
        this.formBuilder.group({
          id: this.deviceRemoteProtocolList[i].id,
          username: this.deviceRemoteProtocolList[i].username,
          password: this.deviceRemoteProtocolList[i].password,
          idRemoteProtocol: this.deviceRemoteProtocolList[i].idRemoteProtocol,
        }),
      );
    }
  }

  protected showPassword(idElement: string): void {
    let x = this.elementRef.nativeElement.querySelector(`#${idElement}`);
    x.type = x.type === 'password' ? 'text' : 'password';
  }

  protected downloadShortcut(id: number): void {
    let idRemoteProtocol = <number>this.deviceRemoteProtocolList?.[id].id;
    this.shortcutService.getShortcutFile(idRemoteProtocol).subscribe((data: any) => {
      const blob = new Blob([data], { type: 'text' });
      let a = document.createElement('a');
      a.href = window.URL.createObjectURL(blob);
      a.download = 'remote.txt';
      a.dispatchEvent(new MouseEvent('click'));
    });
  }
}
