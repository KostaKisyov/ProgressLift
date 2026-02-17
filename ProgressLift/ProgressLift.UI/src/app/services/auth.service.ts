import { Injectable } from '@angular/core';
import { JwtHelperService } from '@auth0/angular-jwt';
import { Router } from '@angular/router';

@Injectable({ providedIn: 'root' })

export class AuthService {
  private jwtHelper = new JwtHelperService();

  constructor(private router: Router) { }

  getToken(): string | null {
    return localStorage.getItem('jwt');
  }

  getDecodedToken() {
    const token = this.getToken();
    if (!token) return null;
    try {
      return this.jwtHelper.decodeToken(token);
    } catch {
      return null;
    }
  }

  isAuthenticated(): boolean {
    const token = this.getToken();
    return token != null && !this.jwtHelper.isTokenExpired(token);
  }

  setToken(tokenData: any) {
    const trainerId = tokenData.trainerId || '';

    const roles: string[] = Array.isArray(tokenData.roles)
      ? tokenData.roles.map((r: any) => r.name)
      : [];

    localStorage.setItem('jwt', tokenData.access);
    localStorage.setItem('firstName', tokenData.firstName);
    localStorage.setItem('lastName', tokenData.lastName);
    localStorage.setItem('userId', trainerId);
    localStorage.setItem('roles', JSON.stringify(roles));

  }

  logout() {
    localStorage.removeItem('jwt');
    localStorage.removeItem('firstName');
    localStorage.removeItem('lastName');
    localStorage.removeItem('userId');
    localStorage.removeItem('roles');
    this.router.navigate(['/login']);
  }

  hasRole(role: string): boolean {
    const rolesString = localStorage.getItem('roles');
    if (!rolesString) return false;

    try {
      const roles: string[] = JSON.parse(rolesString);
      return roles.includes(role);
    } catch {
      return false;
    }
  }

  getRole(): string | null {
    const rolesString = localStorage.getItem('roles');
    if (!rolesString) return null;
    const roles: string[] = JSON.parse(rolesString);
    return roles.length > 0 ? roles[0] : null;
  }

  getUserIdFromToken(): number | null {
    const token = this.getToken();
    if (!token) return null;

    const decoded = this.jwtHelper.decodeToken(token);
    const id = decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'];
    const numId = Number(id);
    return numId > 0 ? numId : null;
  }
}

