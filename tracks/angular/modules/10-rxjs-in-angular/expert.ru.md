---
title: "10 · RxJS в Angular: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 10-rxjs-in-angular
part: 2
tags: [angular, rxjs, signals, interop]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# 10 · RxJS в Angular: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## rxResource

```ts
import { ApplicationRef, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { map, throwError, timer } from 'rxjs';

const settle = () => TestBed.inject(ApplicationRef).whenStable();
const id = signal(1);

const item = TestBed.runInInjectionContext(() =>
  rxResource({
    params: () => id(),
    stream: ({ params }) =>
      params > 0 ? timer(5).pipe(map(() => `item ${params}`)) : throwError(() => new Error('bad id')),
  }),
);

TestBed.tick();
await settle();
console.log(item.status(), item.value());

id.set(-1);
TestBed.tick();
await settle();
console.log(item.status(), item.hasValue(), item.error()?.message);
```

```text
resolved item 1
error false bad id
```

## Одна подписка на всех

```ts
import { inject, Service } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { TestBed } from '@angular/core/testing';
import { defer, of } from 'rxjs';

let subscriptions = 0;

@Service()
class Config {
  private readonly source$ = defer(() => {
    subscriptions += 1;
    return of('dark');
  });

  // One signal in the service, not one toSignal per consumer.
  readonly theme = toSignal(this.source$, { requireSync: true });
}

const a = TestBed.runInInjectionContext(() => inject(Config).theme());
const b = TestBed.runInInjectionContext(() => inject(Config).theme());
console.log(a, b, 'subscriptions:', subscriptions);
```

```text
dark dark subscriptions: 1
```

## Справочник

| API | Пакет | Назначение |
|---|---|---|
| `toSignal` | `@angular/core/rxjs-interop` | поток в сигнал |
| `toObservable` | там же | сигнал в поток |
| `takeUntilDestroyed` | там же | отписка при уничтожении |
| `outputFromObservable`, `outputToObservable` | там же | выходы компонента |
| `rxResource` | там же | ресурс из `Observable` |
| `resource` | `@angular/core` | ресурс из `Promise` |
| `httpResource` | `@angular/common/http` | ресурс из HTTP |

| Параметр `toSignal` | Смысл |
|---|---|
| `initialValue` | значение до первой эмиссии |
| `requireSync` | поток обязан выдать значение сразу |
| `injector` | вызвать вне контекста |
| `manualCleanup` | не отписываться автоматически |
| `equal` | своё сравнение |

| `status` ресурса | Когда |
|---|---|
| `idle` | `params` вернул `undefined` |
| `loading` | загрузка из-за новых параметров |
| `reloading` | после `reload()`, значение сохраняется |
| `resolved` | загружено |
| `error` | ошибка; чтение `value()` бросает |
| `local` | значение задано `set` или `update` |

Кроме `loader` у `resource` есть `stream` — для источников с несколькими значениями. Про выходы компонента см. [модуль 04](../04-component-interaction/expert.ru.md).

> ⚠️ Проверить: 

## Подвохи

- `toSignal` в методе или `computed` создаёт новую подписку при каждом вызове.
- Два `async` на один холодный поток — два запроса.
- `toObservable` не выдаёт каждое промежуточное значение сигнала.
- `takeUntilDestroyed()` без аргумента работает только в контексте внедрения.
- Ошибка без `catchError` проявится при чтении сигнала, то есть в шаблоне.
- Сигнал, прочитанный в `loader`, не отслеживается: передавайте через `params`.
- `resource` — для чтения; запись выполняйте обычным вызовом.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Когда `toSignal` подписывается?</summary>

Сразу.

→ [основы](basics.ru.md#tosignal)

</details>

<details><summary>2. Чему равен сигнал до первой эмиссии?</summary>

`undefined` или `initialValue`.

→ [основы](basics.ru.md#начальное-значение)

</details>

<details><summary>3. Сколько подписок у двух `async`?</summary>

Две.

→ [основы](basics.ru.md#async-в-шаблоне)

</details>

<details><summary>4. Когда отписывает `takeUntilDestroyed`?</summary>

При уничтожении.

→ [основы](basics.ru.md#takeuntildestroyed)

</details>

<details><summary>5. Увидит ли подписчик `toObservable` все значения?</summary>

Нет.

→ [продвинутая](advanced.ru.md#toobservable)

</details>

<details><summary>6. Где проявится ошибка потока?</summary>

При чтении сигнала.

→ [продвинутая](advanced.ru.md#ошибки-в-tosignal)

</details>

<details><summary>7. Что требует `requireSync`?</summary>

Синхронной эмиссии.

→ [продвинутая](advanced.ru.md#requiresync)

</details>

<details><summary>8. Что делает `abortSignal`?</summary>

Сообщает об отмене загрузки.

→ [продвинутая](advanced.ru.md#resource)

</details>

<details><summary>9. Чем `rxResource` отличается от `resource`?</summary>

`stream` возвращает `Observable`.

→ [эксперт](expert.ru.md#rxresource)

</details>

<details><summary>10. Где создавать общий сигнал из потока?</summary>

В сервисе.

→ [эксперт](expert.ru.md#одна-подписка-на-всех)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [08 · HTTP](../../modules/08-http/overview.ru.md)
- [RxJS: операторы высшего порядка](../../../rxjs/modules/06-higher-order-mapping/overview.ru.md)
- [RxJS: паттерны и подвохи](../../../rxjs/modules/12-patterns-and-pitfalls/overview.ru.md)

## Источники

- [RxJS interop](https://angular.dev/ecosystem/rxjs-interop)
- [Output interop](https://angular.dev/ecosystem/rxjs-interop/output-interop)
- [takeUntilDestroyed](https://angular.dev/ecosystem/rxjs-interop/take-until-destroyed)
- [Resource](https://angular.dev/guide/signals/resource)
