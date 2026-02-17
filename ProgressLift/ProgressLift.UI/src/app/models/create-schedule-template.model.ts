import { ScheduleTemplateTrainingDay } from "./schedule-template-training-day.model";

export interface CreateScheduleTemplate {
  id: number;
  name: string;
  userId: number;
  scheduleTemplateTrainingDays: ScheduleTemplateTrainingDay[];
}
