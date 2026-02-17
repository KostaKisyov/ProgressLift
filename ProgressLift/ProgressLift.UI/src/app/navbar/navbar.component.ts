import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})

export class NavbarComponent {
    isLoggedIn = false;
  role: string | null = null;

  constructor(private authService: AuthService) { }

  ngOnInit() {
    this.loadUser();
  }

  loadUser() {
    this.isLoggedIn = this.authService.isAuthenticated();
    this.role = this.authService.getRole();
  }

  logout() {
    this.authService.logout();
    this.loadUser(); 
  }
}

