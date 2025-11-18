import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RemoteFormComponent } from './remote-form.component';

describe('RemoteFormComponent', () => {
  let component: RemoteFormComponent;
  let fixture: ComponentFixture<RemoteFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RemoteFormComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(RemoteFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
