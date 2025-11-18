import { TestBed } from '@angular/core/testing';

import { DeviceRemoteProtocolService } from './device-remote-protocol.service';

describe('DeviceRemoteProtocolService', () => {
  let service: DeviceRemoteProtocolService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(DeviceRemoteProtocolService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
