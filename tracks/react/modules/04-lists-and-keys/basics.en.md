---
title: "Lists, keys and identity: basics"
lang: en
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

# Lists, keys and identity: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [state and events](../03-state-and-events/overview.en.md) · **Time:** ~1.5 h

## What this module is about

The elements in [module 03](../03-state-and-events/basics.en.md) were placed one by one. An online shop shows lists: products, cart lines, orders. Each element may have its own state and React must know which element after a list change is the former one. By the end of the module the reader can:

- output an array of data as a list of elements with `map`;
- choose a `key` and explain why it sets the identity of an element;
- compute a filtered and sorted list during render without duplicating it in state.

## The model: tags on suitcases

A list is suitcases on an airport belt. If the suitcases have tags (a `key` with an id) the owner finds theirs even after reordering. If the owner goes by position on the belt (an index), after one suitcase is removed all the others shift and the owner takes someone else's. A **key** is a hint to React about which element of the new list corresponds to which element of the old one. Elements matched by key keep state and DOM, vanished ones are destroyed and new ones are created.

```mermaid
flowchart LR
  O["old: a, b, c"] --> M{"match by key"}
  N["new: b, c"] --> M
  M -- "b, c" --> K["keep state and DOM"]
  M -- "a missing" --> D["destroy a"]
```

## From data to elements

```tsx
const users = [{ id: 'u1', name: 'Ann' }, { id: 'u2', name: 'Bob' }];

<ul>
  {users.map(u => <li key={u.id}>{u.name}</li>)}
</ul>
```

`map` returns an array, and React renders each element of it.

## Rules for keys

- Unique among siblings (not across the whole application).
- Stable: the same item keeps the same key between renders.
- Written on the outermost element returned from `map`.
- Not passed to the component: if it needs the id, pass it as another prop.

```tsx
<ul>{['a', 'b'].map(x => <li>{x}</li>)}</ul>
// console: Each child in a list should have a unique "key" prop.

<ul>{['a', 'a'].map(x => <li key={x}>{x}</li>)}</ul>
// console: Encountered two children with the same key ...

<><ul><li key="1">x</li></ul><ul><li key="1">y</li></ul></>
// no message: keys have to be unique only among siblings
```

## Filtering and sorting

Compute the visible list during render; do not keep a second copy in state.

```tsx
const visible = products
  .filter(p => p.name.toLowerCase().includes(query.toLowerCase()))
  .toSorted((a, b) => a.name.localeCompare(b.name));

return <ul>{visible.map(p => <ProductRow key={p.id} product={p} />)}</ul>;
```

`toSorted` returns a new array and leaves the original intact.

## A scenario: a note sticks to the wrong product

Each cart row has its own state: a note. “gift” is typed into the first row (“Notebook”) and then that row is removed. The same code runs with an index key and with an id key ([preparation](../02-props-and-composition/basics.en.md)).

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

### Walkthrough

- React matches old and new list elements by `key`: an element with the same key keeps its state. With an index key after the first row was removed “Pen” got index 0, the key of the former “Notebook”: React decided it was the same row and kept the note `gift` on it. In the output the note ended up at “Pen”.
- With an `id` key the “Notebook” key disappeared, its state was destroyed together with the row and “Pen” kept its own (empty) state.
- So a key is the **identity** of an element and not its position. An index is acceptable only for a list that is not reordered, filtered or has elements removed from the middle.
- There is no console warning about indexes: React does not consider an index an error but behaviour breaks silently.
- A key can be changed deliberately to reset a component's state: a new `key` is a new instance.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a list from data with ids | `key={item.id}` | `key={index}` |
| a static list that is not changed or reordered | an index is acceptable | ids if they exist |
| no id in the data | assign one at creation (`crypto.randomUUID()`) | generating a `key` during render (`Math.random()`) |
| reset a component's state | change the `key` | an effect with manual zeroing |
| a filtered and sorted list | compute during render (`filter`, `toSorted`) | a copy of the list in state |
| a very long list (thousands of rows) | virtualisation (`react-window`) | outputting all elements |

Comparison with analogues: An index as a key is the most frequent source of strange bugs (sticky state, lost focus) although React uses the index as the default `key` if none is set (and grumbles in the console). Other libraries solve the same: `:key` in Vue and `track` in `@for` in Angular. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does the scenario with an index key show if the **last** row is removed instead of the first?
2. Why is `Math.random()` as a key a bad idea?
3. How to reset a form inside a component without changing its code?

<details>
<summary>Answers</summary>

1. The note stays at “Notebook”: the indexes of the remaining rows did not change and the state matched. The bug shows up only when removing from the middle or start so it is easy to miss.
2. The key changes on every render: React considers all elements new, destroys and recreates them; state, focus and performance are lost.
3. Pass it another `key` from outside: `<Form key={orderId} />`; when the key changes a new instance with empty state is created.

</details>

## Beginner mistakes

- ❌ No `key` → ✅ an id from the data.
- ❌ `key` on an inner element → ✅ on the element returned by `map`.
- ❌ Reading `props.key` → ✅ pass a separate prop.
- ❌ `products.sort(...)` on state or props → ✅ `toSorted` or a copy.

## Summary

- `map` turns an array of data into an array of elements; each list element needs a `key`.
- A `key` is unique among siblings, stable between renders and stands on the outer element from `map`.
- A key sets identity: on a match state and DOM are kept so an index key breaks on removal and reordering.
- Filtering and sorting are computed during render (`toSorted` does not change the source array).
- Changing a `key` is a way to reset state.

**Next:** how to collect user data and manage input fields — in [module 05](../05-forms/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: rendering lists](https://react.dev/learn/rendering-lists)
- [React: preserving and resetting state](https://react.dev/learn/preserving-and-resetting-state)
