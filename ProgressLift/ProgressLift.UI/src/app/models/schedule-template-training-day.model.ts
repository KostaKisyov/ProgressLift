import { ExerciseType } from "./exercise-type.model";

export interface ScheduleTemplateTrainingDay {
  dayName: string;
  exercisesTypes: ExerciseType[];
}
