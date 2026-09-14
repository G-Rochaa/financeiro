import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-login-page',
  standalone: true,
  imports: [RouterLink],
  template: `
    <section class="page">
      <h1>Entrar</h1>
      <p>Tela de login — será implementada em seguida.</p>
      <a routerLink="/">Ir para o app</a>
    </section>
  `,
  styles: [
    `
      .page {
        max-width: 420px;
        margin: 4rem auto;
        padding: 2rem;
        background: #fff;
        border-radius: 1rem;
      }
    `
  ]
})
export class LoginPageComponent {}
