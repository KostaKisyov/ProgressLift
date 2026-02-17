import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { TrainerListComponent } from '../../components/trainers/trainer-list/trainer-list.component';

@Component({
  selector: 'app-trainers-list-page',
  standalone: true,
  imports: [CommonModule, TrainerListComponent],

  templateUrl: './trainers-list-page.component.html',
  styleUrls: ['./trainers-list-page.component.css']
})
export class TrainersListPageComponent {

  constructor(private router: Router) { }

  openTrainer(trainerId: number): void {
    this.router.navigate(['/app/trainers', trainerId]);
  }
}
