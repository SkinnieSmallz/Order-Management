import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';
import { RegisterRequest, ApiErrorResponse } from '../auth.models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register.html',
  styleUrls: ['./register.css']
})
export class RegisterComponent {
  registerForm: FormGroup;
  isLoading = false;
  submitAttempted = false;
  registrationSuccess = false;
  apiError: string = '';
  showPassword = false;
  showConfirmPassword = false;

  constructor(private fb: FormBuilder, private router: Router, private authService: AuthService) {
    this.registerForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      firstName: ['', [Validators.required, Validators.minLength(2), this.nameValidator]],
      lastName: ['', [Validators.required, Validators.minLength(2), this.nameValidator]],
      contactNumber: ['', [Validators.required, this.phoneValidator]],
      password: ['', [Validators.required, this.passwordValidator]],
      confirmPassword: ['', [Validators.required]],
      agreeToTerms: [false, [Validators.requiredTrue]]
    }, { validators: this.passwordMatchValidator });
  }

  // Custom password validator (same as login page)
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

  // Custom password match validator
  passwordMatchValidator(formGroup: FormGroup) {
    const password = formGroup.get('password');
    const confirmPassword = formGroup.get('confirmPassword');
    
    if (password && confirmPassword && password.value !== confirmPassword.value) {
      confirmPassword.setErrors({ passwordMismatch: true });
      return { passwordMismatch: true };
    } else {
      // Remove password mismatch error if passwords match
      if (confirmPassword?.errors?.['passwordMismatch']) {
        delete confirmPassword.errors['passwordMismatch'];
        if (Object.keys(confirmPassword.errors).length === 0) {
          confirmPassword.setErrors(null);
        }
      }
    }
    return null;
  }

  // Custom name validator (only letters, spaces, hyphens, apostrophes)
  nameValidator(control: any) {
    const value = control.value;
    if (!value) return null;
    
    const namePattern = /^[a-zA-Z\s\-']+$/;
    if (!namePattern.test(value)) {
      return { invalidName: true };
    }
    return null;
  }

  // Custom phone validator
  phoneValidator(control: any) {
    const value = control.value;
    if (!value) return null;
    
    // Remove all non-digits to check length
    const digitsOnly = value.replace(/\D/g, '');
    
    // Allow various formats but require 10-15 digits
    if (digitsOnly.length < 10 || digitsOnly.length > 15) {
      return { invalidPhone: true };
    }
    
    // Basic phone pattern (allows +, spaces, hyphens, parentheses)
    const phonePattern = /^[\+]?[(]?[\d\s\-\(\)]{10,20}$/;
    if (!phonePattern.test(value)) {
      return { invalidPhone: true };
    }
    
    return null;
  }

  // Getter methods for easy access to form controls
  get email() { return this.registerForm.get('email'); }
  get firstName() { return this.registerForm.get('firstName'); }
  get lastName() { return this.registerForm.get('lastName'); }
  get contactNumber() { return this.registerForm.get('contactNumber'); }
  get password() { return this.registerForm.get('password'); }
  get confirmPassword() { return this.registerForm.get('confirmPassword'); }
  get agreeToTerms() { return this.registerForm.get('agreeToTerms'); }

  // Check if field has error and form was submitted or field was touched
  hasError(fieldName: string): boolean {
    const field = this.registerForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched || this.submitAttempted));
  }

  // Get specific error messages
  getEmailError(): string {
    if (this.email?.errors?.['required']) {
      return 'Email address is required';
    }
    if (this.email?.errors?.['email']) {
      return 'Please enter a valid email address';
    }
    return '';
  }

  getFirstNameError(): string {
    if (this.firstName?.errors?.['required']) {
      return 'First name is required';
    }
    if (this.firstName?.errors?.['minlength']) {
      return 'First name must be at least 2 characters';
    }
    if (this.firstName?.errors?.['invalidName']) {
      return 'First name can only contain letters, spaces, hyphens, and apostrophes';
    }
    return '';
  }

  getLastNameError(): string {
    if (this.lastName?.errors?.['required']) {
      return 'Last name is required';
    }
    if (this.lastName?.errors?.['minlength']) {
      return 'Last name must be at least 2 characters';
    }
    if (this.lastName?.errors?.['invalidName']) {
      return 'Last name can only contain letters, spaces, hyphens, and apostrophes';
    }
    return '';
  }

  getContactNumberError(): string {
    if (this.contactNumber?.errors?.['required']) {
      return 'Contact number is required';
    }
    if (this.contactNumber?.errors?.['invalidPhone']) {
      return 'Please enter a valid phone number (10-15 digits)';
    }
    return '';
  }

  getTermsError(): string {
    if (this.agreeToTerms?.errors?.['required']) {
      return 'You must agree to the terms and conditions to continue';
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

  getConfirmPasswordError(): string {
    if (this.confirmPassword?.errors?.['required']) {
      return 'Please confirm your password';
    }
    if (this.confirmPassword?.errors?.['passwordMismatch']) {
      return 'Passwords do not match';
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

  // Toggle confirm password visibility
  toggleConfirmPasswordVisibility() {
    this.showConfirmPassword = !this.showConfirmPassword;
  }

  // Format phone number as user types
  onPhoneInput(event: any) {
    let value = event.target.value.replace(/\D/g, ''); // Remove all non-digits
    
    // Format as (XXX) XXX-XXXX for US numbers
    if (value.length >= 6) {
      value = `(${value.slice(0, 3)}) ${value.slice(3, 6)}-${value.slice(6, 10)}`;
    } else if (value.length >= 3) {
      value = `(${value.slice(0, 3)}) ${value.slice(3)}`;
    }
    
    // Update form control
    this.registerForm.patchValue({ contactNumber: value });
  }

  // Handle form submission
  onSubmit() {
    this.submitAttempted = true;
    this.apiError = ''; // clear any previous API errors
    
    if (this.registerForm.valid) {
      this.isLoading = true;
      
      // Prepare the request data
      const registerData: RegisterRequest = {
        email: this.registerForm.value.email.trim(),
        firstName: this.registerForm.value.firstName.trim(),
        lastName: this.registerForm.value.lastName.trim(),
        contactNumber: this.registerForm.value.contactNumber.trim(),
        password: this.registerForm.value.password
      };

      console.log('Submitting registration data:', registerData);

      // Call the API
      this.authService.register(registerData).subscribe({
        next: (response) => {
          console.log('Registration successful:', response);
          this.isLoading = false;
          this.registrationSuccess = true;
          
          // Show success message for 3 seconds, then redirect to login
          setTimeout(() => {
            this.router.navigate(['/login'], { 
              queryParams: { 
                registered: 'true', 
                email: registerData.email 
              }
            });
          }, 3000);
        },
        error: (error: ApiErrorResponse) => {
          console.error('Registration failed:', error);
          this.isLoading = false;
          this.apiError = error.message || 'Registration failed. Please try again.';
          
          // Scroll to top to show error message
          window.scrollTo({ top: 0, behavior: 'smooth' });
        }
      });
    } else {
      // Mark all fields as touched to show validation errors
      this.registerForm.markAllAsTouched();

      // Scroll to first error
      const firstErrorElement = document.querySelector('.form-input.error');
      if (firstErrorElement) {
        firstErrorElement.scrollIntoView({ behavior: 'smooth', block: 'center' });
      }
    }
  }

  // Clear API error when user starts typing
  clearApiError() {
    if (this.apiError) {
      this.apiError = '';
    }
  }

  // Navigate back to home
  goToHome() {
    this.router.navigate(['/home']);
  }

  // Navigate to login
  goToLogin() {
    this.router.navigate(['/login']);
  }
}
