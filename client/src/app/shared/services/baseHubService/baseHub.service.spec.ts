import { TestBed } from '@angular/core/testing';

import { BaseHubService } from './basHub.service';

describe('ConnectHubService', () => {
  let service: BaseHubService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(BaseHubService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
