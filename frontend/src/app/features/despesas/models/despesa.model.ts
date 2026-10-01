export interface Despesa {
  id: string;
  descricao: string;
  valor: number;
  dataPrevista: string;
  categoria: string | null;
  status: string;
}

export interface DespesaRecorrente {
  id: string;
  descricao: string;
  valor: number;
  diaReferencia: number;
  dataInicio: string;
  dataFim: string | null;
  categoria: string | null;
  ativa: boolean;
}

export interface Parcela {
  numero: number;
  valor: number;
  dataVencimento: string;
  status: string;
}

export interface Parcelamento {
  id: string;
  descricao: string;
  valorTotal: number;
  numeroParcelas: number;
  dataCompra: string;
  diaVencimentoParcela: number;
  parcelas: Parcela[];
}

export interface CriarDespesaRequest {
  descricao: string;
  valor: number;
  dataPrevista: string;
  categoria?: string | null;
}

export type AtualizarDespesaRequest = CriarDespesaRequest;

export interface CriarDespesaRecorrenteRequest {
  descricao: string;
  valor: number;
  diaReferencia: number;
  dataInicio: string;
  dataFim?: string | null;
  categoria?: string | null;
}

export type AtualizarDespesaRecorrenteRequest = CriarDespesaRecorrenteRequest;

export interface CriarParcelamentoRequest {
  descricao: string;
  valorTotal: number;
  numeroParcelas: number;
  dataCompra: string;
  diaVencimentoParcela: number;
  /** Opcional (§4.3). Se omitida, a API deriva da data da compra. */
  dataPrimeiraParcela?: string | null;
}
