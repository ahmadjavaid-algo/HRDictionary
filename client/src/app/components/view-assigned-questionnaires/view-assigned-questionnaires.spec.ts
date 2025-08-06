import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewAssignedQuestionnaires } from './view-assigned-questionnaires';

describe('ViewAssignedQuestionnaires', () => {
  let component: ViewAssignedQuestionnaires;
  let fixture: ComponentFixture<ViewAssignedQuestionnaires>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewAssignedQuestionnaires]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewAssignedQuestionnaires);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
