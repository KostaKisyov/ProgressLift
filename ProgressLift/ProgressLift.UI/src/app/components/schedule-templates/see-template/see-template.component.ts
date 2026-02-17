import { CommonModule } from "@angular/common";
import { Component, Inject } from "@angular/core";
import { MatButtonModule } from "@angular/material/button";
import { MatDialogRef, MAT_DIALOG_DATA } from "@angular/material/dialog";
import { Route, Router } from "@angular/router";
import { MuscleGroup, MuscleGroupLabels } from "../../../enums/muscle-group.enum";
import { DifficultyLevel, DifficultyLevelLabels } from "../../../enums/difficulty-level.enum";

@Component({
  selector: 'app-see-template',
  standalone: true,
  imports: [CommonModule, MatButtonModule],
  templateUrl: './see-template.component.html',
  styleUrls: ['./see-template.component.css']
})
export class SeeTemplateComponent {
  template: any;

  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;

  constructor(
    private dialogRef: MatDialogRef<SeeTemplateComponent>,
    @Inject(MAT_DIALOG_DATA) public data: any,
    private router: Router
  ) {
    this.template = data;
  }

  getMuscleGroupName(muscleGroupValue: MuscleGroup): string {
    return this.muscleGroupLabels[muscleGroupValue];
  }

  getDifficultyLevelName(difficultyLevelValue: DifficultyLevel): string {
    return this.difficultyLevelLabels[difficultyLevelValue];
  }

  close(): void {
    this.dialogRef.close();
  }

  useTemplate(templateId: number): void {
    this.router.navigate(['/app/schedule/from-template', templateId]);
    this.dialogRef.close();
  }
}
