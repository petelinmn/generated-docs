---
title: "11 · Управление состоянием: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 11-state-management
part: 2
tags: [angular, state-management, signals, ngrx]
versions: "Angular 22.3; NgRx Signals 22.0; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 11 · Управление состоянием: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Своя возможность стора

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  patchState, signalStore, signalStoreFeature, withComputed, withMethods, withState,
} from '@ngrx/signals';

function withRequestStatus() {
  return signalStoreFeature(
    withState({ pending: false, error: null as string | null }),
    withComputed(({ pending, error }) => ({ ok: computed(() => !pending() && error() === null) })),
  );
}

const OrdersStore = signalStore(
  { providedIn: 'root' },
  withRequestStatus(),
  withMethods((store) => ({
    start: () => patchState(store, { pending: true, error: null }),
    fail: (error: string) => patchState(store, { pending: false, error }),
  })),
);

const store = TestBed.inject(OrdersStore);
console.log(store.ok());
store.start();
console.log(store.ok(), store.pending());
store.fail('timeout');
console.log(store.ok(), store.error());
```

```text
true
false true
false timeout
```

## signalState

```ts
import { signalState, patchState } from '@ngrx/signals';

const state = signalState({ filter: { text: '', done: false } });

console.log(state.filter.text() === '', state.filter.done());
patchState(state, ({ filter }) => ({ filter: { ...filter, done: true } }));
console.log(JSON.stringify(state()));
```

```text
true false
{"filter":{"text":"","done":true}}
```

## Тесты

```ts
import { computed } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { patchState, signalStore, withComputed, withState } from '@ngrx/signals';
import { unprotected } from '@ngrx/signals/testing';

const CounterStore = signalStore(
  { providedIn: 'root' },
  withState({ count: 1 }),
  withComputed(({ count }) => ({ double: computed(() => count() * 2) })),
);

const store = TestBed.inject(CounterStore);
patchState(unprotected(store), { count: 21 }); // only in tests
console.log(store.double());
```

```text
42
```

## Справочник SignalStore

| Часть | Назначение |
|---|---|
| `withState` | состояние |
| `withComputed` | производные |
| `withProps` | прочие свойства, например зависимости |
| `withMethods` | методы |
| `withHooks` | `onInit`, `onDestroy` |
| `withLinkedState` | состояние, пересчитываемое от источника |
| `withEntities` | коллекция по идентификатору |
| `signalStoreFeature`, `withFeature` | переиспользование |
| `patchState`, `getState`, `watchState` | запись, снимок, наблюдение |
| `rxMethod`, `signalMethod` | реакция на значения и сигналы |
| `{ providedIn: 'root' }` | один на приложение |
| `{ protectedState }` | запрет записи извне, по умолчанию включён |

| Обновление сущностей | Если уже есть |
|---|---|
| `addEntity`, `addEntities` | оставляет прежнюю |
| `setEntity`, `setEntities` | заменяет |
| `updateEntity` | меняет указанные поля |
| `upsertEntity` | объединяет с прежней |
| `removeEntity`, `removeAllEntities` | удаляет |

> ⚠️ Проверить: 

## Подвохи

- Копия объекта в отдельном сигнале расходится с оригиналом.
- Значение, прочитанное до `await`, устаревает к моменту записи.
- Мутация массива в состоянии не уведомляет подписчиков.
- Корневой стор живёт всё приложение: при выходе пользователя его нужно сбросить.
- Стор в `providers` компонента не виден соседям.
- Глобальный стор для всего подряд связывает части приложения.
- Серверные данные в сторе нужно где-то обновлять: решите, когда они устаревают.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Где держать состояние, нужное одному компоненту?</summary>

В нём самом.

→ [основы](basics.ru.md#в-компоненте)

</details>

<details><summary>2. Зачем приватный записываемый сигнал?</summary>

Чтобы менять только методами.

→ [основы](basics.ru.md#в-сервисе)

</details>

<details><summary>3. Что хранить: объект или его `id`?</summary>

`id`, а объект вычислять.

→ [основы](basics.ru.md#не-дублируйте-данные)

</details>

<details><summary>4. Чем меняют состояние SignalStore?</summary>

`patchState`.

→ [основы](basics.ru.md#первый-signalstore)

</details>

<details><summary>5. Можно ли вызвать `patchState` снаружи?</summary>

По умолчанию нет.

→ [продвинутая](advanced.ru.md#состояние-защищено)

</details>

<details><summary>6. Как прочитать вложенное поле?</summary>

`store.user.theme()`.

→ [продвинутая](advanced.ru.md#вложенные-сигналы-и-экземпляр-на-компонент)

</details>

<details><summary>7. Заменит ли `addEntities` существующую запись?</summary>

Нет.

→ [продвинутая](advanced.ru.md#сущности)

</details>

<details><summary>8. Где `catchError` в `rxMethod`?</summary>

Внутри `switchMap`.

→ [продвинутая](advanced.ru.md#rxmethod)

</details>

<details><summary>9. Как переиспользовать часть стора?</summary>

`signalStoreFeature`.

→ [эксперт](expert.ru.md#своя-возможность-стора)

</details>

<details><summary>10. Как записать состояние в тесте?</summary>

`unprotected`.

→ [эксперт](expert.ru.md#тесты)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [07 · Маршрутизация](../../modules/07-routing/overview.ru.md)
- [Контекст и редьюсеры в React](../../../react/modules/08-context-and-reducers/overview.ru.md)

## Источники

- [SignalStore](https://ngrx.io/guide/signals/signal-store)
- [NgRx source](https://github.com/ngrx/platform/tree/main/modules/signals)
- [Signals](https://angular.dev/guide/signals)
