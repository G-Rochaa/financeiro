import { Component, OnDestroy, OnInit, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter, Subscription } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { ReservaService } from '../../features/reserva/services/reserva.service';
import { PerfilFinanceiro } from '../../features/reserva/models/reserva.model';
import { ToastHostComponent } from '../toast/toast-host.component';
import { formatCurrency } from '../utils/format';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, ToastHostComponent],
  templateUrl: './main-layout.component.html',
  styleUrl: './main-layout.component.scss'
})
export class MainLayoutComponent implements OnInit, OnDestroy {
  readonly perfil = signal<PerfilFinanceiro | null>(null);
  private routerSub?: Subscription;

  formatCurrency = formatCurrency;

  constructor(
    readonly auth: AuthService,
    private readonly reservaService: ReservaService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    this.carregarResumo();
    this.routerSub = this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(() => this.carregarResumo());
  }

  ngOnDestroy(): void {
    this.routerSub?.unsubscribe();
  }

  logout(): void {
    this.auth.logout();
  }

  private carregarResumo(): void {
    this.reservaService.obter({ skipLoading: true }).subscribe({
      next: (perfil) => this.perfil.set(perfil),
      error: () => {
        // Mantém o último valor conhecido; o restante das telas trata erros locais.
      }
    });
  }
}
