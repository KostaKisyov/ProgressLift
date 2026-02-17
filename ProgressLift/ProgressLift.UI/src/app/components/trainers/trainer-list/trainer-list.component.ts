import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { RegisterService } from '../../../services/register.service';

@Component({
  selector: 'app-trainer-list',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule
  ],

  templateUrl: './trainer-list.component.html',
  styleUrls: ['./trainer-list.component.css']
})
export class TrainerListComponent implements OnInit {

  trainers: any[] = [];

  @Output() trainerSelected = new EventEmitter<number>();

  constructor(private registerService: RegisterService) { }

  ngOnInit(): void {
    this.registerService.getTrainers().subscribe(trainers => {
      this.trainers = trainers;
    });
  }

  selectTrainer(id: number): void {
    this.trainerSelected.emit(id);
  }
}
