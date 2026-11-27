import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { AuthService } from '../../../core/services/auth';
import { LoginRequest } from '../../../core/models/auth';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {

  username = '';
  password = '';

  isLoading = signal(false);
  errorMessage = signal('');
  showPassword = signal(false);

  constructor(
    private authService: AuthService,
    private router: Router
  ) {
  }

  togglePasswordVisibility(): void {
    this.showPassword.update(visible => !visible);
  }

  login(): void {

    this.errorMessage.set('');

    if (!this.username.trim()) {

      this.errorMessage.set('Please enter your username.');        

      return;
    }

    if (!this.password) {

      this.errorMessage.set('Please enter your password.');        

      return;
    }


    const request: LoginRequest = {

      username: this.username.trim(),

      password: this.password

    };


    this.isLoading.set(true);

    this.authService.login(request).subscribe({

      next: (response) => {

        //console.log('Login successful');

        //console.log('Token expires:', response.expiresAt);

        this.isLoading.set(false);

        this.router.navigate(['/admin/projects']);

      },

      error: (error) => {

        console.error(
          'Login failed:',
          error
        );

        this.isLoading.set(false);

        if (error.status === 401) {

          this.errorMessage.set( 'Invalid username or password.');           

        } else {

          this.errorMessage.set('Unable to login. Please try again later.');            

        }

      }

    });

  }

}