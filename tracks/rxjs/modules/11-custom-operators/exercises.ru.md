---
title: "Упражнения: 11 · Свои операторы и устройство"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 11-custom-operators
part: 3
tags: [rxjs, operators, internals, backpressure]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 11 · Свои операторы и устройство

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Оператор статистики

**Задача:** `stats()` выдаёт при завершении количество, минимум и максимум.

**Ожидаемый результат:** `3 1 9`.

<details><summary>Подсказка</summary>

`reduce`.

</details>

<details><summary>Решение</summary>

```ts
import { from, type OperatorFunction, reduce } from 'rxjs';

type Stats = { count: number; min: number; max: number };

const stats = (): OperatorFunction<number, Stats> =>
  reduce((s: Stats, x: number) => ({ count: s.count + 1, min: Math.min(s.min, x), max: Math.max(s.max, x) }), {
    count: 0,
    min: Infinity,
    max: -Infinity,
  });

from([5, 1, 9])
  .pipe(stats())
  .subscribe((s) => console.log(s.count, s.min, s.max));
```

```text
3 1 9
```

</details>

## 2. Каждое N-е

**Задача:** `every(n)` пропускает каждое n-е значение; две подписки считают независимо.

**Ожидаемый результат:** `3,6` дважды.

<details><summary>Подсказка</summary>

`filter` с индексом.

</details>

<details><summary>Решение</summary>

```ts
import { filter, type MonoTypeOperatorFunction, range, toArray } from 'rxjs';

// The index argument of filter is already counted per subscription.
const every = <T>(n: number): MonoTypeOperatorFunction<T> => filter((_value, index) => (index + 1) % n === 0);

const result$ = range(1, 7).pipe(every(3), toArray());
result$.subscribe((v) => console.log(v.join()));
result$.subscribe((v) => console.log(v.join()));
```

```text
3,6
3,6
```

</details>

## 3. Источник из колбэков

**Задача:** оберните API с `on` и `off` в `Observable` без утечки обработчиков.

**Ожидаемый результат:** `a`, затем `listeners: 0`.

<details><summary>Подсказка</summary>

Верните функцию, вызывающую `off`.

</details>

<details><summary>Решение</summary>

```ts
import { Observable } from 'rxjs';

class Emitter {
  readonly handlers = new Set<(v: string) => void>();
  on(h: (v: string) => void) {
    this.handlers.add(h);
  }
  off(h: (v: string) => void) {
    this.handlers.delete(h);
  }
  emit(v: string) {
    this.handlers.forEach((h) => h(v));
  }
}

const listen = (emitter: Emitter) =>
  new Observable<string>((subscriber) => {
    const handler = (v: string) => subscriber.next(v);
    emitter.on(handler);
    return () => emitter.off(handler);
  });

const emitter = new Emitter();
const subscription = listen(emitter).subscribe((v) => console.log(v));
emitter.emit('a');
subscription.unsubscribe();
emitter.emit('b');
console.log('listeners:', emitter.handlers.size);
```

```text
a
listeners: 0
```

</details>
