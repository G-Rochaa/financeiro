import { Component, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { AporteRecorrente, MovimentacaoReserva, PerfilFinanceiro } from '../../models/reserva.model';
import { ReservaService } from '../../services/reserva.service';
import { ProjecaoService } from '../../../projecao/services/projecao.service';
import { Projecao } from '../../../dashboard/models/dashboard.model';
import { formatCurrency, formatMonthLabel } from '../../../../shared/utils/format';
import { hojeReferenciaProjecao } from '../../../../shared/utils/date';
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
  readonly savingAporte = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly perfil = signal<PerfilFinanceiro | null>(null);
  readonly projecao = signal<Projecao | null>(null);
  readonly movimentacoes = signal<MovimentacaoReserva[]>([]);
  readonly aportesRecorrentes = signal<AporteRecorrente[]>([]);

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
    data: [hojeReferenciaProjecao(), Validators.required],
    descricao: ['']
  });

  readonly aporteRecorrenteForm = this.fb.nonNullable.group({
    descricao: ['', Validators.required],
    valor: [0, [Validators.required, Validators.min(0.01)]],
    diaReferencia: [15, [Validators.required, Validators.min(1), Validators.max(28)]],
    dataInicio: [hojeReferenciaProjecao(), Validators.required],
    dataFim: ['']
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

  get mesesUsandoReserva(): string[] {
    return this.projecao()?.mesesPrecisariaUsarReserva ?? [];
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      perfil: this.reservaService.obter(),
      projecao: this.projecaoService.obter(12),
      movimentacoes: this.reservaService.listarMovimentacoes(),
      aportesRecorrentes: this.reservaService.listarAportesRecorrentes()
    }).subscribe({
      next: ({ perfil, projecao, movimentacoes, aportesRecorrentes }) => {
        this.perfil.set(perfil);
        this.projecao.set(projecao);
        this.movimentacoes.set(movimentacoes);
        this.aportesRecorrentes.set(aportesRecorrentes);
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
            data: hojeReferenciaProjecao(),
            descricao: ''
          });
          this.toast.success(
            value.tipo === 'Aporte' ? 'Aporte registrado' : 'Retirada registrada',
            value.tipo === 'Aporte' 
              ? 'Valor transferido da conta para a reserva.'
              : 'Valor transferido da reserva para a conta.'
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

  criarAporteRecorrente(): void {
    this.aporteRecorrenteForm.markAllAsTouched();
    if (this.aporteRecorrenteForm.invalid) {
      return;
    }

    const value = this.aporteRecorrenteForm.getRawValue();
    this.savingAporte.set(true);
    this.errorMessage.set(null);

    this.reservaService
      .criarAporteRecorrente({
        descricao: value.descricao.trim(),
        valor: Number(value.valor),
        diaReferencia: Number(value.diaReferencia),
        dataInicio: value.dataInicio,
        dataFim: value.dataFim.trim() || null
      })
      .subscribe({
        next: () => {
          this.savingAporte.set(false);
          this.aporteRecorrenteForm.reset({
            descricao: '',
            valor: 0,
            diaReferencia: 15,
            dataInicio: hojeReferenciaProjecao(),
            dataFim: ''
          });
          this.toast.success('Aporte recorrente criado', 'O aporte mensal aparecerá na projeção.');
          this.carregar();
        },
        error: (error: HttpErrorResponse) => {
          this.savingAporte.set(false);
          const message = this.resolveError(error, 'Não foi possível criar o aporte recorrente.');
          this.errorMessage.set(message);
          this.toast.danger('Erro ao criar', message);
        }
      });
  }

  desativarAporteRecorrente(id: string): void {
    if (!confirm('Desativar este aporte recorrente? Ele não aparecerá mais na projeção.')) {
      return;
    }

    this.reservaService.desativarAporteRecorrente(id).subscribe({
      next: () => {
        this.toast.success('Aporte desativado', 'Removido da projeção futura.');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível desativar o aporte.');
        this.toast.danger('Erro ao desativar', message);
      }
    });
  }

  ativarAporteRecorrente(id: string): void {
    this.reservaService.ativarAporteRecorrente(id).subscribe({
      next: () => {
        this.toast.success('Aporte reativado', 'Voltou a aparecer na projeção futura.');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível reativar o aporte.');
        this.toast.danger('Erro ao reativar', message);
      }
    });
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
