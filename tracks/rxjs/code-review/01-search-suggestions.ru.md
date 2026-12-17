---
title: "01 · Подсказки при вводе"
lang: ru
track: rxjs
kind: code-review
doc: task
slug: 01-search-suggestions
part: 1
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 01 · Подсказки при вводе 🟢

🌐 **Русский** · [English](01-search-suggestions.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Поле поиска показывает подсказки. Требования:

- Запрос отправляется после паузы в 300 мс.
- Запрос, который после обрезки пробелов короче 2 символов, не отправляется.
- Один и тот же запрос подряд не отправляется повторно.
- Показываются подсказки только к **последнему** запросу: устаревший ответ не должен перекрыть новый.
- Ошибка поиска по одному запросу не останавливает дальнейшие подсказки: для него показывается пустой список.

## Код

`search-suggestions.ts`:

```typescript
import { debounceTime, mergeMap, Observable } from 'rxjs';

export function suggestions(
  query$: Observable<string>,
  search: (query: string) => Observable<string[]>,
): Observable<string[]> {
  return query$.pipe(
    debounceTime(300),
    mergeMap((query) => search(query)),
  );
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 8 · важно · нет обрезки, фильтра длины и `distinctUntilChanged`**

Запросы `"ab"` и `"ab "`, однобуквенные и пустые уходят на сервер. Добавь `map(trim)` до `debounceTime`, `distinctUntilChanged()` и `filter` по длине.

**Комментарий к PR:** «Лишние запросы: trim, distinct, filter»

</details>

<details><summary>Проблема 2</summary>

**Строка 9 · блокер · `mergeMap` не отменяет старые запросы**

Запросы идут параллельно, и ответ на более ранний может прийти позже. Пользователь видит подсказки к тексту, которого уже нет в поле. Для «побеждает последний» нужен `switchMap`: он отписывается от предыдущего внутреннего потока.

**Комментарий к PR:** «Блокер: нужен `switchMap`»

</details>

<details><summary>Проблема 3</summary>

**Строка 9 · блокер · ошибка завершает весь поток**

Ошибка внутреннего потока проходит наружу, поток завершается, и подсказки больше не работают до пересоздания подписки. `catchError` ставится **внутри** `switchMap`, на внутреннем потоке.

**Комментарий к PR:** «Блокер: `catchError` внутри внутреннего потока»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 8.** `debounceTime` стоит до `switchMap`, и это верно: пауза нужна перед запуском запроса. Если поставить её после, она задерживала бы готовые ответы.

</details>

<details><summary>Замечания вне счёта</summary>

Отмена запроса через `switchMap` работает, только если `search` действительно отменяет работу при отписке (например, `fromFetch` с `AbortController`).

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/search-suggestions.ts](code/fixed/search-suggestions.ts), [code/tests/search-suggestions.test.ts](code/tests/search-suggestions.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run search-suggestions
```

</details>

<details><summary>Связанные материалы</summary>

- [06 · Операторы высшего порядка](../modules/06-higher-order-mapping/overview.ru.md)
- [08 · Обработка ошибок](../modules/08-error-handling/overview.ru.md)
- [04 · Операторы времени](../modules/04-time-operators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [switchMap](https://rxjs.dev/api/operators/switchMap)
- [debounceTime](https://rxjs.dev/api/operators/debounceTime)
- [catchError](https://rxjs.dev/api/operators/catchError)

</details>
