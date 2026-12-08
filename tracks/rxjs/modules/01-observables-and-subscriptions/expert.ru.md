---
title: "01 · Observable и подписки: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 01-observables-and-subscriptions
part: 1
tags: [rxjs, observables, subscriptions, reactive-programming]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 01 · Observable и подписки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Контракт уведомлений

Последовательность уведомлений описывается как `next*(error|complete)?`.

```ts
import { Observable } from 'rxjs';

new Observable<number>((subscriber) => {
  subscriber.error(new Error('first'));
  subscriber.next(1);
  subscriber.complete();
  subscriber.error(new Error('second'));
}).subscribe({
  next: (v) => console.log('next', v),
  error: (e: Error) => console.log('error', e.message),
  complete: () => console.log('complete'),
});
```

```text
error first
```

`Subscriber`, который получает производитель, — это обёртка над вашим наблюдателем: она соблюдает контракт и связана с подпиской.

## Справочник

| Конструкция | Смысл |
|---|---|
| `subscribe(fn)` | только `next` |
| `subscribe({ next, error, complete })` | наблюдатель, любые поля необязательны |
| `subscribe()` | только запустить |
| `subscription.unsubscribe()` | отменить и освободить |
| `subscription.add(x)` | освободить `x` вместе с этой подпиской |
| `subscriber.closed` | подписка уже закрыта |
| `firstValueFrom`, `lastValueFrom` | первый или последний элемент как промис |
| `from(promise)` | промис или итерируемое как поток |

Форма `subscribe(next, error, complete)` с тремя функциями объявлена устаревшей в RxJS 7; `toPromise()` тоже.

## Подвохи

- Забытая отписка от бесконечного потока — утечка памяти и лишние эффекты.
- `const sub = source$.subscribe(() => sub.unsubscribe())` падает, если значение приходит синхронно: `sub` ещё не присвоен. Используйте `take`.
- Запрос, обёрнутый в `from(fetch(url))`, уже отправлен: ленивым его делает `defer`.
- Отписка от `from(promise)` не отменяет сам промис.
- `async`-функция в `next` не задерживает следующее значение, а её ошибки не попадают в `error`.
- Исключение в обработчике `next` не превращается в уведомление `error` этой подписки.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какие уведомления получает наблюдатель?</summary>

`next`, `error`, `complete`.

→ [основы](basics.ru.md#observable-и-observer)

</details>

<details><summary>2. Что значит холодный поток?</summary>

Каждая подписка запускает свой производитель.

→ [основы](basics.ru.md#ленивость)

</details>

<details><summary>3. Всегда ли `Observable` асинхронен?</summary>

Нет.

→ [основы](basics.ru.md#синхронно-или-асинхронно)

</details>

<details><summary>4. Как освободить ресурс?</summary>

Вернуть функцию очистки.

→ [основы](basics.ru.md#отписка)

</details>

<details><summary>5. Когда выполняется teardown?</summary>

После завершения, ошибки или отписки.

→ [продвинутая](advanced.ru.md#когда-выполняется-teardown)

</details>

<details><summary>6. Прерывает ли отписка синхронный цикл?</summary>

Нет, нужна проверка `closed`.

→ [продвинутая](advanced.ru.md#как-остановить-синхронный-производитель)

</details>

<details><summary>7. Главное отличие от `Promise`?</summary>

Ленивость, много значений, отмена.

→ [продвинутая](advanced.ru.md#observable-и-promise)

</details>

<details><summary>8. Что будет с `firstValueFrom(EMPTY)`?</summary>

Отклонение `EmptyError`.

→ [продвинутая](advanced.ru.md#переход-между-ними)

</details>

<details><summary>9. Куда попадает ошибка без обработчика?</summary>

Выбрасывается асинхронно.

→ [продвинутая](advanced.ru.md#необработанные-ошибки)

</details>

<details><summary>10. Может ли быть `next` после `error`?</summary>

Нет.

→ [эксперт](expert.ru.md#контракт-уведомлений)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [Замыкания в JavaScript](../../../javascript/modules/10-closures-and-functional/overview.ru.md)
- [Асинхронность в JavaScript](../../../javascript/modules/12-promises-and-async-await/overview.ru.md)

## Источники

- [RxJS: Observable](https://rxjs.dev/guide/observable)
- [RxJS: Observer](https://rxjs.dev/guide/observer)
- [RxJS: Subscription](https://rxjs.dev/guide/subscription)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
- [Deprecated subscribe arguments](https://rxjs.dev/deprecations/subscribe-arguments)
- [Deprecated toPromise](https://rxjs.dev/deprecations/to-promise)
