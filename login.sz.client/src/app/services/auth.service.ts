import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { ConfigService } from './config.service';
import { ToastrService } from 'ngx-toastr';
import { RegisterModel } from '../models/register.model';

export interface LoginModel {
  email: string;
  password: string;
}

export interface UserDto {
  displayName: string;
  email: string;
  token: string;
  requiresVerification: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private baseUrl: string;

  constructor(
    private http: HttpClient,
    private config: ConfigService,
    private toastr: ToastrService
  ) {
    this.baseUrl = this.config.getApiUrl();
  }

  register(registerModel: RegisterModel): Observable<UserDto> {
    return this.http.post<UserDto>(`${this.baseUrl}/accounts/register`, registerModel)
      .pipe(
        tap({
          next: () => {
            this.toastr.success('Registration successful!');
          },
          error: (error) => {
            if (error.status === 400) {
              this.toastr.error(error.error || 'Registration failed');
            } else {
              this.toastr.error('An error occurred during registration', 'Error');
            }
          }
        })
      );
  }

  login(loginModel: LoginModel): Observable<UserDto> {
    return this.http.post<UserDto>(`${this.baseUrl}/accounts/login`, loginModel)
      .pipe(
        tap({
          next: (response) => {
            if (!response.requiresVerification) {
              this.toastr.success('Welcome back!', 'Login Successful');
            } else {
              this.toastr.warning('Please verify your email address', 'Verification Required');
            }
          },
          error: (error) => {
            if (error.status === 401) {
              this.toastr.error('Invalid email or password', 'Login Failed');
            } else {
              this.toastr.error('An error occurred during login', 'Error');
            }
          }
        })
      );
  }
}
