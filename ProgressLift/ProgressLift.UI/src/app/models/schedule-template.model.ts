import { ScheduleTemplateTrainingDay } from "./schedule-template-training-day.model";

export interface ScheduleTemplate {
  id?: number;
  name: string;
  userId: number;
  scheduleTemplateTrainingDays: ScheduleTemplateTrainingDay[];
}
