import { Component, ElementRef, inject, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormControl, FormGroup, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ApplicationTypeService } from '../../service/application-type-service/application-type.service';
import { ApplicationType } from '../../interfaces/ApplicationType';
import { ActivatedRoute } from '@angular/router';
import { DeviceApplicationService } from '../../service/device-application/device-application.service';
import { DeviceApplication } from '../../interfaces/DeviceApplication';

@Component({
  selector: 'app-application-form',
  imports: [FormsModule, ReactiveFormsModule],
  templateUrl: './application-form.component.html',
  styleUrl: './application-form.component.css',
})
export class ApplicationFormComponent implements OnInit {
  private applicationTypeService: ApplicationTypeService = inject(ApplicationTypeService);
  private route: ActivatedRoute = inject(ActivatedRoute);
  private formBuilder: FormBuilder = inject(FormBuilder);
  private elementRef: ElementRef = inject(ElementRef);
  private deviceApplicationService: DeviceApplicationService = inject(DeviceApplicationService);
  private isEditComponent: boolean = false;

  protected idDevice: number = this.route.snapshot.params['id'];
  protected applicationTypeList: ApplicationType[] | undefined;
  protected applicationList: DeviceApplication[] | undefined;

  protected applicationsFormGroup: FormGroup = this.formBuilder.group({
    applicationsDataList: this.formBuilder.array([]),
  });

  ngOnInit() {
    this.applicationTypeService.getApplicationTypes().subscribe((data) => (this.applicationTypeList = data));
    this.deviceApplicationService.getAllApplicationsByDeviceId(this.idDevice).subscribe((data) => {
      if (data.length > 0) {
        this.applicationList = data;
        this.isEditComponent = true;
        this.bindApplicationFormData();
      }
    });
  }

  private generateNewApplicationFormData(): FormGroup {
    return this.formBuilder.group({
      id: new FormControl(-1),
      idApplicationType: new FormControl(-1),
      name: new FormControl(''),
      url: new FormControl(''),
      username: new FormControl(''),
      password: new FormControl(''),
    });
  }

  protected getApplicationListFormData(): FormArray {
    return this.applicationsFormGroup.get('applicationsDataList') as FormArray;
  }

  protected addApplicationCredential(): void {
    this.getApplicationListFormData().push(this.generateNewApplicationFormData());
  }

  protected deleteApplicaitonCredential(id: number): void {
    if (!this.isEditComponent || (this.isEditComponent && this.applicationList && id >= this.applicationList.length)) {
      this.getApplicationListFormData().removeAt(id);
    } else {
      this.deviceApplicationService.deleteApplication(<number>this.applicationList?.[id].id).subscribe((data) => location.reload());
    }
  }

  protected onSubmit(): void {
    if (!this.isEditComponent && this.isApplicationsCredentialFormValid() && confirm('Are you sure you want to add applications?')) {
      this.deviceApplicationService
        .addApplicationsByDeviceId(
          this.idDevice,
          this.deviceApplicationService.mapToDeviceApplicationList(this.applicationsFormGroup.value.applicationsDataList),
        )
        .subscribe((data) => location.reload());
    } else if (this.isEditComponent && this.isApplicationsCredentialFormValid()) {
      this.deviceApplicationService
        .updateApplicationsByDeviceId(
          this.idDevice,
          this.deviceApplicationService.mapToDeviceApplicationList(this.applicationsFormGroup.value.applicationsDataList),
        )
        .subscribe((data) => location.reload());
    }
  }

  protected isApplicationsCredentialFormValid(): boolean {
    return this.deviceApplicationService.isDeviceApplicationValid(this.applicationsFormGroup.value.applicationsDataList);
  }

  private bindApplicationFormData(): void {
    if (!this.applicationList) {
      return;
    }
    let formArray: FormArray = this.getApplicationListFormData();

    for (let i = 0; i < this.applicationList.length; i++) {
      formArray.push(
        this.formBuilder.group({
          id: this.applicationList[i].id,
          url: this.applicationList[i].url,
          name: this.applicationList[i].name,
          idApplicationType: this.applicationList[i].idApplicationType,
          username: this.applicationList[i].username,
          password: this.applicationList[i].password,
        }),
      );
    }
  }

  protected showPassword(idElement: string): void {
    let x = this.elementRef.nativeElement.querySelector(`#${idElement}`);
    x.type = x.type === 'password' ? 'text' : 'password';
  }
}
