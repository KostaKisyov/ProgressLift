import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ExerciseTypeService } from '../../../services/exercise-type.service';
import { AuthService } from '../../../services/auth.service';
import { MatDialogRef } from '@angular/material/dialog';
import { MatSelectModule } from '@angular/material/select';
import { MuscleGroup, MuscleGroupLabels } from '../../../enums/muscle-group.enum';
import { DifficultyLevel, DifficultyLevelLabels } from '../../../enums/difficulty-level.enum';

@Component({
  selector: 'app-create-exercise-type',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
  ],
  templateUrl: './create-exercise-type.component.html',
  styleUrls: ['./create-exercise-type.component.css']
})

export class ExerciseTypeComponent implements OnInit {
  exerciseTypeForm!: FormGroup; 
  errorMessage: string | null = null;
  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;

  muscleGroups = Object.values(MuscleGroup)
    .filter(v => typeof v === 'number') as MuscleGroup[];

  difficultyLevels = Object.values(DifficultyLevel)
    .filter(v => typeof v === 'number') as DifficultyLevel[];

  constructor(
    private fb: FormBuilder,
    private exerciseTypeService: ExerciseTypeService,
    private authService: AuthService,
    private dialogRef: MatDialogRef<ExerciseTypeComponent>,
  ) { }

  ngOnInit(): void {

    const userId = this.authService.getUserIdFromToken();

    this.exerciseTypeForm = this.fb.group({
      name: ['', Validators.required],
      description: [''],
      muscleGroup: [null as MuscleGroup | null, Validators.required],
      difficultyLevel: [null as DifficultyLevel | null, Validators.required],
      trainerId: [userId, Validators.required]
    });
  }

  onSubmit(): void {
    const exerciseType = this.exerciseTypeForm.value;
    this.exerciseTypeService.createExerciseType(exerciseType).subscribe({
  
      next: () => {
        this.errorMessage = null;
        this.exerciseTypeForm.reset();
      },
      error: () => {
        this.errorMessage = 'Failed to create exercise type.';
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
