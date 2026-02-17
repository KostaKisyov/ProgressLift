import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ExerciseType } from '../models/exercise-type.model';
import { MuscleGroup } from '../enums/muscle-group.enum';
import { BehaviorSubject, tap } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})

export class ExerciseTypeService {
  private apiUrl = 'http://localhost:5042/ExerciseType';

  private exerciseTypesSubject = new BehaviorSubject<ExerciseType[]>([]);

  exerciseTypes$ = this.exerciseTypesSubject.asObservable();

  constructor(private http: HttpClient) { }

  getExerciseTypes(): void {
    this.http.get<ExerciseType[]>(this.apiUrl).pipe(
      map((exerciseTypes: any[]) => exerciseTypes.map(x => this.mapExerciseType(x)))
    ).subscribe((exerciseTypes: ExerciseType[]) => {
      this.exerciseTypesSubject.next(exerciseTypes);
    });
  }

  private mapExerciseType(x: any): ExerciseType {
    return {
      ...x,
      muscleGroup: x.muscleGroup as MuscleGroup
    };
  }

  createExerciseType(exerciseType: ExerciseType): Observable<ExerciseType> {
    return this.http.post<ExerciseType>(this.apiUrl, exerciseType).pipe(
      tap(() => {
        this.getExerciseTypes();
      })
    );
  }

  updateExerciseType(exerciseType: ExerciseType): Observable<ExerciseType> {
    return this.http.put<ExerciseType>(`${this.apiUrl}/${exerciseType.id}`, exerciseType).pipe(
      tap(() => {
        this.getExerciseTypes();
      })
    );
  }

  deleteExerciseType(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe
    (
      tap(() => {
        this.getExerciseTypes();
      })
    );
  }

  getExerciseTypeById(id: number): Observable<ExerciseType> {
    return this.http.get<ExerciseType>(`${this.apiUrl}/${id}`).pipe(
      map((x: any) => this.mapExerciseType(x))
    );
  }
}
