import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import {
  AtualizarDespesaRecorrenteRequest,
  AtualizarDespesaRequest,
  CriarDespesaRecorrenteRequest,
  CriarDespesaRequest,
  CriarParcelamentoRequest,
  Despesa,
  DespesaRecorrente,
  Parcelamento
} from '../models/despesa.model';

@Injectable({ providedIn: 'root' })
export class DespesaService {
  constructor(private readonly http: HttpClient) {}

  listar() {
    return this.http.get<Despesa[]>(`${environment.apiUrl}/despesas`);
  }

  criar(request: CriarDespesaRequest) {
    return this.http.post<Despesa>(`${environment.apiUrl}/despesas`, request);
  }

  atualizar(id: string, request: AtualizarDespesaRequest) {
    return this.http.put<Despesa>(`${environment.apiUrl}/despesas/${id}`, request);
  }

  cancelar(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/despesas/${id}/cancelar`, {});
  }

  listarRecorrentes() {
    return this.http.get<DespesaRecorrente[]>(`${environment.apiUrl}/despesas-recorrentes`);
  }

  criarRecorrente(request: CriarDespesaRecorrenteRequest) {
    return this.http.post<DespesaRecorrente>(`${environment.apiUrl}/despesas-recorrentes`, request);
  }

  atualizarRecorrente(id: string, request: AtualizarDespesaRecorrenteRequest) {
    return this.http.put<DespesaRecorrente>(`${environment.apiUrl}/despesas-recorrentes/${id}`, request);
  }

  desativarRecorrente(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/despesas-recorrentes/${id}/desativar`, {});
  }

  listarParcelamentos() {
    return this.http.get<Parcelamento[]>(`${environment.apiUrl}/parcelamentos`);
  }

  criarParcelamento(request: CriarParcelamentoRequest) {
    return this.http.post<Parcelamento>(`${environment.apiUrl}/parcelamentos`, request);
  }

  cancelarParcelasFuturas(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/parcelamentos/${id}/cancelar-futuras`, {});
  }
}
