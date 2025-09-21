// Request DTOs
export interface RegisterRequest {
  email: string;
  firstName: string;
  lastName: string;
  contactNumber: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

// Response DTOs
export interface RegisterResponse {
  success: boolean;
  message: string;
  email?: string;
}

export interface LoginResponse {
  success: boolean;
  message: string;
  token?: string;
  user?: {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
  }
}

export interface ApiErrorResponse {
  success: boolean;
  message: string;
  errors?: { [key: string]: string };
}

// Generic API Response wrapper
export interface ApiResponse<T = any> {
  success: boolean;
  message: string;
  data?: T;
}