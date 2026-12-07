---
title: "Упражнения: 01 · Observable и подписки"
lang: ru
track: rxjs
kind: module
doc: exercises
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Упражнения: 01 · Observable и подписки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены `tsc --strict` и запуском.

## 1. Свой of

**Задача:** напишите функцию `fromArray`, отдающую элементы массива и завершающуюся.

**Ожидаемый результат:** `1 2 3 done`.

<details><summary>Подсказка</summary>

Цикл и `complete` внутри `new Observable`.

</details>

<details><summary>Решение</summary>

```ts
import { Observable } from 'rxjs';

function fromArray<T>(items: readonly T[]): Observable<T> {
  return new Observable<T>((subscriber) => {
    for (const item of items) {
      if (subscriber.closed) return;
      subscriber.next(item);
    }
    subscriber.complete();
  });
}

const seen: string[] = [];
fromArray([1, 2, 3]).subscribe({
  next: (v) => seen.push(String(v)),
  complete: () => seen.push('done'),
});
console.log(seen.join(' '));
```

```text
1 2 3 done
```

</details>

## 2. Поток из событий

**Задача:** оберните `EventTarget` в `Observable` с корректным удалением слушателя.

**Ожидаемый результат:** Получено одно событие, второе — нет.

<details><summary>Подсказка</summary>

`addEventListener` и `removeEventListener` в teardown.

</details>

<details><summary>Решение</summary>

```ts
import { Observable } from 'rxjs';

function listen(target: EventTarget, type: string): Observable<Event> {
  return new Observable<Event>((subscriber) => {
    const handler = (event: Event) => subscriber.next(event);
    target.addEventListener(type, handler);
    return () => target.removeEventListener(type, handler);
  });
}

const target = new EventTarget();
let received = 0;
const subscription = listen(target, 'ping').subscribe(() => (received += 1));
target.dispatchEvent(new Event('ping'));
subscription.unsubscribe();
target.dispatchEvent(new Event('ping'));
console.log('received', received);
```

```text
received 1
```

</details>

## 3. Таймер с отменой

**Задача:** напишите `after(ms)`, отдающий одно значение через `ms` и снимающий таймер при отписке.

**Ожидаемый результат:** Только `fast`.

<details><summary>Подсказка</summary>

`setTimeout` и `clearTimeout`.

</details>

<details><summary>Решение</summary>

```ts
import { Observable } from 'rxjs';

function after(ms: number): Observable<void> {
  return new Observable<void>((subscriber) => {
    const id = setTimeout(() => {
      subscriber.next();
      subscriber.complete();
    }, ms);
    return () => clearTimeout(id);
  });
}

after(10).subscribe(() => console.log('fast'));
after(10_000).subscribe(() => console.log('slow')).unsubscribe();
```

```text
fast
```

</details>
