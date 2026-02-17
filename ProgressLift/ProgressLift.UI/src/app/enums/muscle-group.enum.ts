export enum MuscleGroup {
  Chest = 1,
  Back = 2,
  Legs = 3,
  Shoulders = 4,
  Biceps = 5,
  Triceps = 6,
  Abs = 7,
  Cardio = 8
}

export const MuscleGroupLabels: Record<MuscleGroup, string> = {
  [MuscleGroup.Chest]: 'Chest',
  [MuscleGroup.Back]: 'Back',
  [MuscleGroup.Legs]: 'Legs',
  [MuscleGroup.Shoulders]: 'Shoulders',
  [MuscleGroup.Biceps]: 'Biceps',
  [MuscleGroup.Triceps]: 'Triceps',
  [MuscleGroup.Abs]: 'Abs',
  [MuscleGroup.Cardio]: 'Cardio'
};
