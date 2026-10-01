import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Projecao } from '../../dashboard/models/dashboard.model';

export interface SimularCompraRequest {
  descricao: string;
  valorTotal: number;
  numeroParcelas: number;
  dataCompra: string;
  diaVencimentoParcela: number;
  /** Opcional (§4.3). Se omitida, a API deriva da data da compra. */
  dataPrimeiraParcela?: string | null;
}

export interface ComparacaoProjecao {
  projecaoAtual: Projecao;
  projecaoComSimulacao: Projecao;
  impactoMenorSaldo: number;
  impactoSaldoFinal: number;
  compraAfetaSaldoMinimo: boolean;
  compraPrecisariaUsarReserva: boolean;
}

@Injectable({ providedIn: 'root' })
export class ProjecaoService {
  constructor(private readonly http: HttpClient) {}

  obter(meses = 12) {
    return this.http.get<Projecao>(`${environment.apiUrl}/projecao`, {
      params: { meses: String(meses) }
    });
  }

  simularCompra(request: SimularCompraRequest) {
    return this.http.post<ComparacaoProjecao>(`${environment.apiUrl}/simulacoes/compra`, request);
  }
}
