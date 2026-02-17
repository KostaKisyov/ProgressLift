import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormArray, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatSelectModule } from '@angular/material/select';
import { MatOptionModule } from '@angular/material/core';
import { ScheduleService } from '../../../services/schedule.service';
import { AuthService } from '../../../services/auth.service';
import { ExerciseService } from '../../../services/exercise.service';
import { Exercise } from '../../../models/exercise.model';
import { Schedule } from '../../../models/schedule.model';

@Component({
  selector: 'app-create-schedule',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatCardModule,
    MatSelectModule,
    MatOptionModule
  ],
  templateUrl: './create-schedule.component.html',
  styleUrls: ['./create-schedule.component.css']
})
export class CreateScheduleComponent implements OnInit {
  scheduleForm!: FormGroup;
  errorMessage: string | null = null;
  exercisesList: Exercise[] = [];

  constructor(
    private fb: FormBuilder,
    private scheduleService: ScheduleService,
    private exerciseService: ExerciseService,
    private authService: AuthService
  ) { }

  ngOnInit(): void {
    this.scheduleForm = this.fb.group({
      name: ['', Validators.required],
      scheduleTrainingDays: this.fb.array([])
    });
    this.exerciseService.exercises$.subscribe({
      next: (exercises) => {
        this.exercisesList = exercises;
      },
      error: () => {
        this.errorMessage = 'Failed to load exercises';
      }
    });

    this.exerciseService.getExercises();
  }
  
  get trainingDays(): FormArray {
    return this.scheduleForm.get('scheduleTrainingDays') as FormArray;
  }

  addTrainingDay(): void {
    this.trainingDays.push(this.fb.group({
      dayName: ['', Validators.required],
      exercises: this.fb.array([])
    }));
  }

  removeTrainingDay(index: number): void {
    this.trainingDays.removeAt(index);
  }

  getExercises(dayIndex: number): FormArray {
    return this.trainingDays.at(dayIndex).get('exercises') as FormArray;
  }

  addExercise(dayIndex: number): void {
    const exerciseGroup = this.fb.group({
      exerciseName: ['', Validators.required],
      sets: [1, [Validators.required, Validators.min(1)]],
      reps: [1, [Validators.required, Validators.min(1)]],
      weight: [0, [Validators.required, Validators.min(0)]]
    });
    this.getExercises(dayIndex).push(exerciseGroup);
  }

  removeExercise(dayIndex: number, exerciseIndex: number): void {
    this.getExercises(dayIndex).removeAt(exerciseIndex);
  }

  onSubmit(): void {
    if (this.scheduleForm.invalid) {
      this.errorMessage = 'Please fill all required fields';
      return;
    }

    const userId = this.authService.getUserIdFromToken();
    if (!userId) {
      this.errorMessage = 'User not authenticated';
      return;
    }

    const scheduleData: Schedule = {
      name: this.scheduleForm.value.name,
      userId: userId,
      scheduleTrainingDays: this.trainingDays.controls.map(dayGroup => ({
        dayName: dayGroup.get('dayName')?.value,
        exercises: (dayGroup.get('exercises') as FormArray).controls.map(exGroup => {
          const selectedExercise: Exercise = exGroup.get('exerciseName')?.value;
          return {
            id: selectedExercise.id,
            exerciseName: selectedExercise.exerciseName,
            sets: selectedExercise.sets,
            reps: selectedExercise.reps,
            weight: selectedExercise.weight,
            userId: userId
          };
        })
      }))
    };

    this.scheduleService.createSchedule(scheduleData).subscribe({
      next: () => {
        this.scheduleForm.reset();
        this.trainingDays.clear();
        this.errorMessage = null;
      },
      error: () => {
        this.errorMessage = 'Something went wrong while creating the schedule';
      }
    });
  }
}
