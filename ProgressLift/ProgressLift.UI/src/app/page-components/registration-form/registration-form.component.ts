import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { OnInit } from '@angular/core';
import { User } from '../../models/user.model';
import { RegisterService } from '../../services/register.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatButtonModule, MatInputModule, MatFormFieldModule, MatSelectModule],
  templateUrl: './registration-form.component.html',
  styleUrls: ['./registration-form.component.css']
})

export class RegisterComponent implements OnInit {
  errorMessage: string = '';
  private formBuilder = inject(FormBuilder);
  private registerService = inject(RegisterService);

  constructor(
    private router: Router,
  ) { };

  roles: { id: number, name: string }[] = [];

  registerForm = this.formBuilder.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
    firstName: [''],
    lastName: [''],
    roles: [[], Validators.required]
  });

  ngOnInit() {
    this.loadRoles();
  }

  loadRoles() {
    this.registerService.getRoles().subscribe({
      next: (data) => {
        this.roles = data;
      }
    });
  }

  goToLogin() {
    this.router.navigate(['/login']);
  }

  onSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }
    const userData:
      User =
    {
      email: this.registerForm.value.email!,
      password: this.registerForm.value.password!,
      firstName: this.registerForm.value.firstName || '',
      lastName: this.registerForm.value.lastName || '',
      roles: this.registerForm.value.roles || [] 
    }

    this.registerService.registerUser(userData).subscribe({
      next: (response) => {
        this.errorMessage = '';
        this.registerForm.reset();
      },
      error: (error) => {
        const backendMessage = error.error?.message || 'Unknown error';

        if (error.status === 400) {
          this.errorMessage = 'Registration failed: ' + backendMessage;
        }
        else if (error.status === 401) {
          this.errorMessage = 'Unauthorized: ' + backendMessage;
        }
        else if (error.status === 500) {
          this.errorMessage = 'Server error: ' + backendMessage;
        }
        else {
          this.errorMessage = 'An unexpected error occurred: ' + backendMessage;
        }
      }
    });
  }
};



