export enum DifficultyLevel {
  Beginner = 1,
  Intermediate = 2,
  Advanced = 3
}

export const DifficultyLevelLabels: Record<DifficultyLevel, string> = {
  [DifficultyLevel.Beginner]: 'Beginner',
  [DifficultyLevel.Intermediate]: 'Intermediate',
  [DifficultyLevel.Advanced]: 'Advanced'
};
