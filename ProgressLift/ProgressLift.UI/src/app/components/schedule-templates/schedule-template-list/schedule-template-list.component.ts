import { CommonModule } from "@angular/common";
import { HttpClientModule } from "@angular/common/http";
import { Component } from "@angular/core";
import { MatButtonModule } from "@angular/material/button";
import { MatCardModule } from "@angular/material/card";
import { MatDialog, MatDialogModule } from "@angular/material/dialog";
import { MatFormFieldModule } from "@angular/material/form-field";
import { MatIconModule } from "@angular/material/icon";
import { MatInputModule } from "@angular/material/input";
import { ScheduleTemplateService } from "../../../services/schedule-template.service";
import { OnInit } from "@angular/core";
import { Input } from "@angular/core";
import { CreateScheduleTemplate } from "../../../models/create-schedule-template.model";
import { SeeTemplateComponent } from "../see-template/see-template.component";
import { MuscleGroup, MuscleGroupLabels } from "../../../enums/muscle-group.enum";
import { DifficultyLevelLabels , DifficultyLevel } from "../../../enums/difficulty-level.enum";

@Component({
  selector: 'app-schedule-template-list',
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
  templateUrl: './schedule-template-list.component.html',
  styleUrls: ['./schedule-template-list.component.css']
})

export class ScheduleTemplateListComponent implements OnInit {

  @Input() trainerId!: number;
  scheduleTemplates: CreateScheduleTemplate[] = [];
  muscleGroupLabels = MuscleGroupLabels;
  difficultyLevelLabels = DifficultyLevelLabels;

  constructor(private scheduleTemplateService: ScheduleTemplateService, private dialog: MatDialog,) { }

  ngOnInit(): void {
    this.scheduleTemplateService
      .getAllTemplatesByUserId(this.trainerId)
      .subscribe(templates => {
        this.scheduleTemplates = templates;
      });
  }

  getTargetMuscleGroups(template: any): string {
    const muscleGroups = new Set<string>();

    template.scheduleTemplateTrainingDays.forEach((day: any) => {
      day.exercisesTypes.forEach((exercise: any) => {
        muscleGroups.add(this.muscleGroupLabels[exercise.muscleGroup as MuscleGroup]);
      });
    });

    return Array.from(muscleGroups).join(', ');
  }

  getDifficultyLevel(template: any): string {
    let total = 0;
    let count = 0;

    template.scheduleTemplateTrainingDays.forEach((day: any) => {
      day.exercisesTypes.forEach((exercise: any) => {
        const num = exercise.difficultyLevel as DifficultyLevel;
        if (num) {
          total += num;
          count++;
        }
      });
    });

    if (count === 0) return DifficultyLevelLabels[DifficultyLevel.Beginner];

    const average = total / count;

    const rounded = Math.round(average) as DifficultyLevel;

    return DifficultyLevelLabels[rounded];
  }


  openSeeTemplateDialog(template: any): void {
    this.dialog.open(SeeTemplateComponent, {
      width: '1000px',        
      maxWidth: '90vw',     
      height: 'auto',
      maxHeight: '80vh',     
      panelClass: 'custom-dialog-container',
      data: template,
    });
  }

  sortColumn: string = '';
  sortDirection: 'asc' | 'desc' = 'asc';

  sortData(column: string, direction: 'asc' | 'desc'): void {
    this.sortColumn = column;
    this.sortDirection = direction;

    this.scheduleTemplates.sort((a, b) => {

      let aValue: any;

      let bValue: any;

      switch (column) {
        case 'name':
          aValue = a.name.toLowerCase();
          bValue = b.name.toLowerCase();
          break;
        case 'difficultyLevel':
          aValue = this.getDifficultyLevel(a);
          bValue = this.getDifficultyLevel(b);
          break;
          default:
          return 0;
      }

      if (aValue < bValue) return direction === 'asc' ? -1 : 1;
      if (aValue > bValue) return direction === 'asc' ? 1 : -1;
      return 0;
    }
    );
  }
}
