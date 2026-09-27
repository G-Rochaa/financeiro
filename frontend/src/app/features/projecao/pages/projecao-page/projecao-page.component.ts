import { Component, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { MesProjecao, Projecao } from '../../../dashboard/models/dashboard.model';
import { ProjectionChartComponent } from '../../../dashboard/components/projection-chart/projection-chart.component';
import { ProjecaoService } from '../../services/projecao.service';
import {
  formatCurrency,
  formatMonthLabel,
  formatSignedCurrency
} from '../../../../shared/utils/format';

@Component({
  selector: 'app-projecao-page',
  standalone: true,
  imports: [ProjectionChartComponent],
  templateUrl: './projecao-page.component.html',
  styleUrl: './projecao-page.component.scss'
})
export class ProjecaoPageComponent implements OnInit {
  readonly loading = signal(true);
  readonly errorMessage = signal<string | null>(null);
  readonly projecao = signal<Projecao | null>(null);
  readonly selectedIndex = signal(0);

  formatCurrency = formatCurrency;
  formatSignedCurrency = formatSignedCurrency;
  formatMonthLabel = formatMonthLabel;

  formatDate(dateStr: string): string {
    const [, month, day] = dateStr.split('-');
    return `${day}/${month}`;
  }

  origemLabel(origem: string): string {
    switch (origem) {
      case 'ReceitaRecorrente': return 'Receita recorrente';
      case 'DespesaRecorrente': return 'Despesa recorrente';
      case 'Parcela': return 'Parcela';
      case 'Receita': return 'Receita avulsa';
      case 'Despesa': return 'Despesa avulsa';
      case 'Simulacao': return 'Simulação';
      default: return origem;
    }
  }

  constructor(private readonly projecaoService: ProjecaoService) {}

  ngOnInit(): void {
    this.carregar();
  }

  get selectedMonth(): MesProjecao | null {
    const data = this.projecao();
    if (!data?.meses.length) {
      return null;
    }
    return data.meses[this.selectedIndex()] ?? data.meses[0];
  }

  get resultadoMedio(): number {
    const meses = this.projecao()?.meses ?? [];
    if (!meses.length) {
      return 0;
    }
    return meses.reduce((sum, m) => sum + m.sobraDoMes, 0) / meses.length;
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.projecaoService.obter(12).subscribe({
      next: (data) => {
        this.projecao.set(data);
        const firstRisk = data.meses.findIndex(
          (m) =>
            m.classificacao === 'AbaixoSaldoMinimo' ||
            m.classificacao === 'AbaixoReservaMinima' ||
            m.classificacao === 'Apertado'
        );
        this.selectedIndex.set(firstRisk >= 0 ? firstRisk : 0);
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(this.resolveError(error, 'Erro ao carregar a projeção.'));
      }
    });
  }

  selectMonth(index: number): void {
    this.selectedIndex.set(index);
  }

  statusLabel(classificacao: string): string {
    switch (classificacao) {
      case 'SobraAlta':
        return 'Sobra alta';
      case 'Saudavel':
        return 'Saudável';
      case 'Apertado':
        return 'Apertado';
      case 'AbaixoSaldoMinimo':
      case 'AbaixoReservaMinima':
        return 'Abaixo do mínimo';
      default:
        return classificacao;
    }
  }

  statusClass(classificacao: string): string {
    switch (classificacao) {
      case 'SobraAlta':
        return 'badge--surplus';
      case 'Saudavel':
        return 'badge--healthy';
      case 'Apertado':
        return 'badge--tight';
      case 'AbaixoSaldoMinimo':
      case 'AbaixoReservaMinima':
        return 'badge--breach';
      default:
        return 'badge--healthy';
    }
  }

  formatMeses(meses: string[]): string {
    return meses.map((mes) => formatMonthLabel(mes)).join(', ');
  }

  private resolveError(error: HttpErrorResponse, fallback: string): string {
    const message = error.error?.message;
    if (typeof message === 'string' && message.trim()) {
      return message;
    }
    if (error.status === 0) {
      return 'Não foi possível conectar à API.';
    }
    return fallback;
  }
}
