import { Routes } from '@angular/router';
import { LoginComponent } from './components/login/login';
import { LayoutComponent } from './components/layout/layout';
import { AuthGuard } from './guards/auth-guard';

export const appRoutes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },

  {
    path: '',
    component: LayoutComponent,
    canActivate: [AuthGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./components/dashboard/dashboard').then(m => m.DashboardComponent)
      },
      {
        path: 'users',
        loadComponent: () =>
          import('./components/users/users').then(m => m.UsersComponent)
      },
      {
        path: 'resources',
        loadComponent: () =>
          import('./components/resources/resource-list/resource-list').then(m => m.ResourceListComponent)
      },
      {
        path: 'technologystack',
        loadComponent: () =>
          import('./components/techstack/techstack-list').then(m => m.TechStackListComponent)
      },
      {
        path: 'questionnaire',
        loadComponent: () =>
          import('./components/questionnaire/questionnaire').then(m => m.QuestionnaireComponent)
      },
      {
        path: 'openposition',
        loadComponent: () =>
          import('./components/open-position-list/open-position-list').then(m => m.OpenPositionListComponent)
      },
    ]
  }
];
