---
title: "01 · A shopping list"
lang: en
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


# 01 · A shopping list 🟢

🌐 [Русский](01-shopping-list.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A component shows a shopping list that the parent passes as `initial`. Requirements:

- A form adds an item: leading and trailing spaces are trimmed, an empty or duplicate name is not added.
- Every item has a remove button and a "note" field (the typed text belongs to the item).
- The label "Items: N" always matches the list.
- The `initial` array, which belongs to the parent, is not modified by the component.

## Code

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

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 2 blockers and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 16 · important · duplicated state**

`count` is `items.length` copied into a second piece of state. `remove` forgot to update it and the label lies. A derived value is computed during render, not stored.

**PR comment:** "Do not store derived data: compute `items.length`"

</details>

<details><summary>Problem 2</summary>

**Line 21 · blocker · state and a prop are mutated**

`useState(initial)` holds the very array the parent owns and `push` changes it in place. The parent gets changes it did not make, and `setItems(items)` with the same reference looks to React like no change. Create a new array: `[...items, name]`.

**PR comment:** "Blocker: `initial` is mutated, use `[...items, name]`"

</details>

<details><summary>Problem 3</summary>

**Line 21 · important · no trimming and no checks**

An empty string, spaces and duplicates all get into the list. Trim the text and check it is non-empty and not yet present.

**PR comment:** "Validate the name"

</details>

<details><summary>Problem 4</summary>

**Line 40 · blocker · an index as the `key`**

The local state of `Row` (the note) is bound to the position. After the first item is removed its note stays with the next one. The key must identify the item (names are unique here): `key={name}`.

**PR comment:** "Blocker: a note "moves" to another item"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** `Row` is declared at module level, not inside `ShoppingList`. This matters: a nested declaration would create a new type on every render and the fields would lose their state.

</details>

<details><summary>Comments that do not count</summary>

The anonymous arrows in `onRemove` are created on every render; for a list like this it is not a problem and `memo` is not needed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/shopping-list.tsx](code/fixed/shopping-list.tsx), [code/tests/shopping-list.test.tsx](code/tests/shopping-list.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run shopping-list
```

</details>

<details><summary>Related materials</summary>

- [State and events](../modules/03-state-and-events/overview.en.md)
- [Lists, keys and identity](../modules/04-lists-and-keys/overview.en.md)
- [Forms](../modules/05-forms/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Updating arrays in state](https://react.dev/learn/updating-arrays-in-state)
- [Rendering lists: keys](https://react.dev/learn/rendering-lists#keeping-list-items-in-order-with-key)
- [Choosing the state structure](https://react.dev/learn/choosing-the-state-structure)

</details>
