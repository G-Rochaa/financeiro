export interface Receita {
  id: string;
  descricao: string;
  valor: number;
  dataPrevista: string;
  categoria: string | null;
  status: string;
}

export interface ReceitaRecorrente {
  id: string;
  descricao: string;
  valor: number;
  diaReferencia: number;
  dataInicio: string;
  dataFim: string | null;
  categoria: string | null;
  ativa: boolean;
}

export interface CriarReceitaRequest {
  descricao: string;
  valor: number;
  dataPrevista: string;
  categoria?: string | null;
}

export type AtualizarReceitaRequest = CriarReceitaRequest;

export interface CriarReceitaRecorrenteRequest {
  descricao: string;
  valor: number;
  diaReferencia: number;
  dataInicio: string;
  dataFim?: string | null;
  categoria?: string | null;
}

export type AtualizarReceitaRecorrenteRequest = CriarReceitaRecorrenteRequest;

