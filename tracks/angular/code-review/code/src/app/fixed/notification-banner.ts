import { ChangeDetectionStrategy, Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { Message, MessageService } from '../shared/contracts';

@Component({
  selector: 'app-banner',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <p class="unread">Unread: {{ unread() }}</p>
    @for (message of messages(); track message.id) {
      <div class="message">{{ message.text }}</div>
    }
  `,
})
export class Banner {
  private readonly service = inject(MessageService);
  readonly messages = signal<Message[]>([]);
  readonly unread = computed(() => this.messages().filter((message) => !message.read).length);

  constructor() {
    this.refresh();
    const timer = setInterval(() => this.refresh(), 30_000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  markRead(id: number) {
    this.messages.update((list) => list.map((m) => (m.id === id ? { ...m, read: true } : m)));
  }

  refresh() {
    this.service.load().subscribe((list) => this.messages.set(list));
  }
}
