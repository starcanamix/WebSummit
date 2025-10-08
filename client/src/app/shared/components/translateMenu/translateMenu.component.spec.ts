import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TranslateMenuComponent } from './translateMenu.component';

describe('TranslateMenuComponent', () => {
  let component: TranslateMenuComponent;
  let fixture: ComponentFixture<TranslateMenuComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TranslateMenuComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TranslateMenuComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
