import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import {
  CriarReceitaRecorrenteRequest,
  CriarReceitaRequest,
  Receita,
  ReceitaRecorrente
} from '../models/receita.model';

@Injectable({ providedIn: 'root' })
export class ReceitaService {
  constructor(private readonly http: HttpClient) {}

  listar() {
    return this.http.get<Receita[]>(`${environment.apiUrl}/receitas`);
  }

  criar(request: CriarReceitaRequest) {
    return this.http.post<Receita>(`${environment.apiUrl}/receitas`, request);
  }

  cancelar(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/receitas/${id}/cancelar`, {});
  }

  listarRecorrentes() {
    return this.http.get<ReceitaRecorrente[]>(`${environment.apiUrl}/receitas-recorrentes`);
  }

  criarRecorrente(request: CriarReceitaRecorrenteRequest) {
    return this.http.post<ReceitaRecorrente>(`${environment.apiUrl}/receitas-recorrentes`, request);
  }

  desativarRecorrente(id: string) {
    return this.http.post<void>(`${environment.apiUrl}/receitas-recorrentes/${id}/desativar`, {});
  }
}
