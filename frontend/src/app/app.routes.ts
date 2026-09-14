import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth/auth.guard';
import { MainLayoutComponent } from './shared/layout/main-layout.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/login-page.component').then((m) => m.LoginPageComponent)
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/dashboard/dashboard-page.component').then((m) => m.DashboardPageComponent)
      },
      {
        path: 'projecao',
        loadComponent: () =>
          import('./features/projecao/projecao-page.component').then((m) => m.ProjecaoPageComponent)
      },
      {
        path: 'receitas',
        loadComponent: () =>
          import('./features/receitas/receitas-page.component').then((m) => m.ReceitasPageComponent)
      },
      {
        path: 'despesas',
        loadComponent: () =>
          import('./features/despesas/despesas-page.component').then((m) => m.DespesasPageComponent)
      },
      {
        path: 'reserva',
        loadComponent: () =>
          import('./features/reserva/reserva-page.component').then((m) => m.ReservaPageComponent)
      },
      {
        path: 'simulador',
        loadComponent: () =>
          import('./features/simulador/simulador-page.component').then((m) => m.SimuladorPageComponent)
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
