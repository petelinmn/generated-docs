---
title: "03 · Баннер уведомлений"
lang: ru
track: angular
kind: code-review
doc: task
slug: 03-notification-banner
part: 3
tags: [code-review]
versions: "Angular 22, TypeScript 6, Vitest 4"
status: draft
updated: 2026-12-16
---


# 03 · Баннер уведомлений 🔴

🌐 **Русский** · [English](03-notification-banner.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Баннер показывает сообщения. Службу сообщений (не меняется) пишет другая команда:

```ts
export interface Message { id: number; text: string; read: boolean }

export abstract class MessageService {
  abstract load(): Observable<Message[]>;
}
```

Требования:

- Текст сообщения показывается как **обычный текст**: его пишут пользователи.
- Список обновляется раз в 30 секунд; после удаления баннера обновления прекращаются.
- `markRead(id)` вызывается снаружи; надпись «Unread: N» обновляется.

## Код

`notification-banner.ts`:

```typescript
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
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 22 · блокер · таймер никогда не останавливается**

После удаления компонента интервал продолжает вызывать `refresh`: запросы идут, ссылка на компонент удерживается, каждый новый экземпляр добавляет ещё один таймер. Сохрани идентификатор и очищай через `DestroyRef.onDestroy`.

**Комментарий к PR:** «Блокер: утечка таймера, нужен `DestroyRef`»

</details>

<details><summary>Проблема 2</summary>

**Строка 30 · блокер · `bypassSecurityTrustHtml` для пользовательского текста (XSS)**

Angular по умолчанию очищает значение, привязанное к `[innerHTML]`; `bypassSecurityTrustHtml` отключает защиту, и текст `<img onerror=…>` превращается в живой элемент со скриптом. Обходить санитайзер можно только для проверенного собственного HTML, а текст сообщения выводят интерполяцией `{{ message.text }}` — она экранируется.

**Комментарий к PR:** «Блокер: XSS, нужна интерполяция»

</details>

<details><summary>Проблема 3</summary>

**Строка 36 · важно · мутация объекта внутри сигнала**

Сообщение изменяется на месте, а сигнал `messages` не получает нового значения: `OnPush`-шаблон не обновляется и надпись остаётся прежней. Создавай новый объект и новый массив (`update` с `map`), а производное значение делай через `computed`.

**Комментарий к PR:** «Нужен `update` с новым объектом и `computed`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 41.** Подписка без отписки здесь допустима: `load()` — запрос с одним значением, который завершается сам. Для бесконечных потоков нужен `takeUntilDestroyed` или `toSignal`.

</details>

<details><summary>Замечания вне счёта</summary>

Опрос по таймеру можно заменить потоком `timer(0, 30_000)` с `switchMap`, который сам отпишется и не наложит запросы друг на друга. Ошибка загрузки при обновлении не обрабатывается.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/src/app/fixed/notification-banner.ts](code/src/app/fixed/notification-banner.ts), [code/src/app/tests/notification-banner.spec.ts](code/src/app/tests/notification-banner.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/notification-banner.spec.ts
```

</details>

<details><summary>Связанные материалы</summary>

- [18 · Безопасность](../modules/18-security/overview.ru.md)
- [03 · Сигналы](../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../modules/12-change-detection/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Security: sanitization and trusting values](https://angular.dev/best-practices/security#sanitization-and-security-contexts)
- [DestroyRef](https://angular.dev/api/core/DestroyRef)
- [Signals: computed](https://angular.dev/guide/signals#computed-signals)

</details>
