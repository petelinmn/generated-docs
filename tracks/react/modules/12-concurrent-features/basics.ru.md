---
title: "Конкурентные возможности: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 12-concurrent-features
part: 3
tags: [react, suspense, transitions, concurrent-rendering, error-boundaries]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Конкурентные возможности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../06-effects/overview.ru.md), промисы · **Время:** ~2 ч

## О чём этот модуль

До сих пор загрузка данных ([модуль 06](../06-effects/basics.ru.md)) была ручной: состояние «загрузка», флаги, ошибки. React умеет делать это декларативно и не блокировать интерфейс при тяжёлых обновлениях. К концу модуля читатель умеет:

- показывать запасной экран на время загрузки кода и данных (`lazy`, `Suspense`, `use`);
- ловить ошибки загрузки границей ошибок;
- помечать обновления как несрочные (`useTransition`), чтобы старый экран оставался на месте.

## Модель: очередь в кассу с запасной вывеской

Компонент, которому не хватает данных, говорит React: «подожди». Ближайшая граница **`Suspense`** показывает вместо поддерева запасной экран (fallback) и возвращает содержимое, когда данные готовы. **Граница ошибок** (error boundary) ловит ошибку отрисовки ниже и показывает запасной экран ошибки. **Переход** (transition) — обновление, которое React считает несрочным: ввод и клики остаются отзывчивыми, а если новый экран ждёт данных, показывается прежний вместо запасного.

```mermaid
flowchart TD
  U["click: next"] --> T{"transition?"}
  T -- no --> F["Suspense fallback at once"]
  T -- yes --> K["keep the old screen, isPending = true"]
  F --> D["data ready: new screen"]
  K --> D
  D -.->|"promise rejected"| E["error boundary: alert"]
```

## Загрузка кода по требованию

```tsx
const Chart = lazy(() => import('./Chart'));

<Suspense fallback={<p>loading</p>}>
  <Chart />
</Suspense>
// first <p>loading</p>, then the chart
```

`lazy` принимает функцию, возвращающую динамический импорт модуля с экспортом по умолчанию. Пока код загружается, ближайшая граница `Suspense` показывает fallback.

## Где ставить границу

Заменяется всё, что внутри границы:

```tsx
<Suspense fallback={<p>loading</p>}>
  <h1>title</h1>
  <Wait />               {/* suspends */}
</Suspense>
// <p>loading</p>  — the title is hidden too
```

Ставьте границы вокруг частей, которые могут загружаться, а не вокруг всей страницы.

## Ошибки

Error boundary показывает запасной вывод, когда рендер ниже бросает исключение. Её можно написать только классом (или взять из библиотеки).

```tsx
class Boundary extends Component<{ children: ReactNode }, { error: string }> {
  state = { error: '' };
  static getDerivedStateFromError(e: Error) { return { error: e.message }; }
  render() {
    return this.state.error ? <p role="alert">{this.state.error}</p> : this.props.children;
  }
}

<Boundary><Suspense fallback={<p>loading</p>}><Fail /></Suspense></Boundary>
// a rejected promise read by use() renders <p role="alert">no data</p>
```

## Сценарий: переключение товаров с ожиданием и ошибкой

Страница товара получает данные через `use(promise)` внутри `Suspense`, ошибку ловит граница ошибок. Кнопка «next» переключает товар: товар 2 загружается, товар 3 завершается ошибкой. Один и тот же код запускается без перехода и с `useTransition`. Пример работает без `act`, как в браузере ([подготовка](../02-props-and-composition/basics.ru.md)); паузы по 450 мс нужны, потому что React не показывает содержимое сразу после запасного экрана, чтобы тот не мигал.

```tsx
import './setup';                       // jsdom, see module 02
(globalThis as any).IS_REACT_ACT_ENVIRONMENT = false;   // run like in a browser, without act()
import { Component, Suspense, startTransition, use, useState, useTransition, type ReactNode } from 'react';
import { createRoot } from 'react-dom/client';

const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

// Promises are cached by id: use() must receive the SAME promise on every render
const cache = new Map<number, Promise<string>>();
function getProduct(id: number): Promise<string> {
  if (!cache.has(id)) {
    cache.set(id, sleep(30).then(() => {
      if (id === 3) throw new Error('product 3 is gone');
      return `Product ${id}`;
    }));
  }
  return cache.get(id)!;
}

function ProductView({ id }: { id: number }) {
  return <h1>{use(getProduct(id))}</h1>;                  // suspends until the promise resolves
}

class ErrorBoundary extends Component<{ children: ReactNode }, { error: string }> {
  state = { error: '' };
  static getDerivedStateFromError(e: Error) { return { error: e.message }; }
  render() { return this.state.error ? <p role="alert">{this.state.error}</p> : this.props.children; }
}

function App({ withTransition }: { withTransition: boolean }) {
  const [id, setId] = useState(1);
  const [pending, startPending] = useTransition();
  function next() {
    if (withTransition) startPending(() => setId(id + 1));   // low priority: keep the old screen while loading
    else setId(id + 1);                                      // urgent: show the fallback at once
  }
  return (
    <div>
      <button onClick={next}>next</button>{pending && <span> (updating)</span>}
      <ErrorBoundary>
        <Suspense fallback={<p>loading...</p>}><ProductView id={id} /></Suspense>
      </ErrorBoundary>
    </div>
  );
}

// Visible text only: React hides the old content with display:none while a fallback is shown
const visible = (node: Node): string =>
  node.nodeType === 3 ? node.textContent ?? ''
    : (node as HTMLElement).style?.display === 'none' ? ''
    : [...node.childNodes].map(visible).join('');
const screenText = () => visible(document.body).replace('next', '').trim();
const click = () => (document.querySelector('button') as HTMLButtonElement).click();

async function demo(withTransition: boolean) {
  cache.clear();
  const container = document.body.appendChild(document.createElement('div'));
  const root = createRoot(container);
  root.render(<App withTransition={withTransition} />);
  console.log(`transition=${withTransition}`);
  await sleep(10);   console.log('  start:        ', screenText());
  await sleep(450);  console.log('  loaded:       ', screenText());
  click();
  await sleep(10);   console.log('  after click:  ', screenText());
  await sleep(450);  console.log('  later:        ', screenText());
  click();
  await sleep(450);  console.log('  after failure:', screenText());
  root.unmount();
  container.remove();
}

const noise = console.error; console.error = () => {};      // React logs the caught error; keep the output short
await demo(false);
await demo(true);
console.error = noise;
```

```text
transition=false
  start:         loading...
  loaded:        Product 1
  after click:   loading...
  later:         Product 2
  after failure: product 3 is gone
transition=true
  start:         loading...
  loaded:        Product 1
  after click:   (updating)Product 1
  later:         Product 2
  after failure: product 3 is gone
```

### Разбор

- `use(getProduct(id))` читает промис прямо во время отрисовки. Пока он не выполнен, компонент «приостанавливается», и ближайший `Suspense` показывает запасной экран `loading...`. Промис должен быть одним и тем же при каждой отрисовке, поэтому он лежит в кэше по `id`: новый промис на каждый вызов запустил бы загрузку заново.
- Без перехода клик по `next` сразу заменяет товар запасным экраном: содержимое пропадает и мигает. Со `startTransition` (`useTransition`) обновление идёт с низким приоритетом: React оставляет прежний экран «Product 1» и показывает признак `(updating)`, пока новый не готов, а потом подменяет его («Product 2») без запасного экрана.
- Товар 3 завершился ошибкой: промис отклонён, `use` бросает её при отрисовке, граница ошибок показывает `alert`. Ошибки загрузки без границы обрушили бы всё дерево.
- Граница `Suspense` заменяет всё внутри себя, поэтому её ставят вокруг части, которая может ждать, а не вокруг всей страницы. Загрузку в эффекте `Suspense` не замечает: нужна поддерживаемая интеграция (`use`, `lazy`, библиотеки, фреймворки).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| разделить код по страницам | `lazy` + `Suspense` | один большой бандл |
| дождаться данных в части страницы | `Suspense` + `use` или библиотека ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) | своё состояние «загрузка» в каждом компоненте |
| переключение вкладок, фильтров без мигания | `useTransition` | срочное обновление |
| тяжёлый список реагирует на ввод | `useDeferredValue` | блокировка ввода |
| ошибки загрузки | граница ошибок | `try/catch` вокруг JSX (не работает) |
| данные и страница с сервера | серверные компоненты ([модуль 14](../14-server-rendering/basics.ru.md)) | клиентская загрузка в эффекте |

Сравнение с аналогами: `Suspense` убирает код «загрузка/ошибка» из каждого компонента и переносит его на границы; цена — дисциплина с кэшем промисов, которую обычно берут на себя библиотеки и фреймворки. Прежний подход (`isLoading` в состоянии) проще для одного запроса, но размножается по приложению. Переходы похожи на «дебаунс» тем, что откладывают тяжёлое, но не пропускают значения. Подробнее — в [продвинутой теории](advanced.ru.md); асинхронность JavaScript — в [промисах](../../../javascript/modules/12-promises-and-async-await/basics.ru.md).

## Попробуйте сами

1. Что покажет сценарий, если `getProduct` создаёт новый промис при каждом вызове?
2. Почему границу ошибок нельзя заменить `try/catch` в компоненте?
3. Что изменится, если `Suspense` обернуть вокруг всей страницы вместе с заголовком?

<details>
<summary>Ответы</summary>

1. Каждая отрисовка получает новый промис, и компонент приостанавливается снова и снова: страница не загрузится (бесконечное ожидание). Промис нужно кэшировать.
2. Ошибка выбрасывается во время отрисовки дочернего компонента, а не в коде, который его вызвал: `try/catch` в родителе не видит её. Границу задают классом (`getDerivedStateFromError`) или берут из библиотеки.
3. Пока грузится один фрагмент, запасным экраном заменяется вся страница, включая заголовок и навигацию: границы ставят вокруг отдельных частей.

</details>

## Ошибки новичка

- ❌ Одна граница вокруг всего приложения → ✅ границы вокруг разделов.
- ❌ Загружать в эффекте и ждать `Suspense` → ✅ он этого не замечает.
- ❌ Нет error boundary рядом с загрузкой → ✅ добавить: загрузка может не удаться.

## Итоги

- `Suspense` показывает запасной экран, пока поддерево ждёт данных или кода (`lazy`, `use`).
- `use(promise)` читает промис при отрисовке; промис должен быть стабильным (кэш), иначе загрузка зациклится.
- Граница ошибок (класс с `getDerivedStateFromError`) ловит ошибки отрисовки и загрузки.
- `useTransition` помечает обновление несрочным: прежний экран остаётся, пока новый не готов.
- Границы ставят вокруг частей страницы; загрузку в эффекте `Suspense` не видит.

**Дальше:** как отправлять данные и показывать ожидание отправки — действия и формы — в [модуле 13](../13-actions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: Suspense](https://react.dev/reference/react/Suspense)
- [React: useTransition](https://react.dev/reference/react/useTransition)
- [React: useDeferredValue](https://react.dev/reference/react/useDeferredValue)
- [React: use](https://react.dev/reference/react/use)
- [React: error boundaries](https://react.dev/reference/react/Component)
