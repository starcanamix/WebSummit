import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AddMembersComponent } from './addMembers.component';

describe('AddMembersComponent', () => {
  let component: AddMembersComponent;
  let fixture: ComponentFixture<AddMembersComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddMembersComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AddMembersComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
