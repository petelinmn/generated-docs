---
title: "Списки, ключи и идентичность: базовая теория"
lang: ru
track: react
kind: module
doc: basics
slug: 04-lists-and-keys
part: 1
tags: [react, keys, lists, identity, state]
versions: "React 19.3"
status: draft
updated: 2026-11-30
---

# Списки, ключи и идентичность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [состояние и события](../03-state-and-events/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Строки из [модуля 03](../03-state-and-events/basics.ru.md) ставились по одной. Интернет-магазин показывает списки: товары, позиции корзины, заказы. Каждый элемент может иметь своё состояние, и React должен знать, какой элемент после изменения списка — прежний. К концу модуля читатель умеет:

- выводить массив данных в список элементов через `map`;
- выбирать `key` и объяснять, почему он задаёт идентичность элемента;
- вычислять отфильтрованный и отсортированный список при отрисовке, без дублирования в состоянии.

## Модель: бирки на чемоданах

Список — чемоданы на ленте аэропорта. Если на чемоданах бирки (`key` с идентификатором), владелец найдёт свой даже после перестановки. Если ориентироваться по месту на ленте (индекс), после того как один чемодан сняли, все остальные сдвинулись, и владелец заберёт чужой. **Key** — подсказка React, какой элемент нового списка соответствует какому элементу старого. У совпавших по ключу сохраняются состояние и DOM, у исчезнувших они уничтожаются, у новых создаются.

```mermaid
flowchart LR
  O["old: a, b, c"] --> M{"match by key"}
  N["new: b, c"] --> M
  M -- "b, c" --> K["keep state and DOM"]
  M -- "a missing" --> D["destroy a"]
```

## Из данных в элементы

```tsx
const users = [{ id: 'u1', name: 'Ann' }, { id: 'u2', name: 'Bob' }];

<ul>
  {users.map(u => <li key={u.id}>{u.name}</li>)}
</ul>
```

`map` возвращает массив, и React выводит каждый его элемент.

## Правила для ключей

- Уникальны среди соседей (а не во всём приложении).
- Устойчивы: один и тот же элемент сохраняет ключ между рендерами.
- Пишутся на самом внешнем элементе, возвращаемом из `map`.
- Не передаются компоненту: если ему нужен id, передайте его другим prop.

```tsx
<ul>{['a', 'b'].map(x => <li>{x}</li>)}</ul>
// console: Each child in a list should have a unique "key" prop.

<ul>{['a', 'a'].map(x => <li key={x}>{x}</li>)}</ul>
// console: Encountered two children with the same key ...

<><ul><li key="1">x</li></ul><ul><li key="1">y</li></ul></>
// no message: keys have to be unique only among siblings
```

## Фильтрация и сортировка

Видимый список вычисляйте при рендере; не держите вторую копию в состоянии.

```tsx
const visible = products
  .filter(p => p.name.toLowerCase().includes(query.toLowerCase()))
  .toSorted((a, b) => a.name.localeCompare(b.name));

return <ul>{visible.map(p => <ProductRow key={p.id} product={p} />)}</ul>;
```

`toSorted` возвращает новый массив и не трогает исходный.

## Сценарий: заметка прилипает не к тому товару

У каждой строки корзины есть собственное состояние — заметка. В первую строку («Notebook») вводится «gift», затем эта строка удаляется. Один и тот же код запускается с ключом-индексом и с ключом-идентификатором ([подготовка](../02-props-and-composition/basics.ru.md)).

```tsx
import './setup';                       // jsdom, see module 02
import { useState } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';

interface Item { id: string; name: string }
const initial: Item[] = [
  { id: 'a', name: 'Notebook' },
  { id: 'b', name: 'Pen' },
  { id: 'c', name: 'Ruler' },
];

// Each row keeps its own note in local state
function Row({ item, onRemove }: { item: Item; onRemove: () => void }) {
  const [note, setNote] = useState('');
  return (
    <li>
      {item.name}: <input aria-label={`note for ${item.name}`} value={note} onChange={(e) => setNote(e.target.value)} />
      <button onClick={onRemove}>remove {item.name}</button>
    </li>
  );
}

function Cart({ keyBy }: { keyBy: 'index' | 'id' }) {
  const [items, setItems] = useState(initial);
  return (
    <ul>
      {items.map((item, index) => (
        <Row
          key={keyBy === 'index' ? index : item.id}
          item={item}
          onRemove={() => setItems(items.filter((x) => x.id !== item.id))}
        />
      ))}
    </ul>
  );
}

function scenario(keyBy: 'index' | 'id') {
  const { unmount } = render(<Cart keyBy={keyBy} />);
  // type a note into the FIRST row (Notebook), then remove the first row
  fireEvent.change(screen.getByLabelText('note for Notebook'), { target: { value: 'gift' } });
  fireEvent.click(screen.getByText('remove Notebook'));
  const rows = [...document.querySelectorAll('li')].map(
    (li) => `${li.firstChild?.textContent?.trim()} [${(li.querySelector('input') as HTMLInputElement).value}]`,
  );
  console.log(`key=${keyBy}:`, rows.join(' | '));
  unmount();
}

scenario('index');
scenario('id');
```

```text
key=index: Pen [gift] | Ruler []
key=id: Pen [] | Ruler []
```

### Разбор

- React сопоставляет старые и новые элементы списка по `key`: у кого ключ тот же, тому сохраняется состояние. С ключом-индексом после удаления первой строки «Pen» получил индекс 0, то есть ключ прежнего «Notebook»: React решил, что это та же строка, и оставил ей заметку `gift`. В выводе заметка оказалась у «Pen».
- С ключом `id` ключ «Notebook» исчез, его состояние уничтожено вместе со строкой, а «Pen» сохранил собственное (пустое) состояние.
- Поэтому ключ — это **идентичность** элемента, а не его позиция. Индекс допустим только для списка, который не переупорядочивается, не фильтруется и не удаляет элементы из середины.
- Вывод без предупреждения в консоли об индексах: React не считает индекс ошибкой, но поведение ломается молча.
- Ключ можно намеренно менять, чтобы сбросить состояние компонента: новый `key` — новый экземпляр.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| список из данных с идентификаторами | `key={item.id}` | `key={index}` |
| статичный список, не меняющийся и не переупорядочиваемый | индекс допустим | идентификаторы, если они есть |
| нет идентификатора в данных | присвоить его при создании (`crypto.randomUUID()`) | генерация `key` при отрисовке (`Math.random()`) |
| сбросить состояние компонента | сменить `key` | эффект с ручным обнулением |
| отфильтрованный и отсортированный список | вычислить при отрисовке (`filter`, `toSorted`) | копия списка в состоянии |
| очень длинный список (тысячи строк) | виртуализация (`react-window`) | вывод всех элементов |

Сравнение с аналогами: Индекс как ключ — самый частый источник странных ошибок (прилипшее состояние, сбитый фокус), хотя `key` по умолчанию React берёт из индекса, если свой не задан (и ворчит в консоли). В других библиотеках то же решают: в Vue — `:key`, в Angular — `track` в `@for`. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что покажет сценарий с ключом-индексом, если удалить **последнюю** строку, а не первую?
2. Почему `Math.random()` как ключ — плохая идея?
3. Как сбросить форму внутри компонента, не меняя его код?

<details>
<summary>Ответы</summary>

1. Заметка останется у «Notebook»: индексы оставшихся строк не изменились, и состояние совпало. Ошибка проявляется только при удалении из середины или начала, поэтому её легко пропустить.
2. Ключ меняется при каждой отрисовке: React считает все элементы новыми, уничтожает и создаёт их заново; теряются состояние, фокус и производительность.
3. Передать ему другой `key` снаружи: `<Form key={orderId} />`; при смене ключа создаётся новый экземпляр с пустым состоянием.

</details>

## Ошибки новичка

- ❌ Нет `key` → ✅ id из данных.
- ❌ `key` на внутреннем элементе → ✅ на элементе, возвращаемом из `map`.
- ❌ Читать `props.key` → ✅ передать отдельный prop.
- ❌ `products.sort(...)` над состоянием или props → ✅ `toSorted` или копия.

## Итоги

- `map` превращает массив данных в массив элементов; у каждого элемента списка нужен `key`.
- `key` уникален среди соседей, стабилен между отрисовками и стоит на внешнем элементе из `map`.
- Ключ задаёт идентичность: при совпадении сохраняются состояние и DOM, поэтому ключ-индекс ломается при удалении и перестановке.
- Фильтрацию и сортировку вычисляют при отрисовке (`toSorted` не меняет исходный массив).
- Смена `key` — способ сбросить состояние.

**Дальше:** как собирать данные от пользователя и управлять полями ввода — в [модуле 05](../05-forms/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [React: вывод списков](https://react.dev/learn/rendering-lists)
- [React: сохранение и сброс состояния](https://react.dev/learn/preserving-and-resetting-state)
