---
title: "Refs и DOM: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 07-refs-and-dom
part: 2
tags: [react, refs, dom, portals, hooks]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Refs и DOM: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эффекты](../06-effects/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Состояние](../03-state-and-events/basics.ru.md) перерисовывает компонент при каждом изменении, а [эффекты](../06-effects/basics.ru.md) работают с внешним миром. Но иногда нужно ухватиться за конкретный элемент (поставить фокус, измерить) или запомнить значение, которое не должно менять экран (идентификатор таймера). К концу модуля читатель умеет:

- получать DOM-узел через `useRef` и использовать его в обработчиках и эффектах;
- выбирать между ref и состоянием;
- хранить в ref таймеры и счётчики, не вызывая перерисовку.

## Модель: карман вместо витрины

Состояние — витрина: всё, что на ней лежит, видят покупатели, и при изменении витрину переоформляют (перерисовка). Ref — карман: туда кладут вещи, которые нужны компоненту, но не должны попадать на витрину: узел DOM, идентификатор таймера, предыдущее значение. `useRef(начальное)` возвращает один и тот же объект `{ current }` во всех отрисовках; изменение `current` перерисовку не вызывает. Для DOM-узла `ref={…}` на элементе записывает узел в `current` после commit и возвращает `null` при удалении элемента.

```mermaid
flowchart LR
  S["state: on the shop window"] -->|change| R["re-render"]
  F["ref: in the pocket"] -->|change| N["no render"]
  F --> H["handlers and effects read and write"]
```

## Ref на узел DOM

```tsx
function Search() {
  const input = useRef<HTMLInputElement>(null);
  return (
    <>
      <input ref={input} />
      <button onClick={() => input.current?.focus()}>Focus</button>
    </>
  );
}
```

Передайте ref в атрибут `ref` элемента, и после фиксации `ref.current` будет этим узлом.

## Ref или состояние

| | Ref | Состояние |
|---|---|---|
| Изменение вызывает рендер | нет | да |
| Читать при рендере | нет | да |
| Значение после изменения | сразу | на следующем рендере |
| Типичное содержимое | узел DOM, id таймера | то, что показывают |

```tsx
const ref = useRef(0);
<button onClick={() => { ref.current++; }}>{ref.current}</button>
// two clicks: ref.current is 2, no render, the button still shows 0
// after any state change elsewhere in the component it shows 2
```

## Когда ref доступен

```tsx
function When() {
  const ref = useRef<HTMLDivElement>(null);
  log.push(ref.current === null ? 'render null' : 'render DIV');
  useEffect(() => { log.push('effect ' + ref.current!.tagName); });
  return <div ref={ref} />;
}
// first mount:  render null | effect DIV
```

Во время первого рендера узла ещё нет. Используйте ref в обработчиках событий и эффектах.

## Запоминание значения

```tsx
const id = useRef<ReturnType<typeof setTimeout>>(undefined);
const start = () => { clearTimeout(id.current); id.current = setTimeout(send, 1000); };
const cancel = () => clearTimeout(id.current);
```

## Сценарий: редактор заметки с автосохранением

Редактор при открытии ставит курсор в поле (ref на DOM-узел), считает нажатия без перерисовок (ref-значение) и сохраняет черновик через 20 мс после последнего нажатия (идентификатор таймера в ref). Запуск с `jsdom` ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useEffect, useRef, useState } from 'react';
import { act, fireEvent, render, screen } from '@testing-library/react';

const saved: string[] = [];
let renders = 0;
const sleep = (ms: number) => new Promise((resolve) => setTimeout(resolve, ms));

function NoteEditor() {
  const [text, setText] = useState('');
  const input = useRef<HTMLInputElement>(null);                      // a DOM node
  const timer = useRef<ReturnType<typeof setTimeout>>(undefined);    // a value that does not affect the screen
  const keystrokes = useRef(0);                                      // counted without re-rendering
  renders += 1;

  useEffect(() => {
    input.current?.focus();                                          // the node exists after commit
  }, []);

  function onChange(value: string) {
    keystrokes.current += 1;
    setText(value);
    clearTimeout(timer.current);                                     // restart the "autosave" timer
    timer.current = setTimeout(() => saved.push(value), 20);
  }

  return (
    <div>
      <input aria-label="note" ref={input} value={text} onChange={(e) => onChange(e.target.value)} />
      <button onClick={() => { keystrokes.current = 0; }}>reset counter</button>
      <button onClick={() => console.log('keystrokes (ref):', keystrokes.current)}>show counter</button>
    </div>
  );
}

render(<NoteEditor />);
console.log('focused after mount:', document.activeElement?.getAttribute('aria-label'));

for (const value of ['b', 'bu', 'buy', 'buy milk']) fireEvent.change(screen.getByLabelText('note'), { target: { value } });
console.log('renders after 4 keystrokes:', renders);
fireEvent.click(screen.getByText('show counter'));
console.log('renders after reading the ref:', renders);

await act(async () => { await sleep(60); });
console.log('autosaved:', JSON.stringify(saved));
```

```text
focused after mount: note
renders after 4 keystrokes: 5
keystrokes (ref): 4
renders after reading the ref: 5
autosaved: ["buy milk"]
```

### Разбор

- `input.current` — `null` во время первой отрисовки: узла ещё нет. Он появляется после commit, поэтому фокус ставится в эффекте. После монтирования `document.activeElement` — это поле.
- Четыре нажатия дали четыре обновления состояния `text` и пять отрисовок всего (первая плюс по одной на нажатие): изменение состояния перерисовывает компонент. Счётчик `keystrokes` в ref дошёл до 4, но чтение и сброс счётчика не вызвали ни одной новой отрисовки.
- Таймер хранится в `timer.current`: перед запуском нового `clearTimeout` отменяет предыдущий. Из четырёх значений сохранилось одно, последнее: `"buy milk"` (приём «debounce», как `debounceTime` в [RxJS](../../../rxjs/modules/04-time-operators/basics.ru.md)). Переменная в модуле была бы общей для всех экземпляров редактора, ref даёт каждому свой таймер.
- Правило: ref читают и меняют в обработчиках и эффектах, а не при отрисовке; если значение должно появиться на экране, оно должно быть состоянием.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| поставить фокус, прокрутить, измерить элемент | ref на DOM-узел в обработчике или эффекте | `document.querySelector` |
| хранить идентификатор таймера или соединение | `useRef` | переменная модуля (общая для всех) |
| значение влияет на то, что видно | состояние | ref (экран не обновится) |
| предыдущее значение пропса | `useRef` + эффект | лишнее состояние |
| вывод вне иерархии DOM (модальное окно) | портал (`createPortal`) | абсолютное позиционирование внутри родителя |
| управление медиаплеером, канвасом, сторонней библиотекой | ref на узел | перерисовка элементов вручную |

Сравнение с аналогами: Ref похож на поле экземпляра класса (`this.timer`) и на переменную замыкания, но живёт столько же, сколько компонент. Прямое управление DOM нужно редко; во всём остальном данные идут через состояние. В Angular аналог — `ViewChild`/`ElementRef` ([Angular](../../../angular/overview.ru.md)). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет кнопка с `{ref.current}` в тексте после двух кликов по ней?
2. Почему `input.current.focus()` в теле компонента при первой отрисовке упадёт?
3. Как сделать так, чтобы сохранялось не последнее значение, а первое за 20 мс?

<details>
<summary>Ответы</summary>

1. Ничего не изменится сразу: клики меняют `ref.current`, но перерисовки нет; новое значение появится после любой другой отрисовки.
2. Узел DOM создаётся после отрисовки, поэтому `input.current` равно `null` и обращение к `focus` вызовет ошибку; фокус ставят в эффекте или обработчике.
3. Не отменять таймер при новых нажатиях: запускать его только если `timer.current` пуст, и очищать после срабатывания (приём throttle).

</details>

## Ошибки новичка

- ❌ Выводить `ref.current` в JSX → ✅ состояние.
- ❌ Использовать ref при рендере → ✅ в обработчике или эффекте.
- ❌ Удалять узел React через `remove()` → ✅ менять состояние.
- ❌ Переменная модуля для id таймера → ✅ ref: у каждого экземпляра свой.

## Итоги

- `useRef` возвращает стабильный объект `{ current }`; его изменение не вызывает перерисовку.
- Для DOM-узла передают `ref` элементу; `current` заполняется после commit и обнуляется при удалении.
- Ref читают и меняют в обработчиках и эффектах, а не при отрисовке.
- Таймеры, соединения и счётчики, не влияющие на экран, хранят в ref (каждый экземпляр получает свой).
- Если значение должно отображаться, это состояние.

**Дальше:** как передавать данные глубоко вниз по дереву без цепочки свойств и как собирать сложную логику обновления — в [модуле 08](../08-context-and-reducers/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: useRef](https://react.dev/reference/react/useRef)
- [React: работа с DOM через ref](https://react.dev/learn/manipulating-the-dom-with-refs)
