import { TestBed } from '@angular/core/testing';

import { LectureFeedbackService } from './lectureFeedback.service';

describe('LectureFeedbackService', () => {
  let service: LectureFeedbackService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LectureFeedbackService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
