export interface ReservaInfo {
  valorAtual: number;
  meta: number | null;
  progressoMetaPercentual: number | null;
}

export interface PerfilFinanceiro {
  saldoDisponivel: number;
  saldoMinimoDesejado: number;
  dataAtualizacaoSaldo: string;
  reserva: ReservaInfo;
  patrimonioLiquido: number;
}

export interface AtualizarPerfilRequest {
  saldoDisponivel?: number | null;
  saldoMinimoDesejado?: number | null;
  reservaMeta?: number | null;
}

export interface MovimentacaoReserva {
  id: string;
  tipo: string;
  valor: number;
  data: string;
  descricao: string | null;
}

export interface RegistrarMovimentacaoReservaRequest {
  tipo: 'Aporte' | 'Retirada';
  valor: number;
  data: string;
  descricao?: string | null;
}
