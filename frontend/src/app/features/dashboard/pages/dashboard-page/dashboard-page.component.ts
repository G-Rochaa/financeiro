import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { Dashboard } from '../../models/dashboard.model';
import { DashboardService } from '../../services/dashboard.service';
import { ProjectionChartComponent } from '../../components/projection-chart/projection-chart.component';
import { formatCurrency, formatMonthLabel, formatSignedCurrency } from '../../../../shared/utils/format';

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [RouterLink, ProjectionChartComponent],
  templateUrl: './dashboard-page.component.html',
  styleUrl: './dashboard-page.component.scss'
})
export class DashboardPageComponent implements OnInit {
  readonly loading = signal(true);
  readonly errorMessage = signal<string | null>(null);
  readonly dashboard = signal<Dashboard | null>(null);

  formatCurrency = formatCurrency;
  formatSignedCurrency = formatSignedCurrency;
  formatMonthLabel = formatMonthLabel;

  constructor(private readonly dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.dashboardService.obter().subscribe({
      next: (data) => {
        this.dashboard.set(data);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(
          error.status === 0
            ? 'Não foi possível conectar à API.'
            : error.error?.message ?? 'Erro ao carregar o dashboard.'
        );
      }
    });
  }

  progressoReserva(data: Dashboard): number {
    return Math.min(100, Math.round(data.reserva.progressoMetaPercentual ?? 0));
  }

  formatMeses(meses: string[]): string {
    return meses.map((mes) => formatMonthLabel(mes)).join(', ');
  }
}
