import { Component } from "@angular/core";
import { CreateScheduleTemplateComponent } from "../../components/schedule-templates/create-schedule-template/create-schedule-template.component";

@Component({
  selector: 'app-schedule-template',
  standalone: true,
  imports: [
    CreateScheduleTemplateComponent
  ],
  templateUrl: './schedule-template.component.html',
  styleUrls: ['./schedule-template.component.css']
})

export class ScheduleTemplateComponent { }
