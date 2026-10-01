import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import {
  AporteRecorrente,
  AtualizarAporteRecorrenteRequest,
  AtualizarPerfilRequest,
  CriarAporteRecorrenteRequest,
  MovimentacaoReserva,
  PerfilFinanceiro,
  RegistrarMovimentacaoReservaRequest
} from '../models/reserva.model';
import { SKIP_LOADING_HEADER } from '../../../core/http/loading.interceptor';

@Injectable({ providedIn: 'root' })
export class ReservaService {
  private readonly baseUrl = `${environment.apiUrl}/perfil-financeiro`;

  constructor(private readonly http: HttpClient) {}

  obter(options?: { skipLoading?: boolean }) {
    return this.http.get<PerfilFinanceiro>(this.baseUrl, {
      headers: options?.skipLoading ? { [SKIP_LOADING_HEADER]: '1' } : undefined
    });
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

  // Aportes recorrentes
  listarAportesRecorrentes() {
    return this.http.get<AporteRecorrente[]>(`${environment.apiUrl}/aportes-recorrentes`);
  }

  criarAporteRecorrente(request: CriarAporteRecorrenteRequest) {
    return this.http.post<AporteRecorrente>(`${environment.apiUrl}/aportes-recorrentes`, request);
  }

  atualizarAporteRecorrente(id: string, request: AtualizarAporteRecorrenteRequest) {
    return this.http.put<AporteRecorrente>(`${environment.apiUrl}/aportes-recorrentes/${id}`, request);
  }

  desativarAporteRecorrente(id: string) {
    return this.http.delete<void>(`${environment.apiUrl}/aportes-recorrentes/${id}`);
  }

  ativarAporteRecorrente(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/aportes-recorrentes/${id}/ativar`, {});
  }
}
