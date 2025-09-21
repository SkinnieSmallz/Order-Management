import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../auth.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class DashboardComponent implements OnInit {
  isSidebarCollapsed = false;
  currentUser = {
    name: 'John Doe',
    email: 'john.doe@example.com',
    avatar: '👤'
  };

  // Sidebar menu items
  menuItems = [
    { icon: '📊', label: 'Dashboard', active: true },
    { icon: '📦', label: 'Orders', badge: '12' },
    { icon: '🏪', label: 'Inventory', badge: null },
    { icon: '👥', label: 'Customers', badge: null },
    { icon: '📈', label: 'Analytics', badge: null },
    { icon: '💰', label: 'Sales', badge: '3' },
    { icon: '📋', label: 'Reports', badge: null },
    { icon: '⚙️', label: 'Settings', badge: null }
  ];

  // Dashboard stats
  stats = [
    { 
      title: 'Total Orders', 
      value: '1,234', 
      change: '+12%', 
      trend: 'up',
      icon: '📦',
      color: 'blue'
    },
    { 
      title: 'Revenue', 
      value: '$45,210', 
      change: '+8%', 
      trend: 'up',
      icon: '💰',
      color: 'green'
    },
    { 
      title: 'Customers', 
      value: '892', 
      change: '+15%', 
      trend: 'up',
      icon: '👥',
      color: 'purple'
    },
    { 
      title: 'Products', 
      value: '156', 
      change: '-2%', 
      trend: 'down',
      icon: '🏷️',
      color: 'orange'
    }
  ];

  // Recent orders
  recentOrders = [
    { id: '#ORD-001', customer: 'Alice Johnson', amount: '$125.50', status: 'Delivered', date: '2024-01-15' },
    { id: '#ORD-002', customer: 'Bob Smith', amount: '$89.99', status: 'Processing', date: '2024-01-15' },
    { id: '#ORD-003', customer: 'Carol Davis', amount: '$234.75', status: 'Shipped', date: '2024-01-14' },
    { id: '#ORD-004', customer: 'David Wilson', amount: '$67.25', status: 'Pending', date: '2024-01-14' },
    { id: '#ORD-005', customer: 'Eva Brown', amount: '$189.00', status: 'Delivered', date: '2024-01-13' }
  ];

  // Sales chart data (dummy data for display)
  salesChartData = [
    { month: 'Jan', sales: 4200 },
    { month: 'Feb', sales: 3800 },
    { month: 'Mar', sales: 5100 },
    { month: 'Apr', sales: 4600 },
    { month: 'May', sales: 5900 },
    { month: 'Jun', sales: 6200 }
  ];

  constructor(private router: Router, private authService: AuthService) {}

  // ngOnInit() {
  //   // Simulate loading user data
  //   console.log('Dashboard loaded for user:', this.currentUser);
  // }

  ngOnInit() {
    // Check if user is authenticated
    if (!this.authService.isAuthenticated()) {
      console.log('❌ User not authenticated, redirecting to login...');
      this.router.navigate(['/login']);
      return;
    }

    // Load user data from auth service
    const user = this.authService.getCurrentUser();
    if (user) {
      this.currentUser = {
        name: `${user.firstName} ${user.lastName}`,
        email: user.email,
        avatar: this.getAvatarInitials(user.firstName, user.lastName)
      };
      console.log('✅ Dashboard loaded for user:', this.currentUser);
    }

    // Subscribe to user changes
    this.authService.currentUser$.subscribe(user => {
      if (user) {
        this.currentUser = {
          name: `${user.firstName} ${user.lastName}`,
          email: user.email,
          avatar: this.getAvatarInitials(user.firstName, user.lastName)
        };
      }
    });
  }

  // Generate avatar initials from name
  getAvatarInitials(firstName: string, lastName: string): string {
    if (!firstName || !lastName) return '👤';
    return `${firstName.charAt(0)}${lastName.charAt(0)}`.toUpperCase();
  }

  toggleSidebar() {
    this.isSidebarCollapsed = !this.isSidebarCollapsed;
  }

  onMenuItemClick(item: any) {
    // Update active state
    this.menuItems.forEach(menuItem => menuItem.active = false);
    item.active = true;
    console.log('Menu item clicked:', item.label);
  }

  // onLogout() {
  //   console.log('Logging out...');
  //   // Add logout logic here
  //   this.router.navigate(['/home']);
  // }

  onLogout() {
    console.log('🚪 Logging out...');
    this.authService.logout();
    this.router.navigate(['/home']);
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'delivered': return 'status-delivered';
      case 'shipped': return 'status-shipped';
      case 'processing': return 'status-processing';
      case 'pending': return 'status-pending';
      default: return 'status-default';
    }
  }

  getTrendIcon(trend: string): string {
    return trend === 'up' ? '📈' : '📉';
  }

  // Calculate chart bar height for visualization
  getChartBarHeight(value: number): string {
    const maxValue = Math.max(...this.salesChartData.map(d => d.sales));
    const percentage = (value / maxValue) * 100;
    return `${percentage}%`;
  }
}