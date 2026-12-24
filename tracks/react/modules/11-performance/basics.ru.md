---
title: "Производительность рендера: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 11-performance
part: 3
tags: [react, performance, memoization, react-compiler, profiling]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Производительность рендера: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [props и композиция](../02-props-and-composition/overview.ru.md), [состояние](../03-state-and-events/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Интерфейс из предыдущих модулей работает, пока он мал. С ростом данных кажется, что «React медленный», хотя чаще он делает лишнюю работу, которую можно не делать. К концу модуля читатель умеет:

- объяснить, из-за чего компонент отрисовывается, и считать отрисовки;
- переносить состояние вниз и передавать готовые элементы через `children`, чтобы дорогие компоненты не вызывались зря;
- применять `memo`, `useMemo` и `useCallback` там, где измерения показали пользу.

## Модель: пересчёт чертежей

Отрисовка — вызов функции компонента, а не обновление DOM. React вызывает компонент, если изменилось его состояние, отрисовался родитель или изменился прочитанный контекст; DOM затем меняется только там, где результат отличается, но **сами функции** уже отработали. Если компонент дорогой (большая таблица, тяжёлые вычисления), лишние вызовы заметны. Есть три способа сократить работу: сделать так, чтобы компонент не вызывался (состояние ближе к месту использования, `children`), пропускать его при равных свойствах (`memo`) и не пересчитывать результаты (`useMemo`).

```mermaid
flowchart TD
  T["state changes in Parent"] --> P["Parent renders"]
  P --> C1["Child A renders"]
  P --> C2["Child B renders"]
  C2 -.-> M["memo: skip if props are equal"]
```

## Почему компонент рендерится

- изменилось его состояние;
- отрендерился родитель;
- изменился context, который он читает.

Рендер — это вызов функции. DOM меняется только там, где отличается результат, но функция и её дочерние компоненты всё равно выполняются.

## Опустить состояние

```tsx
// state at the top: typing re-renders Expensive
function Up() {
  const [t, setT] = useState('');
  return <><button onClick={() => setT(t + 'x')}>{t}</button><Expensive /></>;
}

// state moved into the field: Expensive is not rendered again
function Field() {
  const [t, setT] = useState('');
  return <button onClick={() => setT(t + 'x')}>{t}</button>;
}
function Down() { return <><Field /><Expensive /></>; }
```

После одного клика в `Up` компонент `Expensive` выполняется ещё раз; в `Down` — не выполняется вовсе.

## Передавать элементы, а не создавать их

Обёртка с состоянием, получающая `children`, не рендерит их заново: см. [композицию](../02-props-and-composition/advanced.ru.md).

## Сценарий: считаем лишние отрисовки

«Дорогой» компонент считает свои вызовы. Пять вариантов раскладки состояния показывают, когда он вызывается лишний раз ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { memo, useMemo, useState, type ReactNode } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

const renders: Record<string, number> = {};
const count = (name: string) => { renders[name] = (renders[name] ?? 0) + 1; };

function Expensive() {                      // imagine a big table here
  count('Expensive');
  return <p>big table</p>;
}
const MemoExpensive = memo(function MemoExpensive({ rows }: { rows: number[] }) {
  count('MemoExpensive');
  return <p>{rows.length} rows</p>;
});

// 1. The state is at the top: typing re-renders everything below it
function Up() {
  const [text, setText] = useState('');
  return <div><button onClick={() => setText(text + 'x')}>up</button>{text}<Expensive /></div>;
}

// 2. The state is moved down into its own component
function Field() {
  const [text, setText] = useState('');
  return <div><button onClick={() => setText(text + 'x')}>down</button>{text}</div>;
}
function Down() { return <><Field /><Expensive /></>; }

// 3. children: a wrapper with state does not re-render the elements passed in from outside
function Counter({ children }: { children: ReactNode }) {
  const [n, setN] = useState(0);
  return <div><button onClick={() => setN(n + 1)}>wrapper {n}</button>{children}</div>;
}

// 4. memo skips a component when props are equal; a new array literal breaks it, useMemo fixes it
function Parent({ stable }: { stable: boolean }) {
  const [n, setN] = useState(0);
  const memoRows = useMemo(() => [1, 2, 3], []);
  return <div><button onClick={() => setN(n + 1)}>{stable ? 'stable' : 'literal'}</button><MemoExpensive rows={stable ? memoRows : [1, 2, 3]} /></div>;
}

function clicks(label: string, ui: ReactNode, button: string, times = 3) {
  Object.keys(renders).forEach((k) => delete renders[k]);
  const { unmount } = render(ui);
  const before = renders.Expensive ?? renders.MemoExpensive ?? 0;
  for (let i = 0; i < times; i++) fireEvent.click(screen.getByText(new RegExp(button)));
  const after = renders.Expensive ?? renders.MemoExpensive ?? 0;
  console.log(`${label.padEnd(24)} expensive component rendered ${after - before} extra time(s) after ${times} clicks`);
  unmount();
}

clicks('1. state at the top', <Up />, 'up');
clicks('2. state moved down', <Down />, 'down');
clicks('3. children passed in', <Counter><Expensive /></Counter>, 'wrapper');
clicks('4. memo + new literal', <Parent stable={false} />, 'literal');
clicks('4. memo + useMemo', <Parent stable />, 'stable');
```

```text
1. state at the top      expensive component rendered 3 extra time(s) after 3 clicks
2. state moved down      expensive component rendered 0 extra time(s) after 3 clicks
3. children passed in    expensive component rendered 0 extra time(s) after 3 clicks
4. memo + new literal    expensive component rendered 3 extra time(s) after 3 clicks
4. memo + useMemo        expensive component rendered 0 extra time(s) after 3 clicks
```

### Разбор

- Вариант 1: состояние `text` в `Up`, поэтому при каждом нажатии `Up` отрисовывается снова, а вместе с ним и `Expensive`: три клика — три лишних вызова. Родитель отрисовался — отрисовались и все его дети, даже если их данные не менялись.
- Вариант 2: состояние перенесено в `Field`. Нажатия перерисовывают только `Field`, `Expensive` не затронут: нуль лишних вызовов. Это самый дешёвый и надёжный приём, он не требует кеширования.
- Вариант 3: `Counter` с состоянием получает `<Expensive />` как `children`. Элемент создан снаружи, в родителе, и не меняется при перерисовке `Counter`: React пропускает его.
- Вариант 4: `memo` пропускает компонент, если свойства равны по ссылке. С новым литералом `[1, 2, 3]` при каждой отрисовке ссылка новая и `memo` не помогает (три вызова); `useMemo` держит одну ссылку, и лишних вызовов нет.
- Сначала измеряют (React DevTools Profiler) и переносят состояние вниз; `memo`, `useMemo` и `useCallback` — после измерений. В проектах с React Compiler многие такие вызовы компилятор расставляет сам.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| дорогой компонент перерисовывается при вводе в соседнее поле | перенести состояние вниз | `memo` на каждый компонент |
| обёртка с состоянием над тяжёлым содержимым | передать содержимое через `children` | вложить содержимое внутрь обёртки |
| компонент получает одни и те же свойства, а родитель часто отрисовывается | `memo` + стабильные свойства | `memo` с новыми объектами в свойствах |
| тяжёлое вычисление по неизменным данным | `useMemo` | пересчёт при каждой отрисовке |
| длинный список (тысячи строк) | виртуализация (`react-window`) | `memo` на строках |
| медленно из-за сети | кэш и запросы ([TanStack Query](../../libraries/tanstack-query/overview.ru.md)) | оптимизация отрисовок |

Сравнение с аналогами: Ручные `memo`/`useMemo`/`useCallback` легко забыть или поставить неверно; React Compiler (отдельный инструмент сборки) расставляет их автоматически при соблюдении правил чистоты. Другие библиотеки (Solid, Svelte, Vue с реактивностью) обновляют только то, что изменилось, а не перевызывают компоненты. Измерение — React DevTools Profiler и `<Profiler>`; общие приёмы JavaScript — в [производительности и памяти](../../../javascript/modules/19-performance-and-memory/basics.ru.md). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет вариант 1, если `Expensive` обернуть в `memo`?
2. Почему `memo` не помогает, если в свойство передан новый объект-литерал?
3. Что нужно сделать до того, как добавлять `useMemo`?

<details>
<summary>Ответы</summary>

1. Ноль лишних вызовов: у `Expensive` нет свойств, они равны при каждой отрисовке, и `memo` пропускает компонент. Если бы свойства менялись, помогло бы перенесение состояния.
2. `memo` сравнивает свойства по ссылке (`Object.is`). Новый литерал `{}`/`[]` — новая ссылка при каждой отрисовке, значит «свойства изменились».
3. Измерить: найти медленное взаимодействие в Profiler и убедиться, что причина — лишние отрисовки, а не сеть или сложное вычисление.

</details>

## Ошибки новичка

- ❌ Оптимизировать без измерений → ✅ сначала найти медленное взаимодействие.
- ❌ Всё состояние в верхнем компоненте → ✅ держать там, где используется.
- ❌ Думать, что рендер всегда меняет DOM.

## Итоги

- Компонент отрисовывается при смене своего состояния, отрисовке родителя или изменении прочитанного контекста; отрисовка — вызов функции, а не изменение DOM.
- Самый дешёвый приём — держать состояние рядом с местом использования.
- Элементы, переданные через `children`, не перевызываются при перерисовке обёртки.
- `memo`, `useMemo` и `useCallback` работают только со стабильными ссылками; сначала измерение, потом оптимизация.
- React Compiler умеет расставлять мемоизацию автоматически.

**Дальше:** как отложить срочную работу и не блокировать ввод при тяжёлых обновлениях — в [модуле 12](../12-concurrent-features/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: memo](https://react.dev/reference/react/memo)
- [React: useMemo](https://react.dev/reference/react/useMemo)
- [React: useCallback](https://react.dev/reference/react/useCallback)
- [React Compiler: введение](https://react.dev/learn/react-compiler/introduction)
