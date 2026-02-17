import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { Exercise } from '../../../models/exercise.model';
import { ExerciseService } from '../../../services/exercise.service';
import { UpdateExerciseDialogComponent } from '../update-exercise/update-exercise.component';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { DeleteExerciseComponent } from '../delete-exercise/delete-exercise.component';

@Component({
  selector: 'app-exercise-list',
  standalone: true,
  imports: [
    CommonModule,
    HttpClientModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule
  ],

  templateUrl: './exercise-list.component.html',
  styleUrls: ['./exercise-list.component.css']
})

export class ExerciseListComponent implements OnInit {
  exercises: Exercise[] = [];
  firstName: string | null = null;
  lastName: string | null = null;

  constructor(private exerciseService: ExerciseService, private dialog: MatDialog) { }

  currentExercise: Exercise | null = null;

  ngOnInit(): void {
    this.exerciseService.exercises$.subscribe(
      exercise => {
        this.exercises = exercise;
      });

    this.firstName = localStorage.getItem("firstName")
    this.lastName = localStorage.getItem("lastName");

    this.exerciseService.getExercises();
  }

  openEditDialog(exercise: any): void {
    this.dialog.open(UpdateExerciseDialogComponent, {
      data: exercise,
      width: '400px',
    });
  }

  openDeleteDialog(exercise: any): void {
    this.dialog.open(DeleteExerciseComponent, {
      data: exercise,
      width: '440px',
    });
  }
}
