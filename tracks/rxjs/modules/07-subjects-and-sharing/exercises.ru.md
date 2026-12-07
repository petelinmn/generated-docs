---
title: "Упражнения: 07 · Subject и разделение потока"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 07 · Subject и разделение потока

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Шина событий

**Задача:** типизированная шина: `emit` и подписка по типу события.

**Ожидаемый результат:** Получен только `login ann`.

<details><summary>Подсказка</summary>

`Subject` и `filter`.

</details>

<details><summary>Решение</summary>

```ts
import { filter, Subject } from 'rxjs';

type Event = { type: 'login'; user: string } | { type: 'logout' };

const events = new Subject<Event>();
events
  .pipe(filter((e): e is Extract<Event, { type: 'login' }> => e.type === 'login'))
  .subscribe((e) => console.log(e.type, e.user));

events.next({ type: 'logout' });
events.next({ type: 'login', user: 'ann' });
```

```text
login ann
```

</details>

## 2. Кэш запроса

**Задача:** три подписчика — один запрос.

**Ожидаемый результат:** `request` один раз и три `config`.

<details><summary>Подсказка</summary>

`shareReplay`.

</details>

<details><summary>Решение</summary>

```ts
import { defer, of, shareReplay } from 'rxjs';

const config$ = defer(() => {
  console.log('request');
  return of('config');
}).pipe(shareReplay({ bufferSize: 1, refCount: false }));

for (let i = 0; i < 3; i++) config$.subscribe((v) => console.log(v));
```

```text
request
config
config
config
```

</details>

## 3. Счётчик с состоянием

**Задача:** класс с `increment`, `reset` и потоком значения только для чтения.

**Ожидаемый результат:** `0 1 2 0`.

<details><summary>Подсказка</summary>

Приватный `BehaviorSubject`.

</details>

<details><summary>Решение</summary>

```ts
import { BehaviorSubject } from 'rxjs';

class Counter {
  readonly #state = new BehaviorSubject(0);
  readonly value$ = this.#state.asObservable();

  increment(): void {
    this.#state.next(this.#state.value + 1);
  }

  reset(): void {
    this.#state.next(0);
  }
}

const counter = new Counter();
const seen: number[] = [];
counter.value$.subscribe((v) => seen.push(v));
counter.increment();
counter.increment();
counter.reset();
console.log(seen.join(' '));
```

```text
0 1 2 0
```

</details>
