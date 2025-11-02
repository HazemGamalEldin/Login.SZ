import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService, LoginModel } from '../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loginModel: LoginModel = {
    email: '',
    password: ''
  };
  errorMessage: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  onSubmit() {
    this.errorMessage = '';
    this.authService.login(this.loginModel).subscribe({
      next: (response) => {
        if (response.requiresVerification) {
   return;
      }
        localStorage.setItem('token', response.token);
        this.router.navigate(['/']);
      },
      error: (error) => {
        console.error('Login error', error);
 this.errorMessage = error.error || 'An error occurred during login';
      }
    });
  }
}
