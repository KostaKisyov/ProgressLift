import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Role } from "../models/role.model"; 

@Injectable({
  providedIn: 'root'
})
export class RegisterService {
  private apiUrl = 'http://localhost:5042/Users';
  private rolesApiUrl = 'http://localhost:5042/Roles';

  constructor(private http: HttpClient) { }

  registerUser(user: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, user);
  }

  getRoles(): Observable<Role[]> {
    return this.http.get<Role[]>(`${this.rolesApiUrl}/roles`);
  }

  getTrainers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/trainers`);
  }
}
