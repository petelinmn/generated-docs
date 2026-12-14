---
title: "10 · RxJS в Angular: базовая теория"
lang: ru
track: angular
kind: module
doc: basics
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS в Angular: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Показываем поток и вовремя отписываемся.

## toSignal

```ts
import { Component } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { render, html } from './harness';
import { BehaviorSubject, map } from 'rxjs';

const price$ = new BehaviorSubject(10);

@Component({ selector: 'app-price', template: `{{ label() }}` })
class Price {
  protected readonly label = toSignal(price$.pipe(map((p) => `${p} EUR`)), { requireSync: true });
}

const fixture = await render(Price);
console.log(html(fixture), price$.observed);
price$.next(12);
await fixture.whenStable();
console.log(html(fixture));
fixture.destroy();
console.log('subscribed after destroy:', price$.observed);
```

```text
10 EUR true
12 EUR
subscribed after destroy: false
```

## Начальное значение

```ts
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Observable, Subject } from 'rxjs';

const messages$ = new Subject<string>();
const lazy$ = new Observable<string>((subscriber) => {
  console.log('subscribed at once');
  messages$.subscribe(subscriber);
});

TestBed.runInInjectionContext(() => {
  const plain = toSignal(lazy$);
  const withInitial = toSignal(messages$, { initialValue: 'none' });
  console.log(plain(), withInitial());
  messages$.next('hi');
  console.log(plain(), withInitial());
  messages$.complete();
  console.log('after complete:', plain());
});
```

```text
subscribed at once
undefined none
hi hi
after complete: hi
```

Без `initialValue` и `requireSync` сигнал равен `undefined`, пока поток молчит. После завершения остаётся последнее значение.

## async в шаблоне

```ts
import { AsyncPipe } from '@angular/common';
import { Component } from '@angular/core';
import { render, html } from './harness';
import { Observable } from 'rxjs';

let requests = 0;
const user$ = new Observable<{ name: string; role: string }>((subscriber) => {
  requests += 1;
  subscriber.next({ name: 'Ann', role: 'admin' });
});

@Component({
  selector: 'app-twice',
  imports: [AsyncPipe],
  template: `{{ (user$ | async)?.name }} {{ (user$ | async)?.role }}`,
})
class Twice {
  protected readonly user$ = user$;
}

@Component({
  selector: 'app-once',
  imports: [AsyncPipe],
  template: `@if (user$ | async; as user) { {{ user.name }} {{ user.role }} }`,
})
class Once {
  protected readonly user$ = user$;
}

console.log(html(await render(Twice)), '| subscriptions:', requests);
requests = 0;
console.log(html(await render(Once)).trim(), '| subscriptions:', requests);
```

```text
Ann admin | subscriptions: 2
Ann admin | subscriptions: 1
```

Каждый `async` — отдельная подписка. Сохраните результат через `as`.

## takeUntilDestroyed

```ts
import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { Subject } from 'rxjs';

const events$ = new Subject<string>();

@Component({ selector: 'app-log', template: `` })
class Log {
  private readonly destroyRef = inject(DestroyRef);

  constructor() {
    events$.pipe(takeUntilDestroyed()).subscribe((e) => console.log('constructor got', e));
  }

  start(): void {
    // Not an injection context here: pass the DestroyRef.
    events$.pipe(takeUntilDestroyed(this.destroyRef)).subscribe((e) => console.log('method got', e));
  }
}

const fixture = TestBed.createComponent(Log);
fixture.componentInstance.start();
events$.next('one');
fixture.destroy();
events$.next('two');
console.log('observed:', events$.observed);
```

```text
constructor got one
method got one
observed: false
```

## Вне контекста внедрения

```ts
import { Component } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';

@Component({ selector: 'app-log', template: `` })
class Log {
  start(): void {
    of(1).pipe(takeUntilDestroyed()).subscribe();
  }
}

try {
  TestBed.createComponent(Log).componentInstance.start();
} catch (e) {
  console.log((e as Error).message.split(':')[0]);
}
```

```text
NG0203
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [RxJS: операторы высшего порядка](../../../rxjs/modules/06-higher-order-mapping/overview.ru.md)
- [RxJS: паттерны и подвохи](../../../rxjs/modules/12-patterns-and-pitfalls/overview.ru.md)

## Источники

- [RxJS interop](https://angular.dev/ecosystem/rxjs-interop)
- [Output interop](https://angular.dev/ecosystem/rxjs-interop/output-interop)
- [takeUntilDestroyed](https://angular.dev/ecosystem/rxjs-interop/take-until-destroyed)
- [Resource](https://angular.dev/guide/signals/resource)
