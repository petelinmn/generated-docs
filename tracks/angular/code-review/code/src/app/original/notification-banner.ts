import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { Message, MessageService } from '../shared/contracts';

@Component({
  selector: 'app-banner',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <p class="unread">Unread: {{ unread() }}</p>
    @for (message of messages(); track message.id) {
      <div class="message" [innerHTML]="html(message)"></div>
    }
  `,
})
export class Banner {
  private readonly sanitizer = inject(DomSanitizer);
  private readonly service = inject(MessageService);
  readonly messages = signal<Message[]>([]);

  constructor() {
    this.refresh();
    setInterval(() => this.refresh(), 30_000);
  }

  unread() {
    return this.messages().filter((message) => !message.read).length;
  }

  html(message: Message) {
    return this.sanitizer.bypassSecurityTrustHtml(message.text);
  }

  markRead(id: number) {
    const message = this.messages().find((m) => m.id === id);
    if (message) {
      message.read = true;
    }
  }

  refresh() {
    this.service.load().subscribe((list) => this.messages.set(list));
  }
}
