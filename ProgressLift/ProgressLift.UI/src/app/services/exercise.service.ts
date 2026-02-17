import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, pipe, throwError } from 'rxjs';
import { Exercise } from '../models/exercise.model';
import { BehaviorSubject, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ExerciseService {
  private apiUrl = 'http://localhost:5042/Exercise';

  private exercisesSubject = new BehaviorSubject<Exercise[]>([]);

  exercises$ = this.exercisesSubject.asObservable();

  constructor(private http: HttpClient) { }

  getExercises(): void {
    this.http.get<Exercise[]>(this.apiUrl)
      .subscribe(exercises => this.exercisesSubject.next(exercises));
  }

  postExercise(exercise: Exercise): Observable<Exercise> {
    return this.http.post<Exercise>(this.apiUrl, exercise).pipe(
      tap(() => {
        this.getExercises();
      })
    );
  }

  updateExercise(exercise: Exercise): Observable<Exercise> {
    return this.http.put<Exercise>(`${this.apiUrl}/${exercise.id}`, exercise).pipe(
      tap(() => {
        this.getExercises();
      }
    ));
  }

  deleteExercise(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => {
        this.getExercises();
      })
    );
  }
}
