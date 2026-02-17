import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Meal } from '../../../models/meal.model';
import { MealService } from '../../../services/meal.service';

@Component({
  selector: 'app-meal',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './meal-list.component.html',
  styleUrls: ['./meal-list.component.css']
})

export class MealComponent implements OnInit {
  meals: Meal[] = [];
  firstName: string | null = null;
  lastName: string | null = null;
  constructor(private mealService: MealService) { }

  ngOnInit(): void {
    this.loadMeals();
    this.firstName = localStorage.getItem("firstName");
    this.lastName = localStorage.getItem("lastName");
  }

  loadMeals(): void {
    this.mealService.getMeals().subscribe({
      next: (data) => {
        this.meals = data;
      },
    });
  }
}

