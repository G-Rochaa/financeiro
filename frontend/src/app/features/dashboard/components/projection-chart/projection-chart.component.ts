import { Component, Input } from '@angular/core';
import { MesProjecao } from '../../models/dashboard.model';
import { formatCurrency, formatCurrencyCompact, formatMonthLabel } from '../../../../shared/utils/format';

interface ChartPoint {
  mes: string;
  label: string;
  saldo: number;
  saldoCompacto: string;
  classificacao: string;
  cx: number;
  cy: number;
}

interface ChartGeometry {
  line: string;
  area: string;
  compareLine: string | null;
  reserveY: number;
  points: ChartPoint[];
}

@Component({
  selector: 'app-projection-chart',
  standalone: true,
  templateUrl: './projection-chart.component.html',
  styleUrl: './projection-chart.component.scss'
})
export class ProjectionChartComponent {
  @Input({ required: true }) meses: MesProjecao[] = [];
  @Input() compareMeses: MesProjecao[] | null = null;
  @Input() saldoMinimo = 0;

  formatCurrency = formatCurrency;

  get geometry(): ChartGeometry | null {
    const meses = this.meses;
    if (!meses.length) {
      return null;
    }

    const compare = this.compareMeses;
    const balances = [
      ...meses.map((m) => m.saldoFinal),
      ...meses.map((m) => m.menorSaldo),
      ...(compare?.map((m) => m.saldoFinal) ?? []),
      ...(compare?.map((m) => m.menorSaldo) ?? []),
      this.saldoMinimo,
      0
    ];
    const rawMax = Math.max(...balances);
    const rawMin = Math.min(...balances);
    const span = rawMax - rawMin || 1;
    const yMax = rawMax + span * 0.15;
    const yMin = rawMin - span * 0.12;
    const n = meses.length;

    const x = (i: number) => (n === 1 ? 50 : (i / (n - 1)) * 100);
    const y = (v: number) => 100 - ((v - yMin) / (yMax - yMin)) * 100;

    const line = meses
      .map((m, i) => `${i === 0 ? 'M' : 'L'} ${x(i).toFixed(2)} ${y(m.saldoFinal).toFixed(2)}`)
      .join(' ');

    const compareLine =
      compare && compare.length
        ? compare
            .map((m, i) => `${i === 0 ? 'M' : 'L'} ${x(i).toFixed(2)} ${y(m.saldoFinal).toFixed(2)}`)
            .join(' ')
        : null;

    return {
      line,
      area: `${line} L ${x(n - 1).toFixed(2)} 100 L 0 100 Z`,
      compareLine,
      reserveY: y(this.saldoMinimo),
      points: meses.map((m, i) => ({
        mes: m.mes,
        label: formatMonthLabel(m.mes),
        saldo: m.saldoFinal,
        saldoCompacto: formatCurrencyCompact(m.saldoFinal),
        classificacao: m.classificacao,
        cx: x(i),
        cy: y(m.saldoFinal)
      }))
    };
  }

  statusClass(classificacao: string): string {
    switch (classificacao) {
      case 'SobraAlta':
        return 'dot--surplus';
      case 'Saudavel':
        return 'dot--healthy';
      case 'Apertado':
        return 'dot--tight';
      case 'AbaixoSaldoMinimo':
      case 'AbaixoReservaMinima': // compat legado
        return 'dot--breach';
      default:
        return 'dot--healthy';
    }
  }
}
