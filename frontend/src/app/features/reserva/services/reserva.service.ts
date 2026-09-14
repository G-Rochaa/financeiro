import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import {
  AtualizarPerfilRequest,
  MovimentacaoReserva,
  PerfilFinanceiro,
  RegistrarMovimentacaoReservaRequest
} from '../models/reserva.model';

@Injectable({ providedIn: 'root' })
export class ReservaService {
  private readonly baseUrl = `${environment.apiUrl}/perfil-financeiro`;

  constructor(private readonly http: HttpClient) {}

  obter() {
    return this.http.get<PerfilFinanceiro>(this.baseUrl);
  }

  atualizar(request: AtualizarPerfilRequest) {
    return this.http.put<PerfilFinanceiro>(this.baseUrl, request);
  }

  listarMovimentacoes() {
    return this.http.get<MovimentacaoReserva[]>(`${this.baseUrl}/reserva/movimentacoes`);
  }

  registrarMovimentacao(request: RegistrarMovimentacaoReservaRequest) {
    return this.http.post<MovimentacaoReserva>(`${this.baseUrl}/reserva/movimentacoes`, request);
  }
}
