import { Component, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../../core/auth/auth.service';

type AuthMode = 'login' | 'register';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './login-page.component.html',
  styleUrl: './login-page.component.scss'
})
export class LoginPageComponent {
  readonly mode = signal<AuthMode>('login');
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);

  readonly form = this.fb.nonNullable.group({
    nome: [''],
    email: ['', [Validators.required, Validators.email]],
    senha: ['', [Validators.required, Validators.minLength(6)]]
  });

  constructor(
    private readonly fb: FormBuilder,
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  get isRegister(): boolean {
    return this.mode() === 'register';
  }

  switchMode(mode: AuthMode): void {
    this.mode.set(mode);
    this.errorMessage.set(null);
    this.form.controls.nome.setValidators(mode === 'register' ? [Validators.required, Validators.minLength(2)] : []);
    this.form.controls.nome.updateValueAndValidity();
  }

  submit(): void {
    this.errorMessage.set(null);

    if (this.isRegister) {
      this.form.controls.nome.markAsTouched();
    }
    this.form.controls.email.markAsTouched();
    this.form.controls.senha.markAsTouched();

    if (this.form.invalid) {
      return;
    }

    const { nome, email, senha } = this.form.getRawValue();
    this.loading.set(true);

    const request$ = this.isRegister
      ? this.auth.registrar({ nome: nome.trim(), email: email.trim(), senha })
      : this.auth.login({ email: email.trim(), senha });

    request$.subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigate(['/']);
      },
      error: (error: HttpErrorResponse) => {
        this.loading.set(false);
        this.errorMessage.set(this.resolveError(error));
      }
    });
  }

  private resolveError(error: HttpErrorResponse): string {
    const message = error.error?.message;
    if (typeof message === 'string' && message.trim()) {
      return message;
    }

    if (error.status === 0) {
      return 'Não foi possível conectar à API. Verifique se o backend está rodando.';
    }

    return this.isRegister ? 'Não foi possível criar a conta.' : 'Email ou senha inválidos.';
  }
}
