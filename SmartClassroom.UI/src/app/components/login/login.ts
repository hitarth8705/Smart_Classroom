import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {
  model: any = { role: 'Student' };
  registerMode = false;
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) {
    this.authService.currentUser$.subscribe(user => {
      if (user) this.router.navigateByUrl('/dashboard');
    });
  }

  login() {
    this.errorMessage = '';
    this.authService.login(this.model).subscribe({
      next: () => this.router.navigateByUrl('/dashboard'),
      error: error => {
        console.log(error);
        this.errorMessage = error.error || 'Login failed. Please check your credentials.';
      }
    });
  }

  register() {
    this.errorMessage = '';
    this.authService.register(this.model).subscribe({
      next: () => this.router.navigateByUrl('/dashboard'),
      error: error => {
        console.log(error);
        this.errorMessage = error.error || 'Registration failed. Please try again.';
      }
    });
  }

  toggleRegisterMode() {
    this.registerMode = !this.registerMode;
    this.model = { role: 'Student' };
    this.errorMessage = '';
  }
}
