import { Component, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { ProjectionChartComponent } from '../../../dashboard/components/projection-chart/projection-chart.component';
import { ComparacaoProjecao, ProjecaoService } from '../../../projecao/services/projecao.service';
import { ToastService } from '../../../../shared/toast/toast.service';
import {
  formatCurrency,
  formatMonthLabel,
  formatSignedCurrency
} from '../../../../shared/utils/format';
import { addCalendarMonths, hojeReferenciaProjecao } from '../../../../shared/utils/date';

type Verdict = 'safe' | 'caution' | 'risky';

@Component({
  selector: 'app-simulador-page',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, ProjectionChartComponent],
  templateUrl: './simulador-page.component.html',
  styleUrl: './simulador-page.component.scss'
})
export class SimuladorPageComponent {
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly comparacao = signal<ComparacaoProjecao | null>(null);

  readonly monthOffsets = Array.from({ length: 12 }, (_, i) => i);

  formatCurrency = formatCurrency;
  formatSignedCurrency = formatSignedCurrency;
  formatMonthLabel = formatMonthLabel;

  readonly form = this.fb.nonNullable.group({
    descricao: [''],
    valorTotal: [0, [Validators.required, Validators.min(0.01)]],
    numeroParcelas: [1, [Validators.required, Validators.min(1), Validators.max(48)]],
    startOffset: [0, [Validators.required, Validators.min(0)]],
    diaVencimentoParcela: [10, [Validators.required, Validators.min(1), Validators.max(28)]]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly projecaoService: ProjecaoService,
    private readonly toast: ToastService
  ) {}

  get valorPorMes(): number {
    const value = this.form.getRawValue();
    const total = Number(value.valorTotal) || 0;
    const parcelas = Math.max(1, Number(value.numeroParcelas) || 1);
    return total / parcelas;
  }

  get verdict(): Verdict | null {
    const data = this.comparacao();
    if (!data) {
      return null;
    }
    if (data.compraAfetaSaldoMinimo || data.compraPrecisariaUsarReserva) {
      return 'risky';
    }
    if (data.impactoMenorSaldo < 0 && Math.abs(data.impactoMenorSaldo) > 0) {
      const sim = data.projecaoComSimulacao;
      if (sim.menorSaldo < sim.saldoMinimoDesejado * 1.1) {
        return 'caution';
      }
    }
    return 'safe';
  }

  get verdictTitle(): string {
    switch (this.verdict) {
      case 'risky':
        return 'Essa compra aperta demais';
      case 'caution':
        return 'Dá pra fazer, mas com atenção';
      case 'safe':
        return 'Compra tranquila';
      default:
        return '';
    }
  }

  get verdictText(): string {
    const data = this.comparacao();
    if (!data || !this.verdict) {
      return '';
    }
    const minimo = formatCurrency(data.projecaoAtual.saldoMinimoDesejado);
    const menorDepois = formatCurrency(data.projecaoComSimulacao.menorSaldo);

    if (this.verdict === 'risky') {
      if (data.compraPrecisariaUsarReserva) {
        return `Com essa compra, a conta pode ficar negativa (menor saldo: ${menorDepois}). A reserva não é usada automaticamente.`;
      }
      return `Com essa compra, a projeção fica abaixo do piso da conta (${minimo}). Menor saldo: ${menorDepois}.`;
    }
    if (this.verdict === 'caution') {
      return `Seu saldo continua acima do piso da conta, mas fica apertado. Menor saldo do ano: ${menorDepois}.`;
    }
    return `Mesmo com a compra, o saldo se mantém confortável o ano todo. Menor saldo: ${menorDepois}.`;
  }

  monthLabel(offset: number): string {
    if (offset === 0) {
      return 'Este mês';
    }
    return formatMonthLabel(addCalendarMonths(hojeReferenciaProjecao(), offset).slice(0, 7));
  }

  simular(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    this.loading.set(true);
    this.errorMessage.set(null);

    const dataCompra = this.dataCompraFromOffset(Number(value.startOffset));
    const dia = Number(value.diaVencimentoParcela);
    const dataPrimeiraParcela = this.dataPrimeiraParcelaFrom(dataCompra, dia);

    this.projecaoService
      .simularCompra({
        descricao: value.descricao.trim() || 'Nova compra',
        valorTotal: Number(value.valorTotal),
        numeroParcelas: Number(value.numeroParcelas),
        dataCompra,
        diaVencimentoParcela: dia,
        dataPrimeiraParcela
      })
      .subscribe({
        next: (data) => {
          this.comparacao.set(data);
          this.loading.set(false);
          this.notifyVerdict(data);
        },
        error: (error: HttpErrorResponse) => {
          this.loading.set(false);
          const message = this.resolveError(error, 'Não foi possível simular a compra.');
          this.errorMessage.set(message);
          this.toast.danger('Falha na simulação', message);
        }
      });
  }

  private notifyVerdict(data: ComparacaoProjecao): void {
    if (data.compraAfetaSaldoMinimo || data.compraPrecisariaUsarReserva) {
      this.toast.danger(
        'Essa compra aperta demais',
        `Menor saldo projetado: ${formatCurrency(data.projecaoComSimulacao.menorSaldo)}.`
      );
      return;
    }

    if (data.projecaoComSimulacao.menorSaldo < data.projecaoAtual.saldoMinimoDesejado * 1.1) {
      this.toast.warning(
        'Dá pra fazer, mas com atenção',
        `Menor saldo do ano: ${formatCurrency(data.projecaoComSimulacao.menorSaldo)}.`
      );
      return;
    }

    this.toast.success(
      'Compra tranquila',
      'Mesmo com a compra, o saldo da conta se mantém confortável ao longo do ano.'
    );
  }

  private dataCompraFromOffset(offset: number): string {
    return addCalendarMonths(hojeReferenciaProjecao(), offset);
  }

  /** Usa o mês de "Começa em" + dia de vencimento como 1ª parcela (§4.3). */
  private dataPrimeiraParcelaFrom(dataCompra: string, diaVencimento: number): string {
    const [ano, mes] = dataCompra.split('-').map(Number);
    const dia = Math.min(Math.max(diaVencimento, 1), 28);
    return `${ano}-${String(mes).padStart(2, '0')}-${String(dia).padStart(2, '0')}`;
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
