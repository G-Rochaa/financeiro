export interface EventoFluxo {
  dataOcorrencia: string; // 'YYYY-MM-DD'
  descricao: string;
  tipo: 'Receita' | 'Despesa';
  valor: number;
  saldoCorrido: number;
  origem: string;
  simulado: boolean;
}

export interface MesProjecao {
  mes: string;
  saldoInicial: number;
  totalReceitas: number;
  totalDespesas: number;
  saldoFinal: number;
  sobraDoMes: number;
  menorSaldo: number;
  classificacao: string;
  abaixoSaldoMinimo: boolean;
  precisariaUsarReserva: boolean;
  eventos: EventoFluxo[];
}

export interface Projecao {
  saldoInicial: number;
  saldoFinal: number;
  menorSaldo: number;
  mesMenorSaldo: string;
  maiorSobra: number;
  mesMaiorSobra: string;
  reservaAtual: number;
  saldoMinimoDesejado: number;
  mesesAbaixoSaldoMinimo: string[];
  mesesPrecisariaUsarReserva: string[];
  meses: MesProjecao[];
}

export interface Dashboard {
  rendaMensalRecorrente: number;
  saldoDisponivel: number;
  gastosFixosRecorrentes: number;
  parcelasDoMes: number;
  quantidadeDespesasRecorrentes: number;
  quantidadeParcelamentosAtivos: number;
  itensAtrasados: number;
  projecao: Projecao;
  fluxoMesAtual: {
    receitas: number;
    gastosFixos: number;
    gastosVariaveis: number;
    parcelas: number;
    resultado: number;
  };
  reserva: {
    valorAtual: number;
    meta: number | null;
    progressoMetaPercentual: number | null;
    saldoMinimoDesejado: number;
  };
}
