import { Component, OnInit } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})

export class HomeComponent implements OnInit{

  isTrainer = false;
  isTrainee = false;

  constructor(public authService: AuthService, public router: Router) { }

  ngOnInit(): void {
    this.isTrainer = this.authService.hasRole('Trainer');
    this.isTrainee = this.authService.hasRole('Trainee');
  }

  goTo(route: string) {
    this.router.navigate([route]);
  }
}

