import { Component } from "@angular/core";
import { CommonModule } from "@angular/common";
import { ScheduleTemplateListComponent } from "../../components/schedule-templates/schedule-template-list/schedule-template-list.component";
import { ActivatedRoute } from "@angular/router";

@Component({
  selector: 'app-trainer-profile-page',
  standalone: true,
  imports:
    [
      CommonModule,
      ScheduleTemplateListComponent
    ],
  templateUrl: './trainer-profile-page.component.html',
  styleUrls: ['./trainer-profile-page.component.css']
})
export class TrainerProfilePageComponent {

  trainerId!: number;

  constructor(private route: ActivatedRoute) { }

  ngOnInit(): void {
    this.trainerId = Number(this.route.snapshot.paramMap.get('id'));
  }
}
