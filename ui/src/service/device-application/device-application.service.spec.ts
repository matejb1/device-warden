import { TestBed } from '@angular/core/testing';

import { DeviceApplicationService } from './device-application.service';

describe('DeviceApplicationService', () => {
  let service: DeviceApplicationService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DeviceApplicationService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
