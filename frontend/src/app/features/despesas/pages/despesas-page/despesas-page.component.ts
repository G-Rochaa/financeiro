import { Component, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin, Observable } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { Despesa, DespesaRecorrente, Parcelamento } from '../../models/despesa.model';
import { DespesaService } from '../../services/despesa.service';
import { formatCurrency, formatMonthLabel } from '../../../../shared/utils/format';
import { hojeReferenciaProjecao, mesReferenciaProjecao } from '../../../../shared/utils/date';
import { ToastService } from '../../../../shared/toast/toast.service';

type FormKind = 'fixo' | 'variavel' | 'parcela' | null;
type EditTarget =
  | { kind: 'fixo'; id: string }
  | { kind: 'variavel'; id: string }
  | null;

@Component({
  selector: 'app-despesas-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './despesas-page.component.html',
  styleUrl: './despesas-page.component.scss'
})
export class DespesasPageComponent implements OnInit {
  readonly loading = signal(true);
  readonly saving = signal(false);
  readonly formKind = signal<FormKind>(null);
  readonly editing = signal<EditTarget>(null);
  readonly errorMessage = signal<string | null>(null);
  readonly fixos = signal<DespesaRecorrente[]>([]);
  readonly variaveis = signal<Despesa[]>([]);
  readonly parcelamentos = signal<Parcelamento[]>([]);

  formatCurrency = formatCurrency;
  formatMonthLabel = formatMonthLabel;

  readonly form = this.fb.nonNullable.group({
    descricao: ['', [Validators.required, Validators.minLength(2)]],
    valor: [0, [Validators.required, Validators.min(0.01)]],
    categoria: [''],
    diaReferencia: [10, [Validators.required, Validators.min(1), Validators.max(28)]],
    dataInicio: [hojeReferenciaProjecao(), Validators.required],
    dataPrevista: [hojeReferenciaProjecao(), Validators.required],
    numeroParcelas: [1, [Validators.required, Validators.min(1)]],
    dataCompra: [hojeReferenciaProjecao(), Validators.required],
    diaVencimentoParcela: [10, [Validators.required, Validators.min(1), Validators.max(28)]],
    dataPrimeiraParcela: ['']
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly despesaService: DespesaService,
    private readonly toast: ToastService
  ) {}

  ngOnInit(): void {
    this.carregar();
  }

  get totalFixos(): number {
    return this.fixos().reduce((sum, item) => sum + item.valor, 0);
  }

  get totalVariaveis(): number {
    return this.variaveis().reduce((sum, item) => sum + item.valor, 0);
  }

  get totalParcelasMes(): number {
    const mesAtual = mesReferenciaProjecao();
    return this.parcelamentos().reduce((sum, item) => {
      const parcela = item.parcelas.find(
        (p) => p.status === 'Ativa' && p.dataVencimento.startsWith(mesAtual)
      );
      return sum + (parcela?.valor ?? 0);
    }, 0);
  }

  get isEditing(): boolean {
    return this.editing() !== null;
  }

  carregar(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      variaveis: this.despesaService.listar(),
      fixos: this.despesaService.listarRecorrentes(),
      parcelamentos: this.despesaService.listarParcelamentos()
    }).subscribe({
      next: ({ variaveis, fixos, parcelamentos }) => {
        this.variaveis.set(variaveis.filter((item) => item.status === 'Ativa'));
        this.fixos.set(fixos.filter((item) => item.ativa));
        this.parcelamentos.set(
          parcelamentos.filter((item) => item.parcelas.some((p) => p.status === 'Ativa'))
        );
        this.loading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(this.resolveError(error, 'Erro ao carregar despesas.'));
      }
    });
  }

  openForm(kind: FormKind): void {
    if (!kind) {
      this.closeForm();
      return;
    }

    this.editing.set(null);
    this.resetForm();
    this.formKind.set(kind);
    this.errorMessage.set(null);
  }

  closeForm(): void {
    this.formKind.set(null);
    this.editing.set(null);
    this.resetForm();
    this.errorMessage.set(null);
  }

  editarFixo(item: DespesaRecorrente): void {
    this.editing.set({ kind: 'fixo', id: item.id });
    this.formKind.set('fixo');
    this.errorMessage.set(null);
    this.form.reset({
      descricao: item.descricao,
      valor: item.valor,
      categoria: item.categoria ?? '',
      diaReferencia: item.diaReferencia,
      dataInicio: item.dataInicio.slice(0, 10),
      dataPrevista: hojeReferenciaProjecao(),
      numeroParcelas: 1,
      dataCompra: hojeReferenciaProjecao(),
      diaVencimentoParcela: 10,
      dataPrimeiraParcela: ''
    });
  }

  editarVariavel(item: Despesa): void {
    this.editing.set({ kind: 'variavel', id: item.id });
    this.formKind.set('variavel');
    this.errorMessage.set(null);
    this.form.reset({
      descricao: item.descricao,
      valor: item.valor,
      categoria: item.categoria ?? '',
      diaReferencia: 10,
      dataInicio: hojeReferenciaProjecao(),
      dataPrevista: item.dataPrevista.slice(0, 10),
      numeroParcelas: 1,
      dataCompra: hojeReferenciaProjecao(),
      diaVencimentoParcela: 10,
      dataPrimeiraParcela: ''
    });
  }

  submit(): void {
    this.form.markAllAsTouched();
    if (this.form.invalid || !this.formKind()) {
      return;
    }

    const value = this.form.getRawValue();
    const kind = this.formKind();
    const edit = this.editing();
    this.saving.set(true);
    this.errorMessage.set(null);

    let request$: Observable<unknown>;

    if (edit?.kind === 'fixo') {
      request$ = this.despesaService.atualizarRecorrente(edit.id, {
        descricao: value.descricao.trim(),
        valor: Number(value.valor),
        diaReferencia: Number(value.diaReferencia),
        dataInicio: value.dataInicio,
        dataFim: null,
        categoria: value.categoria.trim() || null
      });
    } else if (edit?.kind === 'variavel') {
      request$ = this.despesaService.atualizar(edit.id, {
        descricao: value.descricao.trim(),
        valor: Number(value.valor),
        dataPrevista: value.dataPrevista,
        categoria: value.categoria.trim() || null
      });
    } else if (kind === 'fixo') {
      request$ = this.despesaService.criarRecorrente({
        descricao: value.descricao.trim(),
        valor: Number(value.valor),
        diaReferencia: Number(value.diaReferencia),
        dataInicio: value.dataInicio,
        dataFim: null,
        categoria: value.categoria.trim() || null
      });
    } else if (kind === 'variavel') {
      request$ = this.despesaService.criar({
        descricao: value.descricao.trim(),
        valor: Number(value.valor),
        dataPrevista: value.dataPrevista,
        categoria: value.categoria.trim() || null
      });
    } else {
      request$ = this.despesaService.criarParcelamento({
        descricao: value.descricao.trim(),
        valorTotal: Number(value.valor),
        numeroParcelas: Number(value.numeroParcelas),
        dataCompra: value.dataCompra,
        diaVencimentoParcela: Number(value.diaVencimentoParcela),
        dataPrimeiraParcela: value.dataPrimeiraParcela.trim() || null
      });
    }

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.closeForm();
        this.toast.success(
          edit ? 'Despesa atualizada' : 'Despesa salva',
          'A projeção já considera esse gasto.'
        );
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        this.saving.set(false);
        const message = this.resolveError(error, 'Não foi possível salvar a despesa.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao salvar', message);
      }
    });
  }

  removerFixo(id: string): void {
    this.despesaService.desativarRecorrente(id).subscribe({
      next: () => {
        this.toast.info('Gasto fixo removido');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível remover.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao remover', message);
      }
    });
  }

  removerVariavel(id: string): void {
    this.despesaService.cancelar(id).subscribe({
      next: () => {
        this.toast.info('Despesa removida');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível remover.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao remover', message);
      }
    });
  }

  removerParcelamento(id: string): void {
    this.despesaService.cancelarParcelasFuturas(id).subscribe({
      next: () => {
        this.toast.info('Parcelas futuras canceladas');
        this.carregar();
      },
      error: (error: HttpErrorResponse) => {
        const message = this.resolveError(error, 'Não foi possível remover.');
        this.errorMessage.set(message);
        this.toast.danger('Erro ao remover', message);
      }
    });
  }

  parcelaAtivaLabel(item: Parcelamento): string {
    const ativas = item.parcelas.filter((p) => p.status === 'Ativa');
    if (!ativas.length) {
      return 'Sem parcelas ativas';
    }
    return `${ativas.length}x de ${formatCurrency(ativas[0].valor)}`;
  }

  formTitle(kind: Exclude<FormKind, null>): string {
    if (this.isEditing) {
      return kind === 'fixo' ? 'Editar gasto fixo' : 'Editar despesa variável';
    }
    if (kind === 'fixo') {
      return 'Novo gasto fixo';
    }
    if (kind === 'variavel') {
      return 'Nova despesa variável';
    }
    return 'Novo parcelamento';
  }

  private resetForm(): void {
    this.form.reset({
      descricao: '',
      valor: 0,
      categoria: '',
      diaReferencia: 10,
      dataInicio: hojeReferenciaProjecao(),
      dataPrevista: hojeReferenciaProjecao(),
      numeroParcelas: 1,
      dataCompra: hojeReferenciaProjecao(),
      diaVencimentoParcela: 10,
      dataPrimeiraParcela: ''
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
