import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { CommonModule } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { ExerciseTypeService } from '../../../services/exercise-type.service';
import { MuscleGroup, MuscleGroupLabels } from '../../../enums/muscle-group.enum';
import { DifficultyLevel, DifficultyLevelLabels } from '../../../enums/difficulty-level.enum';
import { MatSelectModule } from '@angular/material/select';

@Component({
  standalone: true,
  selector: 'app-update-exercise-type-dialog',
  templateUrl: './update-exercise-type.component.html',
  styleUrls: ['./update-exercise-type.component.css'],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatSelectModule,
  ]
})

export class UpdateExerciseTypeDialogComponent implements OnInit {

  exerciseForm!: FormGroup;
  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;
  muscleGroupKeys: MuscleGroup[] = [];
  difficultyLevelKeys: DifficultyLevel[] = [];

  constructor(
    private fb: FormBuilder,
    private exerciseTypeService: ExerciseTypeService,
    private dialogRef: MatDialogRef<UpdateExerciseTypeDialogComponent>,
    @Inject(MAT_DIALOG_DATA) public exercise: any
  ) { }

  ngOnInit(): void {
    this.muscleGroupKeys = Object.values(MuscleGroup)
      .filter(v => typeof v === 'number') as MuscleGroup[];

    this.difficultyLevelKeys = Object.values(DifficultyLevel)
      .filter(v => typeof v === 'number') as DifficultyLevel[];


    this.exerciseForm = this.fb.group({
      id: [this.exercise.id, Validators.required],
      name: [this.exercise.name, Validators.required],
      description: [this.exercise.description],
      muscleGroup: [this.exercise.muscleGroup],
      difficultyLevel: [this.exercise.difficultyLevel],
      trainerId: [this.exercise.trainerId],
    });
  }

  onSubmit(): void {
    if (this.exerciseForm.invalid) {
      return;
    }

    this.exerciseTypeService.updateExerciseType(this.exerciseForm.value).subscribe({
      next: () => this.dialogRef.close('updated'),
      error: () => alert('Update failed')
    });
  }

  onCancel(): void {
    this.dialogRef.close();
  }
}
