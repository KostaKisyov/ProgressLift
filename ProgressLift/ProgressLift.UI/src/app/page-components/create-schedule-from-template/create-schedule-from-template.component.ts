import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';

import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

import { ScheduleTemplate } from '../../models/schedule-template.model';
import { ScheduleTemplateService } from '../../services/schedule-template.service';
import { ScheduleService } from '../../services/schedule.service';
import { ExerciseService } from '../../services/exercise.service';
import { AuthService } from '../../services/auth.service';
import { Exercise } from '../../models/exercise.model';
import { ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-create-schedule-from-template',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule
  ],
  templateUrl: './create-schedule-from-template.component.html',
  styleUrls: ['./create-schedule-from-template.component.css']
})
export class CreateScheduleFromTemplateComponent implements OnInit {
  scheduleForm!: FormGroup;
  template!: ScheduleTemplate;

  constructor(
    private route: ActivatedRoute,
    private fb: FormBuilder,
    private templateService: ScheduleTemplateService,
    private scheduleService: ScheduleService,
    private exerciseService: ExerciseService,
    private authService: AuthService,
  ) { }

  ngOnInit(): void {
    const templateId = Number(this.route.snapshot.paramMap.get('templateId'));
    if (!templateId) return;

    this.templateService.getTemplateById(templateId).subscribe({
      next: template => {
        this.template = template;
        this.buildForm(template);
      }
    });
  }

  get days(): FormArray {
    return this.scheduleForm.get('days') as FormArray;
  }

  exercises(dayIndex: number): FormArray {
    return this.days.at(dayIndex).get('exercises') as FormArray;
  }

  private buildForm(template: ScheduleTemplate): void {
    this.scheduleForm = this.fb.group({
      name: [template.name, Validators.required],
      days: this.fb.array(
        template.scheduleTemplateTrainingDays.map(day =>
          this.fb.group({
            dayName: [day.dayName, Validators.required],
            exercises: this.fb.array(
              day.exercisesTypes.map(ex =>
                this.fb.group({
                  exerciseName: [ex.name, Validators.required],
                  sets: [[Validators.required, Validators.min(1)]],
                  reps: [[Validators.required, Validators.min(1)]],
                  weight: [[Validators.min(0)]]
                })
              )
            )
          })
        )
      )
    });
  }

  onSubmit(): void {
    if (this.scheduleForm.invalid) return;

    const userId = this.authService.getUserIdFromToken();
    if (!userId) return;

    const raw = this.scheduleForm.value;

    const exerciseObservables: Promise<Exercise>[] = [];

    raw.days.forEach((day: any) => {
      day.exercises.forEach((ex: any) => {
        const payload: Exercise = {
          id: 0,
          exerciseName: ex.exerciseName,
          sets: ex.sets,
          reps: ex.reps,
          weight: ex.weight,
          userId
        };
        const promise = this.exerciseService.postExercise(payload).toPromise();
        exerciseObservables.push(promise as Promise<Exercise>);
      });
    });

    Promise.all(exerciseObservables).then(createdExercises => {
      let counter = 0;
      const schedulePayload = {
        name: raw.name,
        userId,
        scheduleTrainingDays: raw.days.map((day: any) => ({
          dayName: day.dayName,
          exercises: day.exercises.map((ex: any) => {
            const createdEx = createdExercises[counter];
            counter++;
            return createdEx;
          })
        }))
      };

      this.scheduleService.createSchedule(schedulePayload).subscribe({
        next: () => {
          this.scheduleForm.reset();
        },
      });
    })
  }
}
