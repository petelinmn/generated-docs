---
title: "Эффекты: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 06-effects
part: 2
tags: [react, effects, use-effect, hooks, cleanup]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Эффекты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние и события](../03-state-and-events/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Компоненты из [модуля 03](../03-state-and-events/basics.ru.md) и [модуля 05](../05-forms/basics.ru.md) реагировали на события пользователя. Но странице нужно и то, что не вызвано кликом: загрузить данные при открытии, подписаться на сокет, запустить таймер. Это побочные действия. К концу модуля читатель умеет:

- писать эффект с `setup`, `cleanup` и массивом зависимостей;
- объяснять, когда эффект запускается, и защищаться от гонки ответов;
- читать двойной запуск в `StrictMode` и понимать, что эффект нужен не всегда.

## Модель: синхронизация с внешним миром

Компонент описывает экран, а эффект — **синхронизацию** этого экрана с чем-то снаружи React: сервером, таймером, DOM-API, сокетом. Эффект состоит из трёх частей: `setup` (запустить синхронизацию), `cleanup` (остановить её) и зависимости (когда начать заново). React запускает эффект после того, как экран показан (после commit), и только в браузере. При смене зависимостей он вызывает cleanup с **прежними** значениями, затем setup с новыми. Эффект нужен для связи с внешним миром; для вычислений и реакции на клик он не нужен.

```mermaid
sequenceDiagram
  participant R as React
  participant E as Effect
  R->>E: setup(id=1)
  Note over R,E: id changes to 2
  R->>E: cleanup (old closure, id=1)
  R->>E: setup(id=2)
  Note over R,E: component removed
  R->>E: cleanup (id=2)
```

## Три части эффекта

```tsx
useEffect(() => {
  const connection = createConnection(room);
  connection.connect();
  return () => connection.disconnect();      // cleanup
}, [room]);                                   // run again when room changes
```

| Часть | Смысл |
|---|---|
| установка (setup) | что запустить |
| очистка (cleanup) | как это остановить |
| зависимости | когда начать заново |

Эффект выполняется после фиксации и только на клиенте: при серверном рендере он не запускается.

## Зависимости

| Записано | Запускается |
|---|---|
| без массива | после каждой фиксации |
| `[]` | после первой |
| `[a, b]` | когда `a` или `b` отличаются (`Object.is`) |

Каждое значение из компонента, которое читает эффект, должно быть в массиве.

## Очистка

Перед повторным запуском эффекта React вызывает прежнюю очистку со старыми значениями; вызывает он её и при удалении компонента.

## Двойной запуск при разработке

```text
<StrictMode> in development, an effect with [] that connects and disconnects:
connect | disconnect | connect
```

Так проверяется, что очистка действительно отменяет установку. Не подавляйте это, а исправьте очистку.

## Сценарий: загрузка карточки товара и гонка ответов

Страница товара загружает данные при смене `id`. Пользователь быстро переключился с товара 1 (отвечает за 40 мс) на товар 2 (5 мс): ответ на первый приходит позже второго. Код запускается в `StrictMode` без защиты и с защитой флагом `ignore` ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { StrictMode, useEffect, useState } from 'react';
import { act, render, screen } from '@testing-library/react';

const log: string[] = [];
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// A fake API: product 1 answers slowly, product 2 quickly
async function fetchProduct(id: number): Promise<string> {
  await sleep(id === 1 ? 40 : 5);
  return `product ${id}`;
}

function Product({ id, guarded }: { id: number; guarded: boolean }) {
  const [title, setTitle] = useState('loading...');

  useEffect(() => {
    let ignore = false;                       // set by the cleanup of THIS effect run
    log.push(`start ${id}`);
    fetchProduct(id).then((result) => {
      if (!guarded || !ignore) setTitle(result);
    });
    return () => {
      ignore = true;
      log.push(`cleanup ${id}`);
    };
  }, [id]);                                   // run again when id changes

  return <h1>{title}</h1>;
}

async function run(guarded: boolean) {
  log.length = 0;
  const ui = render(<StrictMode><Product id={1} guarded={guarded} /></StrictMode>);
  ui.rerender(<StrictMode><Product id={2} guarded={guarded} /></StrictMode>);   // the user switched quickly
  await act(async () => { await sleep(80); });
  console.log(`guarded=${guarded}: screen shows "${screen.getByRole('heading').textContent}"`);
  console.log('  effect log:', log.join(', '));
  ui.unmount();
}

await run(false);
await run(true);
```

```text
guarded=false: screen shows "product 1"
  effect log: start 1, cleanup 1, start 1, cleanup 1, start 2
guarded=true: screen shows "product 2"
  effect log: start 1, cleanup 1, start 1, cleanup 1, start 2
```

### Разбор

- Без защиты на экране остался «product 1»: устаревший ответ пришёл последним и перезаписал свежий. Это гонка. Эффект стартовал для `id=2`, но запрос для `id=1` никто не отменил.
- Cleanup — функция, которую React вызывает перед следующим запуском эффекта: она ставит `ignore = true` в замыкании **того** запуска. Когда медленный ответ для `id=1` приходит, он видит свой `ignore` и игнорируется; на экране остаётся «product 2».
- В журнале видно двойной запуск разработки: `start 1, cleanup 1, start 1`. `StrictMode` намеренно запускает и очищает эффект при монтировании, чтобы показать, что cleanup полностью отменяет setup. Затем смена `id` даёт `cleanup 1, start 2`. В продакшене двойного запуска нет.
- Массив зависимостей `[id]` перезапускает эффект при смене `id`; значение, которое эффект читает, должно в нём быть.
- Загрузку данных обычно поручают библиотеке ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) или фреймворку: они решают гонки, кэш и повторы.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| подписка на сокет, таймер, обработчик `window` | `useEffect` с cleanup | код в теле компонента |
| загрузка данных в небольшом приложении | `useEffect` с флагом `ignore` или `AbortController` | эффект без защиты от гонки |
| загрузка данных в большом приложении | библиотека ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) или фреймворк | ручные эффекты |
| вычислить значение из props и состояния | расчёт при отрисовке | эффект + `setState` (лишняя отрисовка) |
| реакция на клик (отправка, аналитика) | обработчик события | эффект, зависящий от состояния |
| измерение DOM до показа | `useLayoutEffect` ([модуль 07](../07-refs-and-dom/basics.ru.md)) | `useEffect` (мигание) |

Сравнение с аналогами: Эффект похож на `componentDidMount`/`componentDidUpdate`/`componentWillUnmount` классов, но описывает не момент жизненного цикла, а синхронизацию: «пока `id` такой, соединение такое». В Angular аналоги — `ngOnInit`/`ngOnDestroy` и `effect` ([Angular](../../../angular/overview.ru.md)); подписки и отмена похожи на [RxJS](../../../rxjs/modules/01-observables-and-subscriptions/basics.ru.md) с `unsubscribe`. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет первый запуск сценария, если убрать `id` из массива зависимостей (`[]`)?
2. Что произойдёт при эффекте без массива зависимостей, который вызывает `setTitle`?
3. Почему двойной запуск в `StrictMode` не нужно «чинить» флагом?

<details>
<summary>Ответы</summary>

1. Эффект выполнится один раз при монтировании и не отреагирует на смену `id`: на экране останется «product 1» (линтер подскажет, что `id` пропущен).
2. Эффект запускается после каждой отрисовки, `setTitle` с новым значением запускает новую отрисовку, и цикл повторяется бесконечно.
3. Двойной запуск проверяет, что cleanup отменяет setup; флаг «уже запускали» скрывает ошибку, которая проявится при быстрой смене `id` или в будущих версиях React.

</details>

## Ошибки новичка

- ❌ Подписка без очистки → ✅ вернуть функцию отписки.
- ❌ Не указать используемое значение в массиве → ✅ добавить или избавиться от нужды в нём.
- ❌ `useEffect(async () => ...)` → ✅ объявить async-функцию внутри и вызвать.
- ❌ Бороться с двойным запуском флагом → ✅ сделать установку и очистку симметричными.

## Итоги

- Эффект синхронизирует компонент с внешним миром: `setup`, `cleanup` и зависимости.
- Он запускается после commit и только в браузере; при смене зависимостей сначала вызывается cleanup прежнего запуска.
- От гонки ответов защищает флаг `ignore` в cleanup (или `AbortController`).
- Все значения из компонента, которые читает эффект, должны быть в массиве зависимостей.
- Эффекты не нужны для вычислений и реакции на клик; двойной запуск в `StrictMode` — проверка cleanup.

**Дальше:** как добраться до элемента DOM (фокус, измерения) и хранить значение вне отрисовки — в [модуле 07](../07-refs-and-dom/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: useEffect](https://react.dev/reference/react/useEffect)
- [React: возможно, эффект не нужен](https://react.dev/learn/you-might-not-need-an-effect)
- [React: useLayoutEffect](https://react.dev/reference/react/useLayoutEffect)
