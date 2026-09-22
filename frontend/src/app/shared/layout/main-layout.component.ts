import { Component, HostListener, OnDestroy, OnInit, signal } from '@angular/core';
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
  /** Desktop: aberto por padrão. Mobile: fechado por padrão. */
  readonly sidebarOpen = signal(true);
  private routerSub?: Subscription;

  formatCurrency = formatCurrency;

  constructor(
    readonly auth: AuthService,
    private readonly reservaService: ReservaService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    this.sidebarOpen.set(!this.isMobile());
    this.carregarResumo();
    this.routerSub = this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(() => {
        if (this.isMobile()) {
          this.sidebarOpen.set(false);
        }
        this.carregarResumo();
      });
  }

  ngOnDestroy(): void {
    this.routerSub?.unsubscribe();
  }

  @HostListener('window:keydown.escape')
  onEscape(): void {
    this.sidebarOpen.set(false);
  }

  @HostListener('window:resize')
  onResize(): void {
    if (this.isMobile()) {
      this.sidebarOpen.set(false);
    }
  }

  toggleNav(): void {
    this.sidebarOpen.update((open) => !open);
  }

  closeMobileNav(): void {
    if (this.isMobile()) {
      this.sidebarOpen.set(false);
    }
  }

  logout(): void {
    this.auth.logout();
  }

  private isMobile(): boolean {
    return typeof window !== 'undefined' && window.matchMedia('(max-width: 860px)').matches;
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
