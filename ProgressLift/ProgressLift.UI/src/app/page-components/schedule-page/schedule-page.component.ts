import { Component } from "@angular/core";
import { CreateScheduleComponent } from "../../components/schedule/create-schedule/create-schedule.component";

@Component({
  selector: 'app-schedule-page',
  standalone: true,
  imports:
    [
      CreateScheduleComponent,
  ],
  templateUrl: './schedule-page.component.html',
  styleUrls: ['./schedule-page.component.css']

})
export class SchedulePageComponent { }
