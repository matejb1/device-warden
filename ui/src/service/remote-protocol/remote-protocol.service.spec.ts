import { TestBed } from '@angular/core/testing';

import { RemoteProtocolService } from './remote-protocol.service';

describe('RemoteProtocolService', () => {
  let service: RemoteProtocolService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(RemoteProtocolService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
