import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { RouterModule } from '@angular/router';
import { HttpClientModule } from '@angular/common/http';

import { ChartType, ChartOptions } from 'chart.js';
import { trigger, transition, style, animate } from '@angular/animations';

import { AuthService } from '../../services/auth';
import { UserService } from '../../services/user';
import { ResourceService } from '../../services/resource';
import { OpenPositionService } from '../../services/open-position';

import { ChartSegmentDto } from '../../models/resource';
import { OpenPositionDto } from '../../models/open-position';

import { BaseChartDirective } from 'ng2-charts';
import {
  Chart,
  PieController,
  DoughnutController,
  ArcElement,
  Tooltip,
  Legend
} from 'chart.js';

Chart.register(PieController, DoughnutController, ArcElement, Tooltip, Legend);

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    RouterModule,
    HttpClientModule,
    BaseChartDirective
  ],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss'],
  animations: [
    trigger('fadeInUp', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(20px)' }),
        animate('500ms ease-out', style({ opacity: 1, transform: 'translateY(0)' }))
      ])
    ])
  ]
})
export class DashboardComponent implements OnInit {
  userName = '';
  isAdmin = false;

  totalUsers = 0;
  activeResources = 0;
  roleCounts: { [key: string]: number } = {};
  assignedPositions: OpenPositionDto[] = [];

  statCards: { title: string; value: number; route?: string }[] = [];

  chartType: ChartType = 'pie';
  chartOptions: ChartOptions = {
    responsive: true,
    plugins: {
      legend: {
        position: 'bottom'
      }
    }
  };

  techStackChartLabels: string[] = [];
  techStackChartDataset: any[] = [];

  experienceChartLabels: string[] = [];
  experienceChartDataset: any[] = [];

  constructor(
    private auth: AuthService,
    private userService: UserService,
    private resourceService: ResourceService,
    private openPositionService: OpenPositionService
  ) {}

  ngOnInit(): void {
    this.userName = localStorage.getItem('user') ?? 'User';

    const role = localStorage.getItem('role') ?? '';
    console.log('🔐 User role from localStorage:', role);

    this.isAdmin = role.toLowerCase() === 'admin';
    console.log('✅ isAdmin flag set to:', this.isAdmin);

    if (this.isAdmin) {
      console.log('📊 Admin user detected. Loading admin stats and charts...');
      this.loadAdminStats();
      this.fetchChartData();
    } else {
      console.warn('👤 Non-admin user. Admin-only charts will be hidden.');
    }

    this.fetchAssignedOpenPositions();
  }

  loadAdminStats(): void {
    console.log('📥 Fetching dashboard stats...');
    this.userService.getDashboardStats().subscribe({
      next: (data) => {
        console.log('📊 Dashboard stats received:', data);

        this.totalUsers = data.totalUsers;
        this.activeResources = data.activeResources;
        this.roleCounts = data.roles;

        this.statCards = [
          { title: 'Total Users', value: data.totalUsers, route: '/users' },
          { title: 'Active Resources', value: data.activeResources, route: '/resources' },
          { title: 'HR', value: data.roles['HR'] || 0, route: '/users' },
          { title: 'Admin', value: data.roles['Admin'] || 0, route: '/users' },
          { title: 'Developers', value: data.roles['Developer'] || 0, route: '/users' }
        ];
      },
      error: (err) => {
        console.error('❌ Failed to fetch dashboard stats:', err);
      }
    });
  }

  fetchChartData(): void {
    console.log('📈 Fetching tech stack chart...');
    this.resourceService.getTechStackChart().subscribe((data) => {
      console.log('✅ Tech stack chart data:', data);

      this.techStackChartLabels = data.map(d => d.label);
      const values = data.map(d => d.count);

      this.techStackChartDataset = [{
        data: values,
        backgroundColor: this.generateColors(values.length),
        borderColor: '#ffffff',
        borderWidth: 1
      }];
    });

    console.log('📈 Fetching experience distribution chart...');
    this.resourceService.getExperienceChart().subscribe((data) => {
      console.log('✅ Experience chart data:', data);

      this.experienceChartLabels = data.map(d => d.label);
      const values = data.map(d => d.count);

      this.experienceChartDataset = [{
        data: values,
        backgroundColor: this.generateColors(values.length),
        borderColor: '#ffffff',
        borderWidth: 1
      }];
    });
  }

  fetchAssignedOpenPositions(): void {
    console.log('📥 Fetching assigned open positions...');
    this.openPositionService.getAssignedOpenPositions().subscribe({
      next: (positions) => {
        console.log('🎯 Assigned open positions:', positions);
        this.assignedPositions = positions;
      },
      error: (err) => {
        console.error('❌ Error fetching assigned positions:', err);
      }
    });
  }

  onChartTypeChange(value: string): void {
    console.log('📌 Chart type changed to:', value);
    if (value === 'pie' || value === 'doughnut') {
      this.chartType = value as ChartType;
    }
  }

  generateColors(count: number): string[] {
    const palette = [
      '#FF6384', '#36A2EB', '#FFCE56', '#4BC0C0',
      '#9966FF', '#FF9F40', '#C9CBCF', '#8AFFC1'
    ];
    return Array.from({ length: count }, (_, i) => palette[i % palette.length]);
  }
}
