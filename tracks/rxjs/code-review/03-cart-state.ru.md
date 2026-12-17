---
title: "03 · Состояние корзины"
lang: ru
track: rxjs
kind: code-review
doc: task
slug: 03-cart-state
part: 3
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 03 · Состояние корзины 🔴

🌐 **Русский** · [English](03-cart-state.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Состояние корзины строится из потока действий. Требования:

- Подписчик сразу получает текущее состояние (список артикулов), затем — новое после каждого действия.
- Каждое действие обрабатывается **один раз**, сколько бы ни было подписчиков (`onAction` вызывается раз на действие); поздний подписчик сразу получает актуальное состояние.
- Уже выданные списки не меняются: их сохраняют для истории.
- Каждый вызов `cartState` независим от других.
- `remove` для артикула, которого нет в корзине, ничего не меняет.

## Код

`cart-state.ts`:

```typescript
import { Observable, scan, startWith, tap } from 'rxjs';

export type Action = { type: 'add' | 'remove'; sku: string };

const empty: string[] = [];

export function cartState(actions$: Observable<Action>, onAction: (action: Action) => void): Observable<string[]> {
  return actions$.pipe(
    tap(onAction),
    scan((items, action) => {
      if (action.type === 'add') {
        items.push(action.sku);
      } else {
        items.splice(items.indexOf(action.sku), 1);
      }
      return items;
    }, empty),
    startWith(empty),
  );
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 5 · блокер · один массив на модуль**

Начальное значение `scan` и `startWith` — один и тот же объект на уровне модуля. Все вызовы `cartState`, все подписки и все подписчики кладут товары в один и тот же список: корзина одного пользователя попадает в корзину другого. Начальное значение создаётся для каждого вызова.

**Комментарий к PR:** «Блокер: общий изменяемый массив»

</details>

<details><summary>Проблема 2</summary>

**Строка 12 · важно · аккумулятор мутируется**

Каждое значение — тот же массив, изменённый на месте: ранее выданные «снимки» меняются у получателей, а сравнение по ссылке (`distinctUntilChanged`, `OnPush`) не видит изменений. Возвращай новый массив.

**Комментарий к PR:** «Мутация аккумулятора: возвращай новый массив»

</details>

<details><summary>Проблема 3</summary>

**Строка 14 · блокер · `indexOf` вернул -1**

`splice(-1, 1)` удаляет **последний** элемент. Удаление отсутствующего артикула стирает чужой товар. Проверь, что артикул есть.

**Комментарий к PR:** «Блокер: удаляется последний товар»

</details>

<details><summary>Проблема 4</summary>

**Строка 18 · важно · поток не разделён между подписчиками**

Холодный конвейер запускается заново для каждой подписки: `tap` срабатывает на каждое действие столько раз, сколько подписчиков, у каждого свой `scan`, а вместе с общим начальным массивом это даёт дубли: одно действие попадает в список дважды. Нужен `shareReplay({ bufferSize: 1, refCount: true })` после `startWith`.

**Комментарий к PR:** «`shareReplay` с `refCount: true`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 9.** Побочный эффект в `tap` допустим для логирования и счётчиков: он нужен, чтобы показать «один раз на действие». Проблема в том, что без `share` он повторяется для каждого подписчика.

</details>

<details><summary>Замечания вне счёта</summary>

С `refCount: true` при уходе последнего подписчика состояние сбрасывается в пустое; если корзина должна переживать отсутствие подписчиков, состояние хранят в `BehaviorSubject` или хранилище, а не в конвейере.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/cart-state.ts](code/fixed/cart-state.ts), [code/tests/cart-state.test.ts](code/tests/cart-state.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run cart-state
```

</details>

<details><summary>Связанные материалы</summary>

- [07 · Subject и разделение потока](../modules/07-subjects-and-sharing/overview.ru.md)
- [12 · Паттерны и подвохи](../modules/12-patterns-and-pitfalls/overview.ru.md)
- [03 · Базовые операторы](../modules/03-basic-operators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [scan](https://rxjs.dev/api/operators/scan)
- [shareReplay](https://rxjs.dev/api/operators/shareReplay)
- [Array.prototype.splice](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/splice)

</details>
