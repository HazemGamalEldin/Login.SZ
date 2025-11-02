import { Component, OnInit } from '@angular/core';
import { AuthService, LoginModel } from './services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  template: '<router-outlet></router-outlet>'
})
export class AppComponent implements OnInit {
  loginModel: LoginModel = {
    email: '',
    password: ''
  };
  errorMessage: string = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {}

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
      }
    });
  }

  title = 'login.sz.client';
}
