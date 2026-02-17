import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { ExerciseType } from '../../../models/exercise-type.model';
import { ExerciseTypeService } from '../../../services/exercise-type.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { UpdateExerciseTypeDialogComponent } from '../update-exercise-type/update-exercise-type.component';
import { MatIconModule } from '@angular/material/icon';
import { DeleteExerciseTypeComponent } from '../delete-exercise-type/delete-exercise-type.component';
import { MuscleGroup, MuscleGroupLabels } from '../../../enums/muscle-group.enum';
import { DifficultyLevelLabels } from '../../../enums/difficulty-level.enum';
import { MatTableModule } from '@angular/material/table';
import { MatSortModule } from '@angular/material/sort';


@Component({
  selector: 'app-exercise-type-list',
  standalone: true,
  imports: [
    CommonModule,
    HttpClientModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSortModule,
  ],
  templateUrl: './exercise-type-list.component.html',
  styleUrls: ['./exercise-type-list.component.css']
})

export class ExerciseTypeListComponent implements OnInit {
  exerciseTypes: ExerciseType[] = [];
  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;
  firstName: string | null = null;
  lastName: string | null = null;

  constructor(
    private exerciseTypeService: ExerciseTypeService,
    private dialog: MatDialog,
  ) { }

  ngOnInit(): void {
    this.exerciseTypeService.exerciseTypes$.subscribe(
      exerciseType => {
        this.exerciseTypes = exerciseType;
      });

    this.firstName = localStorage.getItem("firstName");
    this.lastName = localStorage.getItem("lastName");

    this.exerciseTypeService.getExerciseTypes();
  }

  openDeleteDialog(type: any): void {
    this.dialog.open(DeleteExerciseTypeComponent, {
      width: '440px',
      data: type,
    });
  }

  openEditDialog(type: any): void {
    this.dialog.open(UpdateExerciseTypeDialogComponent, {
      width: '400px',
      data: type,
    });
  }

  sortColumn: string = '';
  sortDirection: 'asc' | 'desc' = 'asc';

  sortData(column: string, direction: 'asc' | 'desc'): void {
    this.sortColumn = column;
    this.sortDirection = direction;

    this.exerciseTypes.sort((a, b) => {
      let aValue: any;
      let bValue: any;

      switch (column) {
        case 'muscleGroup':
          aValue = this.muscleGroupLabels[a.muscleGroup];
          bValue = this.muscleGroupLabels[b.muscleGroup];
          break;
        case 'difficultyLevel':
          aValue = this.difficultyLevelLabels[a.difficultyLevel];
          bValue = this.difficultyLevelLabels[b.difficultyLevel];
          break;
        default:
          aValue = (a as any)[column];
          bValue = (b as any)[column];
      }

      if (aValue < bValue) return direction === 'asc' ? -1 : 1;
      if (aValue > bValue) return direction === 'asc' ? 1 : -1;
      return 0;
    });
  }

}
