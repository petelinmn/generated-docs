---
title: "02 · Создание потоков: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 02-creation
part: 1
tags: [rxjs, observables, creation-functions, events]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 02 · Создание потоков: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник функций создания

| Функция | Завершается | Ленивая | Примечание |
|---|---|---|---|
| `of(...)` | сразу | аргументы вычислены заранее | синхронно |
| `from(x)` | после последнего | промис уже запущен | массив, итерируемое, промис, async iterable |
| `range(start, count)` | да | да | второй аргумент — количество |
| `generate(...)` | по условию | да | цикл как поток |
| `fromEvent`, `fromEventPattern` | нет | слушатель при подписке | горячий источник |
| `interval(p)` | нет | да | с 0 |
| `timer(d)` | после одного | да | |
| `timer(d, p)` | нет | да | |
| `defer(f)` | как результат `f` | да | `f` на каждую подписку |
| `iif(c, a, b)` | как выбранный | условие при подписке | `a` и `b` уже созданы |
| `EMPTY`, `NEVER`, `throwError(f)` | да, нет, ошибкой | — | |
| `fromFetch`, `ajax` | после ответа | да | отменяют запрос |

## Асинхронная доставка

`scheduled` создаёт поток с указанным планировщиком (scheduler):

```ts
import { asapScheduler, asyncScheduler, from, scheduled } from 'rxjs';

scheduled([1, 2], asyncScheduler).subscribe((v) => console.log('async', v));
scheduled([1, 2], asapScheduler).subscribe((v) => console.log('asap', v));
from([1, 2]).subscribe((v) => console.log('sync', v));
```

```text
sync 1
sync 2
asap 1
asap 2
async 1
async 2
```

## Подвохи

- `of(promise)` отдаёт сам промис, а не его значение.
- `from(fetch(url))` отправляет запрос ещё до подписки и не отменяет его.
- `fromEvent` на списке узлов вешает слушателя на узлы, существующие в момент подписки.
- `interval` без `take` или отписки работает вечно.
- `range(5, 3)` — это 5, 6, 7, а не от 5 до 3.
- `throwError(new Error())` — устаревшая форма: передавайте фабрику.
- Генератор, переданный в `from`, расходуется: вторая подписка ничего не получит.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем `of([1,2])` отличается от `from([1,2])`?</summary>

Одно значение против двух.

→ [основы](basics.ru.md#of-и-from)

</details>

<details><summary>2. Когда `fromEvent` добавляет слушателя?</summary>

При подписке.

→ [основы](basics.ru.md#события)

</details>

<details><summary>3. Когда `interval(100)` отдаст первое значение?</summary>

Через 100 мс.

→ [основы](basics.ru.md#таймеры)

</details>

<details><summary>4. Чем `EMPTY` отличается от `NEVER`?</summary>

`EMPTY` завершается.

→ [основы](basics.ru.md#empty-never-throwerror-range)

</details>

<details><summary>5. Зачем `defer`?</summary>

Создавать источник при каждой подписке.

→ [продвинутая](advanced.ru.md#defer)

</details>

<details><summary>6. Что делает `bindNodeCallback` с первым аргументом колбэка?</summary>

Считает его ошибкой.

→ [продвинутая](advanced.ru.md#колбэки)

</details>

<details><summary>7. Ошибка ли для `fromFetch` ответ 500?</summary>

Нет.

→ [продвинутая](advanced.ru.md#fromfetch)

</details>

<details><summary>8. Что значит второй аргумент `range`?</summary>

Количество.

→ [эксперт](expert.ru.md#справочник-функций-создания)

</details>

<details><summary>9. Как сделать доставку асинхронной при создании?</summary>

`scheduled` с планировщиком.

→ [эксперт](expert.ru.md#асинхронная-доставка)

</details>

<details><summary>10. Что отдаст `of(promise)`?</summary>

Сам промис.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Observable и подписки](../../modules/01-observables-and-subscriptions/overview.ru.md)
- [DOM и события в браузере](../../../javascript/modules/17-browser-dom-and-events/overview.ru.md)
- [Итераторы и генераторы в JavaScript](../../../javascript/modules/11-iterators-and-generators/overview.ru.md)

## Источники

- [from](https://rxjs.dev/api/index/function/from)
- [fromEvent](https://rxjs.dev/api/index/function/fromEvent)
- [defer](https://rxjs.dev/api/index/function/defer)
- [timer](https://rxjs.dev/api/index/function/timer)
- [fromFetch](https://rxjs.dev/api/fetch/fromFetch)
- [bindNodeCallback](https://rxjs.dev/api/index/function/bindNodeCallback)
