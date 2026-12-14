---
title: "12 · Паттерны и подвохи: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 12-patterns-and-pitfalls
part: 3
tags: [rxjs, patterns, state-management, memory-leaks]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 12 · Паттерны и подвохи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Побочные эффекты

```ts
import { map, of, tap } from 'rxjs';

let total = 0;
const total$ = of(5).pipe(map((x) => (total += x))); // side effect in map

total$.subscribe((v) => console.log(v));
total$.subscribe((v) => console.log(v)); // same stream, different answer
```

```text
5
10
```

## Переход с версии 6 на 7

| Было | Стало |
|---|---|
| `toPromise()` | `firstValueFrom`, `lastValueFrom` |
| `retryWhen`, `repeatWhen` | `retry({ delay })`, `repeat({ delay })` |
| `multicast`, `publish`, `refCount` | `share`, `connectable`, `connect` |
| операторы из `rxjs/operators` | те же из `rxjs` |
| `combineLatest(a$, b$)` | `combineLatest([a$, b$])` |
| `subscribe(next, error, complete)` | `subscribe({ next, error, complete })` |
| `of(…, scheduler)` | `scheduled(…, scheduler)` |
| `throwError(error)` | `throwError(() => error)` |

Часть старых форм в 7 ещё работает и помечена как устаревшая; в 8 их планировали удалить. На декабрь 2026 года в npm последняя стабильная версия — 7.8.2, а метка `next` указывает на `9.0.0-beta.1`.

> ⚠️ Проверить: 

## Проверочный список

| Вопрос | Если ответ «нет» |
|---|---|
| Кто и когда отпишется? | добавьте `takeUntil` или `take` |
| Что произойдёт при ошибке? | `catchError` на нужном уровне |
| Что, если значения придут чаще обработки? | выберите оператор разворачивания |
| Сколько раз выполнится запрос? | `share` или `shareReplay` |
| Что, если поток пуст? | `defaultIfEmpty` |
| Проверено ли время тестом? | `TestScheduler` |

## Подвохи

- RxJS там, где хватает одного `await`, только усложняет чтение.
- Имя с `$` — соглашение, а не гарантия типа.
- `async`-функция в `subscribe` не ждётся: порядок и ошибки теряются.
- `distinctUntilChanged` сравнивает ссылки: изменённый на месте объект «не изменился».
- `takeUntil` раньше `shareReplay` не отпишет разделяемый источник так, как ожидается.
- `Subject` вместо простой переменной или обратного вызова усложняет поток данных.
- Подписка в конструкторе сервиса без остановки живёт, пока жив источник.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем накапливают состояние из действий?</summary>

`scan`.

→ [основы](basics.ru.md#состояние)

</details>

<details><summary>2. Зачем `catchError` внутри `switchMap`?</summary>

Чтобы поиск пережил ошибку.

→ [основы](basics.ru.md#поиск-по-вводу)

</details>

<details><summary>3. Куда ставить `takeUntil`?</summary>

В конец конвейера.

→ [основы](basics.ru.md#остановка-подписок)

</details>

<details><summary>4. Что вернёт `lastValueFrom(from([1,2,3]))`?</summary>

3\.

→ [основы](basics.ru.md#мост-к-промисам)

</details>

<details><summary>5. Зачем `exhaustMap` в опросе?</summary>

Чтобы запросы не накладывались.

→ [продвинутая](advanced.ru.md#опрос)

</details>

<details><summary>6. Чего не хватает простому кэшу?</summary>

Вытеснения и срока жизни.

→ [продвинутая](advanced.ru.md#кэш-по-ключу)

</details>

<details><summary>7. Когда выполнится `from(request())`?</summary>

Запрос уходит сразу.

→ [продвинутая](advanced.ru.md#промис-уже-запущен)

</details>

<details><summary>8. Что даст `forkJoin` с пустым входом?</summary>

Только завершение.

→ [продвинутая](advanced.ru.md#пустые-и-молчащие-потоки)

</details>

<details><summary>9. Почему второй подписчик получил другое?</summary>

`map` менял внешнее состояние.

→ [эксперт](expert.ru.md#побочные-эффекты)

</details>

<details><summary>10. Чем заменить `toPromise`?</summary>

`firstValueFrom` или `lastValueFrom`.

→ [эксперт](expert.ru.md#переход-с-версии-6-на-7)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md)

## Источники

- [Устаревшее API и переход](https://rxjs.dev/deprecations)
- [takeUntil](https://rxjs.dev/api/operators/takeUntil)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [firstValueFrom](https://rxjs.dev/api/index/function/firstValueFrom)
