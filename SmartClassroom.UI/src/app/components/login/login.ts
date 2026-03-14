import { Component, signal } from '@angular/core';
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
  registerMode = signal<boolean>(false);
  errorMessage = signal<string>('');

  constructor(private authService: AuthService, private router: Router) {
    this.authService.currentUser$.subscribe(user => {
      if (user) this.router.navigateByUrl('/dashboard');
    });
  }

  login() {
    this.errorMessage.set('');
    this.authService.login(this.model).subscribe({
      next: () => this.router.navigateByUrl('/dashboard'),
      error: error => {
        console.log(error);
        this.errorMessage.set(error.error || 'Login failed. Please check your credentials.');
      }
    });
  }

  register() {
    this.errorMessage.set('');
    this.authService.register(this.model).subscribe({
      next: () => this.router.navigateByUrl('/dashboard'),
      error: error => {
        console.log(error);
        this.errorMessage.set(error.error || 'Registration failed. Please try again.');
      }
    });
  }

  toggleRegisterMode() {
    this.registerMode.set(!this.registerMode());
    this.model = { role: 'Student' };
    this.errorMessage.set('');
  }
}
