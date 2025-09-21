import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../auth.service';
import { LoginRequest, ApiErrorResponse } from '../auth.models';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent {
  loginForm: FormGroup;
  isLoading = false;
  showPassword = false;
  submitAttempted = false;

  apiError: string = '';
  registrationMessage: string = '';

  constructor(private fb: FormBuilder, private router: Router, private route: ActivatedRoute, private authService: AuthService) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, this.passwordValidator]]
    });
  }

  // Custom password validator
  passwordValidator(control: any) {
    const value = control.value;
    if (!value) return null;

    const hasUpperCase = /[A-Z]+/.test(value);
    const hasLowerCase = /[a-z]+/.test(value);
    const hasNumeric = /[0-9]+/.test(value);
    const hasSpecialChar = /[!@#$%^&*()_+\-=\[\]{};':"\\|,.<>\/?]+/.test(value);
    const isValidLength = value.length >= 6;

    const passwordValid = hasUpperCase && hasLowerCase && hasNumeric && hasSpecialChar && isValidLength;

    if (!passwordValid) {
      return { 
        passwordRequirements: {
          hasUpperCase,
          hasLowerCase,
          hasNumeric,
          hasSpecialChar,
          isValidLength
        }
      };
    }
    return null;
  }

  // Getter methods for easy access to form controls
  get email() { return this.loginForm.get('email'); }
  get password() { return this.loginForm.get('password'); }

  // Check if field has error and form was submitted or field was touched
  hasError(fieldName: string): boolean {
    const field = this.loginForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched || this.submitAttempted));
  }

  // Get specific error messages
  getEmailError(): string {
    if (this.email?.errors?.['required']) {
      return 'Email is required';
    }
    if (this.email?.errors?.['email']) {
      return 'Please enter a valid email address';
    }
    return '';
  }

  getPasswordError(): string {
    if (this.password?.errors?.['required']) {
      return 'Password is required';
    }
    if (this.password?.errors?.['passwordRequirements']) {
      return 'Password does not meet requirements';
    }
    return '';
  }

  // Get password requirements status
  getPasswordRequirements() {
    const errors = this.password?.errors?.['passwordRequirements'];
    if (!errors) return null;
    
    return {
      hasUpperCase: errors.hasUpperCase,
      hasLowerCase: errors.hasLowerCase,
      hasNumeric: errors.hasNumeric,
      hasSpecialChar: errors.hasSpecialChar,
      isValidLength: errors.isValidLength
    };
  }

  // Toggle password visibility
  togglePasswordVisibility() {
    this.showPassword = !this.showPassword;
  }

  // Clear messages when user starts typing
  clearMessages() {
    this.apiError = '';
    this.registrationMessage = '';
  }

  // Handle form submission
  onSubmit() {
    this.submitAttempted = true;
    this.apiError = '';
    
    if (this.loginForm.valid) {
      this.isLoading = true;
      
      // Simulate API call
      // setTimeout(() => {
      //   this.isLoading = false;
      //   console.log('Login successful!', this.loginForm.value);
        
      //   // Here you would typically call your authentication service
      //   // For now, we'll just redirect to home
      //   this.router.navigate(['/home']);
      // }, 2000);

      // Prepare login data
      const loginData: LoginRequest = {
        email: this.loginForm.value.email.trim(),
        password: this.loginForm.value.password
      };

      console.log('🔐 Attempting login for:', loginData.email);

      // Call the login API
      this.authService.login(loginData).subscribe({
        next: (response) => {
          console.log('✅ Login successful:', response);
          this.isLoading = false;
          
          // Redirect to dashboard on successful login
          this.router.navigate(['/dashboard']);
        },
        error: (error: ApiErrorResponse) => {
          console.error('❌ Login failed:', error);
          this.isLoading = false;
          this.apiError = error.message || 'Login failed. Please try again.';
          
          // Scroll to top to show error message
          window.scrollTo({ top: 0, behavior: 'smooth' });
        }
      });
    } else {
      // Mark all fields as touched to show validation errors
      this.loginForm.markAllAsTouched();
    }
  }

  // Navigate back to home
  goToHome() {
    this.router.navigate(['/home']);
  }

  // Navigate to register (you can implement this later)
  goToRegister() {
    console.log('Navigate to register');
    this.router.navigate(['/register']);
  }
}
