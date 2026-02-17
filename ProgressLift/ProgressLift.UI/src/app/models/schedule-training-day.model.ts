import { Exercise } from "./exercise.model";

export interface ScheduleTrainingDay {
  dayName: string; 
  exercises: Exercise[];
}
