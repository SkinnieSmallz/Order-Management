import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable, throwError, BehaviorSubject } from 'rxjs';
import { catchError, map, timeout, tap } from 'rxjs/operators';
import { RegisterRequest, RegisterResponse, LoginRequest, LoginResponse, ApiErrorResponse } from './auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly baseUrl = 'http://localhost:7001';
  private readonly registerEndpoint = 'api/Auth/register';
  private readonly loginEndpoint = 'api/Auth/login';

  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  private httpOptions = {
    headers: new HttpHeaders({
      'Content-Type': 'application/json',
      'Accept': 'application/json'
    })//,
    //withCredentials: true
  };

  constructor(private http: HttpClient) {
    this.loadUserFromStorage();
  }

  /**
   * Register a new user
   */
  register(userData: RegisterRequest): Observable<RegisterResponse> {
    const url = `${this.baseUrl}/${this.registerEndpoint}`;
    
    console.log('Registering user:', userData);
    console.log('API URL:', url);
    console.log('📦 Request Data:', userData);

    return this.http.post<RegisterResponse>(url, userData, this.httpOptions)
      .pipe(
        timeout(10000),
        map(response => {
          console.log('✅ Registration successful:', response);
          return response;
        }),
        catchError(this.handleError.bind(this))
      );
  }

  /**
   * Login user
   */
  login(credentials: LoginRequest): Observable<LoginResponse> {
    const url = `${this.baseUrl}/${this.loginEndpoint}`;
    
    console.log('🔐 Attempting login...');
    console.log('📡 API URL:', url);
    console.log('📦 Login Data:', { email: credentials.email, password: '[HIDDEN]' });

    return this.http.post<LoginResponse>(url, credentials, this.httpOptions)
      .pipe(
        timeout(10000),
        tap(response => {
          if (response.success && response.token) {
            console.log('✅ Login successful:', response);
            this.setCurrentUser(response);
          }
        }),
        catchError(this.handleError.bind(this))
      );
  }

  /**
   * Logout user
   */
  logout(): void {
    console.log('🚪 Logging out user...');
    localStorage.removeItem('authToken');
    localStorage.removeItem('currentUser');
    this.currentUserSubject.next(null);
  }

  /**
   * Check if user is authenticated
   */
  isAuthenticated(): boolean {
    const token = this.getToken();
    return !!token && !this.isTokenExpired(token);
  }

  /**
   * Get current user
   */
  getCurrentUser() {
    return this.currentUserSubject.value;
  }

  /**
   * Get stored auth token
   */
  getToken(): string | null {
    return localStorage.getItem('authToken');
  }

  /**
   * Set current user and store auth data
   */
  private setCurrentUser(loginResponse: LoginResponse): void {
    if (loginResponse.token) {
      localStorage.setItem('authToken', loginResponse.token);
    }
    
    if (loginResponse.user) {
      localStorage.setItem('currentUser', JSON.stringify(loginResponse.user));
      this.currentUserSubject.next(loginResponse.user);
    }
  }

  /**
   * Load user data from storage on app initialization
   */
  private loadUserFromStorage(): void {
    const token = localStorage.getItem('authToken');
    const userStr = localStorage.getItem('currentUser');
    
    if (token && userStr && !this.isTokenExpired(token)) {
      try {
        const user = JSON.parse(userStr);
        this.currentUserSubject.next(user);
        console.log('✅ User loaded from storage:', user);
      } catch (error) {
        console.error('❌ Error parsing stored user data:', error);
        this.logout();
      }
    } else {
      // Clear invalid/expired data
      this.logout();
    }
  }

  /**
   * Check if token is expired (basic check)
   */
  private isTokenExpired(token: string): boolean {
    try {
      // For JWT tokens, you would decode and check the exp claim
      // For now, we'll do a simple check or always return false
      // You can implement proper JWT token validation here
      const payload = JSON.parse(atob(token.split('.')[1]));
      const currentTime = Math.floor(Date.now() / 1000);
      return payload.exp < currentTime;
    } catch (error) {
      // If we can't parse the token, consider it expired
      return true;
    }
  }

  /**
   * Test API connectivity
   */
  testConnection(): Observable<boolean> {
    const testUrl = `${this.baseUrl}/api/health`;
    console.log('🔍 Testing API connection to:', testUrl);
    
    return this.http.get(testUrl, { 
      ...this.httpOptions, 
      responseType: 'text',
      observe: 'response'
    }).pipe(
      timeout(5000),
      map(response => {
        console.log('✅ API connection successful:', response.status);
        return true;
      }),
      catchError(error => {
        console.log('❌ API connection failed:', error);
        return throwError(() => false);
      })
    );
  }

  /**
   * Handle HTTP errors
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    console.group('🚨 HTTP Error Details');
    console.error('Error Type:', error.name);
    console.error('Status:', error.status);
    console.error('Status Text:', error.statusText);
    console.error('URL:', error.url);
    console.error('Message:', error.message);
    console.error('Full Error:', error);
    console.groupEnd();

    let errorMessage = 'An unexpected error occurred. Please try again.';
    let userFriendlyMessage = '';

    if (error.error instanceof ErrorEvent) {
      // Client-side error
      console.error('Client-side error:', error.error.message);
      errorMessage = 'Network error. Please check your connection.';
    }
     else {
      // Server-side error
      console.error('Server-side error:', {
        status: error.status,
        statusText: error.statusText,
        body: error.error
      });

      switch (error.status) {
        case 400:
          // Bad Request - validation errors or user already exists
          if (error.error && error.error.message) {
            userFriendlyMessage = error.error.message;
          } else {
            userFriendlyMessage = 'Invalid data provided. Please check your inputs.';
          }
          break;
        
        case 401:
          userFriendlyMessage = 'Unauthorized. Please check your credentials.';
          break;
        
        case 403:
          userFriendlyMessage = 'Access forbidden. You do not have permission.';
          break;
        
        case 404:
          userFriendlyMessage = 'Service not found. Please try again later.';
          break;
        
        case 409:
          userFriendlyMessage = 'User already exists with this email address.';
          break;
        
        case 500:
          userFriendlyMessage = 'Server error. Please try again later.';
          break;
        
        case 0:
          userFriendlyMessage = 'Unable to connect to server. Please check if the API is running.';
          break;
        
        default:
          userFriendlyMessage = `Server error (${error.status}). Please try again later.`;
      }
    }

    // Create a structured error response
    const apiError: ApiErrorResponse = {
      success: false,
      message: userFriendlyMessage || errorMessage,
      errors: error.error?.errors || {}
    };

    return throwError(() => apiError);
  }

  /**
   * Check if API is reachable (optional health check)
   */
  // checkApiHealth(): Observable<boolean> {
  //   return this.http.get(`${this.baseUrl}/health`, { ...this.httpOptions, responseType: 'text' })
  //     .pipe(
  //       map(() => true),
  //       catchError(() => {
  //         console.warn('API health check failed');
  //         return throwError(() => false);
  //       })
  //     );
  // }
}