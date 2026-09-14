import { Component, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { MovimentacaoReserva, PerfilFinanceiro } from '../../models/reserva.model';
import { ReservaService } from '../../services/reserva.service';
import { ProjecaoService } from '../../../projecao/services/projecao.service';
import { Projecao } from '../../../dashboard/models/dashboard.model';
import { formatCurrency, formatMonthLabel } from '../../../../shared/utils/format';
import { ToastService } from '../../../../shared/toast/toast.service';

@Component({
  selector: 'app-reserva-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './reserva-page.component.html',
  styleUrl: './reserva-page.component.scss'
})
export class ReservaPageComponent implements OnInit {
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly savingMov = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly perfil = signal<PerfilFinanceiro | null>(null);
  readonly projecao = signal<Projecao | null>(null);
  readonly movimentacoes = signal<MovimentacaoReserva[]>([]);

  formatCurrency = formatCurrency;
  formatMonthLabel = formatMonthLabel;

  readonly ajustesForm = this.fb.nonNullable.group({
    saldoDisponivel: [0, [Validators.required, Validators.min(0)]],
    saldoMinimoDesejado: [0, [Validators.required, Validators.min(0)]],
    reservaMeta: [0, [Validators.min(0)]]
  });

  readonly movForm = this.fb.nonNullable.group({
    tipo: ['Aporte' as 'Aporte' | 'Retirada', Validators.required],
    valor: [0, [Validators.required, Validators.min(0.01)]],
    data: [this.hoje(), Validators.required],
    descricao: ['']
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly reservaService: ReservaService,
    private readonly projecaoService: ProjecaoService,
    private readonly toast: ToastService
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  get progressoMeta(): number {
    const perfil = this.perfil();
    if (!perfil) {
      return 0;
    }
    if (perfil.reserva.progressoMetaPercentual != null) {
      return Math.min(100, Math.round(perfil.reserva.progressoMetaPercentual));
    }
    const meta = perfil.reserva.meta ?? 0;
    if (meta <= 0) {
      return 0;
    }
    return Math.min(100, Math.round((perfil.reserva.valorAtual / meta) * 100));
  }

  get marcadorMinimo(): number {
    const perfil = this.perfil();
    if (!perfil?.reserva.meta || perfil.reserva.meta <= 0) {
      return 0;
    }
    return Math.min(100, (perfil.saldoMinimoDesejado / perfil.reserva.meta) * 100);
  }

  get mesesUsandoReserva(): string[] {
    return this.projecao()?.mesesPrecisariaUsarReserva ?? [];
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      perfil: this.reservaService.obter(),
      projecao: this.projecaoService.obter(12),
      movimentacoes: this.reservaService.listarMovimentacoes()
    }).subscribe({
      next: ({ perfil, projecao, movimentacoes }) => {
        this.perfil.set(perfil);
        this.projecao.set(projecao);
        this.movimentacoes.set(movimentacoes);
        this.ajustesForm.reset({
          saldoDisponivel: perfil.saldoDisponivel,
          saldoMinimoDesejado: perfil.saldoMinimoDesejado,
          reservaMeta: perfil.reserva.meta ?? 0
        });
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(this.resolveError(error, 'Erro ao carregar a reserva.'));
      }
    });
  }

  salvarAjustes(): void {
    this.ajustesForm.markAllAsTouched();
    if (this.ajustesForm.invalid) {
      return;
    }

    const value = this.ajustesForm.getRawValue();
    this.saving.set(true);
    this.errorMessage.set(null);

    this.reservaService
      .atualizar({
        saldoDisponivel: Number(value.saldoDisponivel),
        saldoMinimoDesejado: Number(value.saldoMinimoDesejado),
        reservaMeta: Number(value.reservaMeta) || null
      })
      .subscribe({
        next: () => {
          this.saving.set(false);
          this.toast.success('Ajustes salvos', 'Saldo, mínimo e meta atualizados.');
          this.carregar();
        },
        error: (error: HttpErrorResponse) => {
          this.saving.set(false);
          const message = this.resolveError(error, 'Não foi possível salvar os ajustes.');
          this.errorMessage.set(message);
          this.toast.danger('Erro ao salvar', message);
        }
      });
  }

  registrarMovimentacao(): void {
    this.movForm.markAllAsTouched();
    if (this.movForm.invalid) {
      return;
    }

    const value = this.movForm.getRawValue();
    this.savingMov.set(true);
    this.errorMessage.set(null);

    this.reservaService
      .registrarMovimentacao({
        tipo: value.tipo,
        valor: Number(value.valor),
        data: value.data,
        descricao: value.descricao.trim() || null
      })
      .subscribe({
        next: () => {
          this.savingMov.set(false);
          this.movForm.reset({
            tipo: 'Aporte',
            valor: 0,
            data: this.hoje(),
            descricao: ''
          });
          this.toast.success(
            value.tipo === 'Aporte' ? 'Aporte registrado' : 'Retirada registrada',
            'A reserva atual foi atualizada.'
          );
          this.carregar();
        },
        error: (error: HttpErrorResponse) => {
          this.savingMov.set(false);
          const message = this.resolveError(error, 'Não foi possível registrar a movimentação.');
          this.errorMessage.set(message);
          this.toast.danger('Erro ao registrar', message);
        }
      });
  }

  private hoje(): string {
    return new Date().toISOString().slice(0, 10);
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
