import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { ExerciseService } from '../../../services/exercise.service';

@Component({
  standalone: true,
  selector: 'app-delete-exercise-dialog',
  templateUrl: './delete-exercise.component.html',
  styleUrl: './delete-exercise.component.css',
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule
  ]
})

export class DeleteExerciseComponent {

  constructor(
    private exerciseService: ExerciseService,
    private dialogRef: MatDialogRef<DeleteExerciseComponent>,
    @Inject(MAT_DIALOG_DATA) public exercise: any
  ) { }

  onDelete(): void {
    this.exerciseService.deleteExercise(this.exercise.id).subscribe({
      next: () => this.dialogRef.close('deleted'),
      error: () => alert('Delete failed')
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
