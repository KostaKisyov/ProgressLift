import { ScheduleTrainingDay } from "./schedule-training-day.model";

export interface Schedule {
  id?: number;
  name: string;
  userId: number;
  scheduleTrainingDays: ScheduleTrainingDay[];
}
