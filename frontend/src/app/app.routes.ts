import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth/auth.guard';
import { MainLayoutComponent } from './shared/layout/main-layout.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/pages/login-page/login-page.component').then((m) => m.LoginPageComponent)
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/dashboard/pages/dashboard-page/dashboard-page.component').then(
            (m) => m.DashboardPageComponent
          )
      },
      {
        path: 'projecao',
        loadComponent: () =>
          import('./features/projecao/pages/projecao-page/projecao-page.component').then(
            (m) => m.ProjecaoPageComponent
          )
      },
      {
        path: 'receitas',
        loadComponent: () =>
          import('./features/receitas/pages/receitas-page/receitas-page.component').then(
            (m) => m.ReceitasPageComponent
          )
      },
      {
        path: 'despesas',
        loadComponent: () =>
          import('./features/despesas/pages/despesas-page/despesas-page.component').then(
            (m) => m.DespesasPageComponent
          )
      },
      {
        path: 'reserva',
        loadComponent: () =>
          import('./features/reserva/pages/reserva-page/reserva-page.component').then(
            (m) => m.ReservaPageComponent
          )
      },
      {
        path: 'simulador',
        loadComponent: () =>
          import('./features/simulador/pages/simulador-page/simulador-page.component').then(
            (m) => m.SimuladorPageComponent
          )
      }
    ]
  },
  { path: '**', redirectTo: '' }
];
