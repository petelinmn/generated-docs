---
title: "03 · A notification banner"
lang: en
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


# 03 · A notification banner 🔴

🌐 [Русский](03-notification-banner.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A banner shows messages. The message service (unchanged) is written by another team:

```ts
export interface Message { id: number; text: string; read: boolean }

export abstract class MessageService {
  abstract load(): Observable<Message[]>;
}
```

Requirements:

- A message text is shown as **plain text**: users write them.
- The list is refreshed every 30 seconds; after the banner is removed the refreshing stops.
- `markRead(id)` is called from outside; the "Unread: N" label updates.

## Code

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

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 22 · blocker · the timer is never stopped**

After the component is removed the interval keeps calling `refresh`: requests go on, a reference to the component is retained and every new instance adds one more timer. Keep the id and clear it through `DestroyRef.onDestroy`.

**PR comment:** "Blocker: a leaked timer, use `DestroyRef`"

</details>

<details><summary>Problem 2</summary>

**Line 30 · blocker · `bypassSecurityTrustHtml` on user text (XSS)**

By default Angular sanitizes a value bound to `[innerHTML]`; `bypassSecurityTrustHtml` turns the protection off and a text `<img onerror=…>` becomes a live element with a script. The sanitizer may be bypassed only for trusted HTML of your own; a message text is shown with the interpolation `{{ message.text }}`, which is escaped.

**PR comment:** "Blocker: XSS, use interpolation"

</details>

<details><summary>Problem 3</summary>

**Line 36 · important · mutating an object inside a signal**

The message is changed in place and the `messages` signal gets no new value: the `OnPush` template is not refreshed and the label stays as it was. Create a new object and a new array (`update` with `map`) and make the derived value a `computed`.

**PR comment:** "Use `update` with a new object, and a `computed`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 41.** A subscription without unsubscribing is acceptable here: `load()` is a request with one value that completes by itself. Endless streams need `takeUntilDestroyed` or `toSignal`.

</details>

<details><summary>Comments that do not count</summary>

Polling on a timer can be replaced by a `timer(0, 30_000)` stream with `switchMap`, which unsubscribes by itself and does not overlap requests. A load failure during a refresh is not handled.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/src/app/fixed/notification-banner.ts](code/src/app/fixed/notification-banner.ts), [code/src/app/tests/notification-banner.spec.ts](code/src/app/tests/notification-banner.spec.ts).

```bash
cd tracks/angular/code-review/code
npm test -- --include src/app/tests/notification-banner.spec.ts
```

</details>

<details><summary>Related materials</summary>

- [18 · Security](../modules/18-security/overview.en.md)
- [03 · Signals](../modules/03-signals/overview.en.md)
- [12 · Change detection](../modules/12-change-detection/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Security: sanitization and trusting values](https://angular.dev/best-practices/security#sanitization-and-security-contexts)
- [DestroyRef](https://angular.dev/api/core/DestroyRef)
- [Signals: computed](https://angular.dev/guide/signals#computed-signals)

</details>
