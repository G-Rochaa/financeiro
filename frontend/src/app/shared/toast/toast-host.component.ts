import { Component } from '@angular/core';
import { ToastService } from './toast.service';
import { ToastTone } from './toast.model';

@Component({
  selector: 'app-toast-host',
  standalone: true,
  templateUrl: './toast-host.component.html',
  styleUrl: './toast-host.component.scss'
})
export class ToastHostComponent {
  constructor(readonly toast: ToastService) {}

  iconClass(tone: ToastTone): string {
    switch (tone) {
      case 'success':
        return 'bi-check-circle-fill';
      case 'warning':
        return 'bi-exclamation-triangle-fill';
      case 'danger':
        return 'bi-x-circle-fill';
      default:
        return 'bi-info-circle-fill';
    }
  }
}
