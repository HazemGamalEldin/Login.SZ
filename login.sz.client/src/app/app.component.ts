import { Component, OnInit } from '@angular/core';
import { AuthService, LoginModel } from './services/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  loginModel: LoginModel = {
    email: '',
    password: ''
  };
  errorMessage: string = '';

  constructor(private authService: AuthService) {}

  ngOnInit() {}

  onSubmit() {
    this.errorMessage = '';
    this.authService.login(this.loginModel).subscribe({
      next: (response) => {
        if (response.requiresVerification) {
          return;
        }
        localStorage.setItem('token', response.token);
      },
      error: (error) => {
        console.error('Login error', error);
      }
    });
  }

  title = 'login.sz.client';
}
