import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { ScheduleTemplateService } from '../../../services/schedule-template.service';
import { AuthService } from '../../../services/auth.service';
import { ExerciseTypeService } from '../../../services/exercise-type.service';
import { ExerciseType } from '../../../models/exercise-type.model';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';

@Component({
  selector: 'app-create-schedule-template',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule,
    MatSelectModule,
    MatButtonModule,
    MatOptionModule 
  ],
  templateUrl: './create-schedule-template.component.html',
  styleUrls: ['./create-schedule-template.component.css']
})

export class CreateScheduleTemplateComponent implements OnInit {

  templateForm!: FormGroup;
  exerciseTypes: ExerciseType[] = [];
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private templateService: ScheduleTemplateService,
    private exerciseService: ExerciseTypeService,
    private authService: AuthService
  ) { }

  ngOnInit(): void {
    const userId = this.authService.getUserIdFromToken();

    this.templateForm = this.fb.group({
      name: ['', Validators.required],
      trainingDays: this.fb.array([])
    });

    this.exerciseService.exerciseTypes$.subscribe({
      next: (types) => {
        this.exerciseTypes = types;
      },
      error: () => {
        this.errorMessage = 'Failed to load exercise types';
      }
    });

    this.exerciseService.getExerciseTypes();
  }

  get trainingDays(): FormArray {
    return this.templateForm.get('trainingDays') as FormArray;
  }

  getExercises(dayIndex: number): FormArray {
    return this.trainingDays.at(dayIndex).get('exercises') as FormArray;
  }

  addTrainingDay(): void {
    this.trainingDays.push(
      this.fb.group({
        dayName: ['', Validators.required],
        exercises: this.fb.array([])
      })
    );
  }

  removeTrainingDay(index: number): void {
    this.trainingDays.removeAt(index);
  }

  addExercise(dayIndex: number): void {
    this.getExercises(dayIndex).push(
      this.fb.group({
        exercise: [null, Validators.required] 
      })
    );
  }

  removeExercise(dayIndex: number, exerciseIndex: number): void {
    this.getExercises(dayIndex).removeAt(exerciseIndex);
  }

  onSubmit(): void {
    if (this.templateForm.invalid) return;

    const userId = this.authService.getUserIdFromToken();

    const templateData = {
      name: this.templateForm.value.name,
      userId: userId!,
      scheduleTemplateTrainingDays: this.trainingDays.controls.map(day => ({
        dayName: day.get('dayName')?.value, 
        exercisesTypes: (day.get('exercises') as FormArray).controls.map(
          ex => ex.get('exercise')?.value
        )
      }))
    };

    this.templateService.createTemplate(templateData).subscribe({
      next: () => {
        this.templateForm.reset();
        this.trainingDays.clear();
      },
      error: () => (this.errorMessage = 'Failed to create schedule template')
    });
  }
}
