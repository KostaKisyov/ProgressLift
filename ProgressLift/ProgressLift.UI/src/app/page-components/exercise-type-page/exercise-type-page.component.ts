import { Component } from "@angular/core";
import { ExerciseTypeListComponent } from "../../components/exercise-types/exercise-type-list/exercise-type-list.component";
import { CommonModule } from "@angular/common";
import { MatDialog } from "@angular/material/dialog";
import { ExerciseTypeComponent } from "../../components/exercise-types/create-exercise-type/create-exercise-type.component";

@Component({
  selector: 'app-exercise-type-page',
  standalone: true,
  imports: [
    ExerciseTypeListComponent,
    CommonModule
  ],
  templateUrl: './exercise-type-page.component.html',
  styleUrls: ['./exercise-type-page.component.css']
})

export class ExerciseTypePageComponent {
  constructor(private dialog: MatDialog) { }

  openDialog() {
    this.dialog.open(ExerciseTypeComponent, {
      width: '400px',
      disableClose: false
    }
    );
  }
}
