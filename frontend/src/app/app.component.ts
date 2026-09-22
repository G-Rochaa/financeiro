import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import {
  NavigationCancel,
  NavigationEnd,
  NavigationError,
  NavigationStart,
  Router,
  RouterOutlet
} from '@angular/router';
import { Subscription, filter } from 'rxjs';
import { LoadingBarComponent } from './shared/loading/loading-bar.component';
import { LoadingService } from './shared/loading/loading.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, LoadingBarComponent],
  template: `
    <app-loading-bar />
    <router-outlet />
  `,
  styles: [':host { display: block; min-height: 100vh; }']
})
export class AppComponent implements OnInit, OnDestroy {
  private readonly router = inject(Router);
  private readonly loading = inject(LoadingService);
  private routerSub?: Subscription;
  private navigationPending = false;

  ngOnInit(): void {
    this.routerSub = this.router.events
      .pipe(
        filter(
          (event) =>
            event instanceof NavigationStart ||
            event instanceof NavigationEnd ||
            event instanceof NavigationCancel ||
            event instanceof NavigationError
        )
      )
      .subscribe((event) => {
        if (event instanceof NavigationStart) {
          if (!this.navigationPending) {
            this.navigationPending = true;
            this.loading.show();
          }
          return;
        }

        if (this.navigationPending) {
          this.navigationPending = false;
          this.loading.hide();
        }
      });
  }

  ngOnDestroy(): void {
    this.routerSub?.unsubscribe();
  }
}
