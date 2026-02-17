import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { Meal } from '../models/meal.model';

@Injectable
  ({
    providedIn: 'root'
  })
export class MealService {
  private apiUrl = 'http://localhost:5042/Meals';
  constructor(private http: HttpClient) { }
  getMeals(): Observable<Meal[]> {
    return this.http.get<Meal[]>(this.apiUrl);
  }
}


