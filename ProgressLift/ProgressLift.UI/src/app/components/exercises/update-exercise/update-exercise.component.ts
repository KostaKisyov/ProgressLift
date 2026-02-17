import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { ExerciseService } from '../../../services/exercise.service';

@Component({
  standalone: true,
  selector: 'app-update-exercise-dialog',
  templateUrl: './update-exercise.component.html',
  styleUrl: './update-exercise.component.css',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ]
})

export class UpdateExerciseDialogComponent implements OnInit {

  exerciseForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private exerciseService: ExerciseService,
    private dialogRef: MatDialogRef<UpdateExerciseDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public exercise: any
  ) { }

  ngOnInit(): void {
    this.exerciseForm = this.fb.group({
      id: [this.exercise.id, Validators.required],
      exerciseName: [this.exercise.exerciseName, Validators.required],
      sets: [this.exercise.sets, [Validators.required, Validators.min(1)]],
      reps: [this.exercise.reps, [Validators.required, Validators.min(1)]],
      weight: [this.exercise.weight, [Validators.required, Validators.min(0)]]
    });
  }

  onSubmit(): void {
    if (this.exerciseForm.invalid) {
      return;
    }

    this.exerciseService.updateExercise(this.exerciseForm.value).subscribe({
      next: () => this.dialogRef.close('updated'),
      error: () => alert('Update failed')
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
