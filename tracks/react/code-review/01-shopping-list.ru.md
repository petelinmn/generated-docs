---
title: "01 · Список покупок"
lang: ru
track: react
kind: code-review
doc: task
slug: 01-shopping-list
part: 1
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# 01 · Список покупок 🟢

🌐 **Русский** · [English](01-shopping-list.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Компонент показывает список покупок, который родитель передаёт в `initial`. Требования:

- Форма добавляет товар: пробелы по краям обрезаются, пустое и повторяющееся название не добавляются.
- У каждого товара есть кнопка удаления и поле «заметка» (набранный текст принадлежит товару).
- Надпись «Товаров: N» всегда совпадает со списком.
- Массив `initial`, который принадлежит родителю, компонент не изменяет.

## Код

`shopping-list.tsx`:

```typescript
import { type FormEvent, useState } from 'react';

function Row({ name, onRemove }: { name: string; onRemove: () => void }) {
  const [note, setNote] = useState('');
  return (
    <li>
      {name}
      <input aria-label={`Note for ${name}`} value={note} onChange={(e) => setNote(e.target.value)} />
      <button onClick={onRemove}>Remove {name}</button>
    </li>
  );
}

export function ShoppingList({ initial }: { initial: string[] }) {
  const [items, setItems] = useState(initial);
  const [count, setCount] = useState(initial.length);
  const [text, setText] = useState('');

  function add(event: FormEvent) {
    event.preventDefault();
    items.push(text);
    setItems(items);
    setCount(items.length);
    setText('');
  }

  function remove(index: number) {
    setItems(items.filter((_, i) => i !== index));
  }

  return (
    <div>
      <form onSubmit={add}>
        <input aria-label="New item" value={text} onChange={(e) => setText(e.target.value)} />
        <button type="submit">Add</button>
      </form>
      <p>Items: {count}</p>
      <ul>
        {items.map((name, index) => (
          <Row key={index} name={name} onRemove={() => remove(index)} />
        ))}
      </ul>
    </div>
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

**Строка 16 · важно · дублирующее состояние**

`count` — это `items.length`, записанное во второе состояние. В `remove` его забыли обновить, и надпись врёт. Производное значение вычисляют при рендере, а не хранят.

**Комментарий к PR:** «Не храни производное: считай `items.length`»

</details>

<details><summary>Проблема 2</summary>

**Строка 21 · блокер · состояние и свойство мутируются**

`useState(initial)` хранит тот же массив, что и у родителя, а `push` меняет его на месте. Родитель получает чужие изменения без своего `setState`, а `setItems(items)` с той же ссылкой React считает отсутствием изменений. Создавай новый массив: `[...items, name]`.

**Комментарий к PR:** «Блокер: мутация `initial`; нужен `[...items, name]`»

</details>

<details><summary>Проблема 3</summary>

**Строка 21 · важно · нет обрезки и проверок**

Пустая строка, строка из пробелов и дубликаты попадают в список. Обрежь текст, проверь, что он не пуст и ещё не добавлен.

**Комментарий к PR:** «Валидация названия»

</details>

<details><summary>Проблема 4</summary>

**Строка 40 · блокер · индекс в качестве `key`**

Локальное состояние `Row` (заметка) привязано к позиции. После удаления первого товара его заметка остаётся у следующего. Ключ должен идентифицировать товар (здесь названия уникальны) — `key={name}`.

**Комментарий к PR:** «Блокер: заметка «переезжает» к другому товару»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Компонент `Row` объявлен на уровне модуля, а не внутри `ShoppingList`. Это важно: вложенное объявление создавало бы новый тип на каждый рендер, и поля теряли бы состояние.

</details>

<details><summary>Замечания вне счёта</summary>

Анонимные стрелки в `onRemove` создаются на каждый рендер; для такого списка это не проблема, и `memo` здесь не нужен.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/shopping-list.tsx](code/fixed/shopping-list.tsx), [code/tests/shopping-list.test.tsx](code/tests/shopping-list.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run shopping-list
```

</details>

<details><summary>Связанные материалы</summary>

- [Состояние и события](../modules/03-state-and-events/overview.ru.md)
- [Списки, ключи и идентичность](../modules/04-lists-and-keys/overview.ru.md)
- [Формы](../modules/05-forms/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Updating arrays in state](https://react.dev/learn/updating-arrays-in-state)
- [Rendering lists: keys](https://react.dev/learn/rendering-lists#keeping-list-items-in-order-with-key)
- [Choosing the state structure](https://react.dev/learn/choosing-the-state-structure)

</details>
