import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, first } from 'rxjs/operators';
import { Token } from '../models/token.model';

@Injectable({
  providedIn: 'root'
})

export class TokenService {
  private apiUrl = 'http://localhost:5042/tokens';

  constructor(private http: HttpClient) { }
  getToken(email: string, password: string): Observable<Token> {
    const loginData = {
      email: email.trim().toLowerCase(),
      password: password.trim(),
    };

    return this.http.post<Token>(this.apiUrl, loginData)
      .pipe(
        catchError(this.handleError)
      );
  }

  private handleError(error: any) {
    return throwError(() => new Error('Something bad happened; please try again later.'));
  }
}
