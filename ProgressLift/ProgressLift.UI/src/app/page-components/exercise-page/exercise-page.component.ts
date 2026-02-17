import { Component } from "@angular/core";
import { CreateExerciseComponent } from "../../components/exercises/create-exercise/create-exercise.component";
import { ExerciseListComponent } from "../../components/exercises/exercise-list/exercise-list.component";
import { CommonModule } from "@angular/common";
import { MatDialog } from "@angular/material/dialog";

@Component({
  selector: 'app-exercise-page',
  standalone: true,
  imports:
    [
      CommonModule,
      ExerciseListComponent
    ],
  templateUrl: './exercise-page.component.html',
  styleUrls: ['./exercise-page.component.css']
})

export class ExercisePageComponent {

  constructor(private dialog: MatDialog) { }
  openDialog() {
    this.dialog.open(CreateExerciseComponent, {
      width: '400px',
    }
    );
  }
}
