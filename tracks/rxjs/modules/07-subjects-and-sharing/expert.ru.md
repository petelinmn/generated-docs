---
title: "07 · Subject и разделение потока: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 07 · Subject и разделение потока: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## connectable

```ts
import { connectable, of, Subject } from 'rxjs';

const source$ = connectable(of(1, 2), { connector: () => new Subject<number>() });

source$.subscribe((v) => console.log('A', v));
source$.subscribe((v) => console.log('B', v));
console.log('connecting');
source$.connect();
```

```text
connecting
A 1
B 1
A 2
B 2
```

## Синхронный источник и share

```ts
import { of, share } from 'rxjs';

const shared$ = of(1, 2).pipe(share());

// A synchronous source finishes before the second subscriber arrives.
shared$.subscribe((v) => console.log('A', v));
shared$.subscribe((v) => console.log('B', v));
```

```text
A 1
A 2
B 1
B 2
```

После завершения `share` сбрасывается, и `B` запускает источник заново. Разделение не произошло.

## shareReplay и ошибка

```ts
import { defer, of, shareReplay, throwError } from 'rxjs';

let attempts = 0;
const request$ = defer(() => {
  attempts += 1;
  console.log('request', attempts);
  return attempts === 1 ? throwError(() => new Error('offline')) : of('data');
});
const cached$ = request$.pipe(shareReplay({ bufferSize: 1, refCount: false }));

const print = { next: (v: string) => console.log(v), error: (e: Error) => console.log('error:', e.message) };
cached$.subscribe(print);
cached$.subscribe(print); // the error is not cached
cached$.subscribe(print); // the success is
```

```text
request 1
error: offline
request 2
data
data
```

## Закрытый Subject

```ts
import { BehaviorSubject } from 'rxjs';

const subject = new BehaviorSubject(1);
const readOnly$ = subject.asObservable();

console.log('next' in subject, 'next' in readOnly$);
subject.unsubscribe();
try {
  subject.next(2);
} catch (e) {
  console.log((e as Error).name);
}
```

```text
true false
ObjectUnsubscribedError
```

## Справочник share

| Настройка `share` | По умолчанию | Смысл |
|---|---|---|
| `connector` | `() => new Subject()` | какой `Subject` раздаёт значения |
| `resetOnError` | `true` | после ошибки начать заново |
| `resetOnComplete` | `true` | после завершения начать заново |
| `resetOnRefCountZero` | `true` | отписаться от источника без подписчиков |

Каждый `reset…` принимает `true`, `false` или функцию, возвращающую поток-сигнал для отложенного сброса.

`shareReplay({ bufferSize, windowTime, refCount })` соответствует `share` с `ReplaySubject`, `resetOnError: true`, `resetOnComplete: false` и `resetOnRefCountZero: refCount`. Без аргументов размер буфера не ограничен, а `refCount` равен `false`.

Операторы `multicast`, `publish`, `publishReplay`, `refCount` объявлены устаревшими: вместо них `connectable`, `connect` и `share`.

> ⚠️ Проверить: 

## Подвохи

- `shareReplay(1)` над `interval` или WebSocket работает после ухода всех подписчиков.
- `Subject`, отданный наружу, позволяет любому вызвать `next`, `error` или `complete`.
- Подписка на `Subject` после `next` пропускает значение — частая причина «событие не пришло».
- `Subject.error` делает его непригодным: новые подписчики получат ту же ошибку.
- `share` в новом `pipe` на каждый вызов метода ничего не разделяет: сохраняйте результат в поле.
- Подписка `source$.subscribe(subject)` передаёт и `error`, и `complete`.
- Изменение объекта внутри `BehaviorSubject` без `next` никого не уведомит.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Сколько раз запустится холодный производитель при двух подписках?</summary>

Два.

→ [основы](basics.ru.md#холодный-источник)

</details>

<details><summary>2. Получит ли новый подписчик `Subject` прошлые значения?</summary>

Нет.

→ [основы](basics.ru.md#subject)

</details>

<details><summary>3. Что требует конструктор `BehaviorSubject`?</summary>

Начальное значение.

→ [основы](basics.ru.md#behaviorsubject)

</details>

<details><summary>4. Зачем `asObservable`?</summary>

Скрыть `next`.

→ [основы](basics.ru.md#инкапсуляция)

</details>

<details><summary>5. Что получит опоздавший подписчик `share`?</summary>

Только новые значения.

→ [продвинутая](advanced.ru.md#share)

</details>

<details><summary>6. Что делает `share`, когда подписчиков нет?</summary>

Отписывается от источника.

→ [продвинутая](advanced.ru.md#когда-подписчиков-не-осталось)

</details>

<details><summary>7. Чем опасен `refCount: false` над бесконечным источником?</summary>

Утечкой.

→ [продвинутая](advanced.ru.md#sharereplay-без-refcount)

</details>

<details><summary>8. Когда `connectable` начинает работу?</summary>

При `connect()`.

→ [эксперт](expert.ru.md#connectable)

</details>

<details><summary>9. Почему `of(...).pipe(share())` не разделяется?</summary>

Завершается до второй подписки.

→ [эксперт](expert.ru.md#синхронный-источник-и-share)

</details>

<details><summary>10. Кэширует ли `shareReplay` ошибку?</summary>

Нет, следующий подписчик повторит запрос.

→ [эксперт](expert.ru.md#sharereplay-и-ошибка)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [Замыкания](../../../javascript/modules/10-closures-and-functional/overview.ru.md)

## Источники

- [Руководство по Subject](https://rxjs.dev/guide/subject)
- [share](https://rxjs.dev/api/operators/share)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [connectable](https://rxjs.dev/api/index/function/connectable)
- [BehaviorSubject](https://rxjs.dev/api/index/class/BehaviorSubject)
