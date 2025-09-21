import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home.html',
  styleUrls: ['./home.css']
})
export class HomeComponent {
  title = 'Streamline Your Order Management';
  subtitle = 'Powerful tools to manage orders, track inventory, and grow your business with confidence.';

  constructor(private router: Router) {}
  
  features = [
    {
      icon: '📦',
      title: 'Order Tracking',
      description: 'Real-time order status updates from placement to delivery'
    },
    {
      icon: '📊',
      title: 'Analytics Dashboard',
      description: 'Comprehensive insights into sales performance and trends'
    },
    {
      icon: '🏪',
      title: 'Inventory Management',
      description: 'Smart stock control with automated reorder alerts'
    },
    {
      icon: '🤝',
      title: 'Customer Portal',
      description: 'Self-service portal for customers to track their orders'
    },
    {
      icon: '⚡',
      title: 'Fast Processing',
      description: 'Lightning-fast order processing and fulfillment workflows'
    },
    {
      icon: '🔒',
      title: 'Secure & Reliable',
      description: 'Bank-level security with 99.9% uptime guarantee'
    }
  ];

  stats = [
    { number: '50K+', label: 'Orders Processed' },
    { number: '99.9%', label: 'Uptime' },
    { number: '500+', label: 'Happy Businesses' },
    { number: '24/7', label: 'Support' }
  ];

  onRegister() {
    console.log('Register clicked!');
    // Add your registration navigation logic here
    this.router.navigate(['/register']);
  }

  onLogin() {
    console.log('Login clicked!');
    // Add your login navigation logic here
    this.router.navigate(['/login']);
  }

  onLearnMore() {
    console.log('Learn More clicked!');
    // Add your learn more logic here
  }
}