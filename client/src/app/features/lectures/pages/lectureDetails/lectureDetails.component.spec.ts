import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LectureDetailsComponent } from './lectureDetails.component';

describe('LectureDetailsComponent', () => {
  let component: LectureDetailsComponent;
  let fixture: ComponentFixture<LectureDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LectureDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LectureDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
