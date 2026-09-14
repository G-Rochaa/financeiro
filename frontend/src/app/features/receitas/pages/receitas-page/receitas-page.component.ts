import { Component, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin, Observable } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { Receita, ReceitaRecorrente } from '../../models/receita.model';
import { ReceitaService } from '../../services/receita.service';
import { formatCurrency, formatMonthLabel } from '../../../../shared/utils/format';
import { ToastService } from '../../../../shared/toast/toast.service';

type Frequencia = 'mensal' | 'unica';

@Component({
  selector: 'app-receitas-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './receitas-page.component.html',
  styleUrl: './receitas-page.component.scss'
})
export class ReceitasPageComponent implements OnInit {
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly formOpen = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly recorrentes = signal<ReceitaRecorrente[]>([]);
  readonly unicas = signal<Receita[]>([]);

  formatCurrency = formatCurrency;
  formatMonthLabel = formatMonthLabel;

  readonly form = this.fb.nonNullable.group({
    descricao: ['', [Validators.required, Validators.minLength(2)]],
    valor: [0, [Validators.required, Validators.min(0.01)]],
    frequencia: ['mensal' as Frequencia, Validators.required],
    categoria: [''],
    diaReferencia: [5, [Validators.required, Validators.min(1), Validators.max(28)]],
    dataInicio: [this.hoje(), Validators.required],
    dataPrevista: [this.hoje(), Validators.required]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly receitaService: ReceitaService,
    private readonly toast: ToastService
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  get rendaMensal(): number {
    return this.recorrentes().reduce((sum, item) => sum + item.valor, 0);
  }

  get totalUnicas(): number {
    return this.unicas().reduce((sum, item) => sum + item.valor, 0);
  }

  get projecaoAnual(): number {
    return this.rendaMensal * 12 + this.totalUnicas;
  }

  get isUnica(): boolean {
    return this.form.controls.frequencia.value === 'unica';
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      unicas: this.receitaService.listar(),
      recorrentes: this.receitaService.listarRecorrentes()
    }).subscribe({
      next: ({ unicas, recorrentes }) => {
        this.unicas.set(unicas.filter((item) => item.status === 'Ativa'));
        this.recorrentes.set(recorrentes.filter((item) => item.ativa));
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(this.resolveError(error, 'Erro ao carregar receitas.'));
      }
    });
  }

  toggleForm(): void {
    this.formOpen.update((open) => !open);
    this.errorMessage.set(null);
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid) {
      return;
    }

    const value = this.form.getRawValue();
    this.saving.set(true);
    this.errorMessage.set(null);

    const request$: Observable<unknown> = this.isUnica
      ? this.receitaService.criar({
          descricao: value.descricao.trim(),
          valor: Number(value.valor),
          dataPrevista: value.dataPrevista,
          categoria: value.categoria.trim() || null
        })
      : this.receitaService.criarRecorrente({
          descricao: value.descricao.trim(),
          valor: Number(value.valor),
          diaReferencia: Number(value.diaReferencia),
          dataInicio: value.dataInicio,
          dataFim: null,
          categoria: value.categoria.trim() || null
        });

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.formOpen.set(false);
        this.form.reset({
          descricao: '',
          valor: 0,
          frequencia: 'mensal',
          categoria: '',
          diaReferencia: 5,
          dataInicio: this.hoje(),
          dataPrevista: this.hoje()
        });
        this.toast.success('Receita salva', 'A projeção já considera essa entrada.');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        const message = this.resolveError(error, 'Não foi possível salvar a receita.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao salvar', message);
      }
    });
  }

  removerUnica(id: string): void {
    this.receitaService.cancelar(id).subscribe({
      next: () => {
        this.toast.info('Receita removida');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível remover a receita.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao remover', message);
      }
    });
  }

  removerRecorrente(id: string): void {
    this.receitaService.desativarRecorrente(id).subscribe({
      next: () => {
        this.toast.info('Receita recorrente desativada');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível remover a receita.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao remover', message);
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
