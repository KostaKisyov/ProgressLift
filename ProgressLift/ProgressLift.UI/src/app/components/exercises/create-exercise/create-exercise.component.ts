import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../services/auth.service';
import { ExerciseService } from '../../../services/exercise.service';
import { MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-create-exercise',
  standalone: true,
  imports: [
    CommonModule,
    HttpClientModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './create-exercise.component.html',
  styleUrls: ['./create-exercise.component.css']
})
export class CreateExerciseComponent implements OnInit {
  exerciseForm!: FormGroup;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private exerciseService: ExerciseService,
    private dialogRef: MatDialogRef<CreateExerciseComponent>,
  ) { }

  ngOnInit(): void {
    const userId = this.authService.getUserIdFromToken();
    this.exerciseForm = this.fb.group({
      exerciseName: ['', Validators.required],
      sets: ['', [Validators.required, Validators.min(1)]],
      reps: ['', [Validators.required, Validators.min(1)]],
      weight: ['', [Validators.required, Validators.min(0)]],
      userId: [userId, Validators.required]

    });
  }

  onSubmit(): void {
    const exercise = this.exerciseForm.value;

    this.exerciseService.postExercise(exercise).subscribe({
      next: () => {
        this.errorMessage = null;
        this.exerciseForm.reset();
      },
      error: () => {
        this.errorMessage = 'Failed to create exercise.';
      }
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
