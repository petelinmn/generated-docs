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
updated: 2026-12-24
---

# 10 · RxJS в Angular: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 08](../08-http/basics.ru.md) запросы возвращали потоки, а в [модуле 03](../03-signals/basics.ru.md) состояние жило в сигналах. Здесь они соединяются: потоки показывают в шаблоне и закрывают подписки вовремя. К концу модуля читатель умеет:

- превращать поток в сигнал через `toSignal` и сигнал в поток через `toObservable`;
- выводить поток в шаблоне через `async` и знать, почему `as` экономит подписки;
- закрывать подписки через `takeUntilDestroyed`.

## Модель: переходник между двумя розетками

Сигнал и Observable — два вида «розеток»: у сигнала всегда есть текущее значение, и он удобен шаблону, а Observable — поток значений во времени с операторами `debounceTime`, `switchMap` и другими ([RxJS](../../../rxjs/overview.ru.md)). **Мост** (interop) — переходник между ними: `toSignal` подписывается на поток и хранит последнее значение, `toObservable` посылает изменения сигнала в поток. Подписка закрывается вместе с компонентом: мост берёт `DestroyRef` — «ручку» уничтожения компонента.

```mermaid
flowchart LR
  Q["query (signal)"] -->|toObservable| O["debounce, switchMap"]
  O -->|toSignal| R["results (signal)"]
  R --> T["template"]
  D["component destroyed"] -.->|"unsubscribe"| O
```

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

## Сценарий: поиск товаров по мере ввода

Строка поиска хранится в сигнале. Мост `toObservable` превращает его в поток, где работают `debounceTime`, `distinctUntilChanged` и `switchMap` (см. [RxJS](../../../rxjs/modules/06-higher-order-mapping/basics.ru.md)), а `toSignal` возвращает результат в сигнал для шаблона. Сервер заменён функцией с задержкой 30 мс.

```ts
import { Component, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { debounceTime, distinctUntilChanged, map, Observable, switchMap, timer } from 'rxjs';
import { render, html } from './harness';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));
const searches: string[] = [];

// A fake server: answers 30 ms after the request
const searchApi = (query: string): Observable<string[]> => {
  searches.push(query);
  return timer(30).pipe(map(() => ['Green tea', 'Black tea', 'Jam'].filter((p) => p.toLowerCase().includes(query))));
};

@Component({
  selector: 'app-search',
  template: `
    <input (input)="query.set($any($event.target).value)" />
    <p>{{ results().length }} found: {{ results().join(', ') }}</p>
  `,
})
class Search {
  protected readonly query = signal('');
  // signal -> stream -> operators -> signal
  protected readonly results = toSignal(
    toObservable(this.query).pipe(
      debounceTime(50),
      distinctUntilChanged(),
      switchMap((q) => (q.length < 2 ? [[]] : searchApi(q))),
    ),
    { initialValue: [] as string[] },
  );
}

const fixture = await render(Search);
const input = (fixture.nativeElement as HTMLElement).querySelector('input')!;
const type = (value: string) => {
  input.value = value;
  input.dispatchEvent(new Event('input'));
};

for (const text of ['t', 'te', 'tea']) {   // fast typing: 10 ms between keys
  type(text);
  await sleep(10);
}
await sleep(200);                           // the debounce and the answer
await fixture.whenStable();
console.log('searches sent:', JSON.stringify(searches));
console.log(html(fixture).match(/<p>.*<\/p>/)![0]);

fixture.destroy();                          // toSignal unsubscribes with the component
type('jam');
await sleep(120);
console.log('searches after destroy:', JSON.stringify(searches));

```

```text
searches sent: ["tea"]
<p>2 found: Green tea, Black tea</p>
searches after destroy: ["tea"]
```

### Разбор

- Три нажатия подряд (`t`, `te`, `tea`) с паузами по 10 мс превратились в один запрос `["tea"]`: `debounceTime(50)` ждёт паузы, и промежуточные значения не доходят до сервера.
- Запрос по `t` не отправлялся и из-за условия `q.length < 2`: короткая строка даёт пустой результат без сервера.
- `toSignal` положил ответ в `results`, и шаблон вывел `2 found: Green tea, Black tea`.
- После `fixture.destroy()` подписка закрыта: ввод `jam` не вызвал запроса, а список `searches` остался прежним. Отписывать вручную не пришлось.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| вывести поток в шаблоне | `toSignal` или `async` | ручной `subscribe` с полем |
| поиск по мере ввода, повторные попытки, объединение потоков | поток с операторами внутри моста | цикл на таймерах |
| подписка в сервисе или компоненте на события | `takeUntilDestroyed` | список подписок и `ngOnDestroy` |
| простая производная от сигнала | `computed` ([модуль 03](../03-signals/basics.ru.md)) | мост туда и обратно |
| одноразовый запрос и ответ | `httpResource` или `HttpClient` с `toSignal` | поток с операторами |

Сравнение с аналогами: Мост нужен только там, где поток действительно необходим: для времени (debounce), отмены (`switchMap`) и объединения. Везде, где достаточно значения, сигнал проще. В [React](../../../react/modules/06-effects/basics.ru.md) отписку возвращают из эффекта, в Angular она привязана к `DestroyRef`. Подробности о операторах — в [RxJS](../../../rxjs/modules/12-patterns-and-pitfalls/basics.ru.md).

## Попробуйте сами

1. Что выведет сценарий, если убрать `debounceTime(50)`?
2. Почему каждый `| async` в шаблоне — отдельная подписка?
3. Что случится, если вызвать `takeUntilDestroyed()` без аргумента в обычном методе?

<details>
<summary>Ответы</summary>

1. Запросов может стать больше: к `tea` добавятся запросы по промежуточным значениям длиной от двух символов (например `te`), а `switchMap` отменит предыдущий запрос, когда придёт следующий. Обращений к серверу станет больше, чем нужно.
2. `async` подписывается на Observable сам; два `async` — две подписки и два запроса, если поток холодный (см. «`async` в шаблоне»). Результат сохраняют через `as`.
3. Ошибка `NG0203`: вне контекста внедрения нет `DestroyRef`; нужно передать его явно (разделы «`takeUntilDestroyed`» и «Вне контекста внедрения»).

</details>

## Итоги

- `toSignal` превращает поток в сигнал; нужны `initialValue` или `requireSync`, иначе до первого значения будет `undefined`.
- `toObservable` отправляет изменения сигнала в поток; значения проходят через проверку изменений, а не синхронно.
- Каждый `async` — отдельная подписка; результат сохраняют через `as`.
- `takeUntilDestroyed()` закрывает подписку с компонентом; вне контекста внедрения нужен `DestroyRef`.
- Поток берут, когда нужны время, отмена или объединение; в остальном хватает сигналов.

**Дальше:** значения собраны, и приложение растёт: как хранить общее состояние, чтобы оно не расползалось по компонентам, — в [модуле 11](../11-state-management/basics.ru.md).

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
