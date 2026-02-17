import { MuscleGroup } from '../enums/muscle-group.enum';
import { DifficultyLevel } from '../enums/difficulty-level.enum';

export interface ExerciseType {
  id: number;
  name: string;
  description: string;
  muscleGroup: MuscleGroup;
  difficultyLevel: DifficultyLevel;
  trainerId: number;
}
