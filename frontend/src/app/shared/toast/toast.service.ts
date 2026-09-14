import { Injectable, signal } from '@angular/core';
import { ToastMessage, ToastTone } from './toast.model';

@Injectable({ providedIn: 'root' })
export class ToastService {
  private nextId = 1;
  private readonly timers = new Map<number, ReturnType<typeof setTimeout>>();

  readonly messages = signal<ToastMessage[]>([]);

  success(title: string, detail?: string, durationMs = 4200): void {
    this.show('success', title, detail, durationMs);
  }

  warning(title: string, detail?: string, durationMs = 5200): void {
    this.show('warning', title, detail, durationMs);
  }

  danger(title: string, detail?: string, durationMs = 6000): void {
    this.show('danger', title, detail, durationMs);
  }

  info(title: string, detail?: string, durationMs = 4200): void {
    this.show('info', title, detail, durationMs);
  }

  dismiss(id: number): void {
    const timer = this.timers.get(id);
    if (timer) {
      clearTimeout(timer);
      this.timers.delete(id);
    }
    this.messages.update((items) => items.filter((item) => item.id !== id));
  }

  private show(tone: ToastTone, title: string, detail?: string, durationMs = 4200): void {
    const id = this.nextId++;
    const message: ToastMessage = { id, tone, title, detail, durationMs };
    this.messages.update((items) => [...items, message]);

    if (durationMs > 0) {
      const timer = setTimeout(() => this.dismiss(id), durationMs);
      this.timers.set(id, timer);
    }
  }
}
