import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { ExerciseTypeService } from '../../../services/exercise-type.service';
import { MuscleGroup, MuscleGroupLabels } from '../../../enums/muscle-group.enum';
import { DifficultyLevel, DifficultyLevelLabels } from '../../../enums/difficulty-level.enum';
import { ExerciseType } from '../../../models/exercise-type.model';

@Component({
  standalone: true,
  selector: 'app-delete-exercise-type-dialog',
  templateUrl: './delete-exercise-type.component.html',
  styleUrls: ['./delete-exercise-type.component.css'],
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule
  ]
})

export class DeleteExerciseTypeComponent {

  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;

  constructor(
    private exerciseTypeService: ExerciseTypeService,
    private dialogRef: MatDialogRef<DeleteExerciseTypeComponent>,
    @Inject(MAT_DIALOG_DATA) public exercise: ExerciseType
  ) { }

  onDelete(): void {
    this.exerciseTypeService.deleteExerciseType(this.exercise.id).subscribe({
      next: () => this.dialogRef.close('deleted'),
      error: () => alert('Delete failed')
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
