---
title: "Refs and the DOM: basics"
lang: en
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

# Refs and the DOM: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [effects](../06-effects/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[State](../03-state-and-events/basics.en.md) re-renders a component on every change and [effects](../06-effects/basics.en.md) work with the outside world. But sometimes a specific element has to be grabbed (set focus, measure) or a value remembered that must not change the screen (a timer id). By the end of the module the reader can:

- get a DOM node through `useRef` and use it in handlers and effects;
- choose between a ref and state;
- store timers and counters in a ref without causing a re-render.

## The model: a pocket instead of a shop window

State is a shop window: everything on it is seen by customers and when it changes the window is redecorated (re-render). A ref is a pocket: it holds things a component needs but which must not go on the window: a DOM node, a timer id, a previous value. `useRef(initial)` returns the same `{ current }` object on all renders; changing `current` causes no render. For a DOM node `ref={…}` on an element writes the node into `current` after commit and returns `null` when the element is removed.

```mermaid
flowchart LR
  S["state: on the shop window"] -->|change| R["re-render"]
  F["ref: in the pocket"] -->|change| N["no render"]
  F --> H["handlers and effects read and write"]
```

## A ref to a DOM node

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

Give a ref to `ref` of an element, and after the commit `ref.current` is that node.

## Ref or state

| | Ref | State |
|---|---|---|
| Change causes a render | no | yes |
| Read in render | no | yes |
| Value after changing | immediately | on the next render |
| Typical content | DOM node, timer id | what is shown |

```tsx
const ref = useRef(0);
<button onClick={() => { ref.current++; }}>{ref.current}</button>
// two clicks: ref.current is 2, no render, the button still shows 0
// after any state change elsewhere in the component it shows 2
```

## When the ref is available

```tsx
function When() {
  const ref = useRef<HTMLDivElement>(null);
  log.push(ref.current === null ? 'render null' : 'render DIV');
  useEffect(() => { log.push('effect ' + ref.current!.tagName); });
  return <div ref={ref} />;
}
// first mount:  render null | effect DIV
```

During the first render the node does not exist yet. Use refs in event handlers and effects.

## Remembering a value

```tsx
const id = useRef<ReturnType<typeof setTimeout>>(undefined);
const start = () => { clearTimeout(id.current); id.current = setTimeout(send, 1000); };
const cancel = () => clearTimeout(id.current);
```

## A scenario: a note editor with autosave

On opening the editor puts the cursor in the field (a ref to a DOM node), counts keystrokes without re-rendering (a ref value) and saves a draft 20 ms after the last keystroke (the timer id in a ref). It runs with `jsdom` ([preparation](../02-props-and-composition/basics.en.md)).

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

### Walkthrough

- `input.current` is `null` during the first render: the node does not exist yet. It appears after commit so the focus is set in an effect. After mounting `document.activeElement` is the field.
- Four keystrokes gave four updates of the `text` state and five renders in total (the first plus one per keystroke): a state change re-renders the component. The `keystrokes` counter in a ref reached 4 but reading and resetting the counter caused no new render.
- The timer is stored in `timer.current`: before starting a new one `clearTimeout` cancels the previous. Of four values one was saved, the last: `"buy milk"` (the “debounce” technique like `debounceTime` in [RxJS](../../../rxjs/modules/04-time-operators/basics.en.md)). A module variable would be shared by all editor instances while a ref gives each its own timer.
- The rule: a ref is read and changed in handlers and effects and not during render; if a value must appear on the screen it must be state.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| set focus, scroll, measure an element | a ref to a DOM node in a handler or effect | `document.querySelector` |
| store a timer id or a connection | `useRef` | a module variable (shared by all) |
| a value affects what is visible | state | a ref (the screen will not update) |
| the previous value of a prop | `useRef` + an effect | extra state |
| output outside the DOM hierarchy (a modal) | a portal (`createPortal`) | absolute positioning inside the parent |
| controlling a media player, a canvas, a third-party library | a ref to the node | re-rendering elements by hand |

Comparison with analogues: A ref resembles a class instance field (`this.timer`) and a closure variable but lives as long as the component. Direct DOM control is needed rarely; everything else goes through state. In Angular the analogue is `ViewChild`/`ElementRef` ([Angular](../../../angular/overview.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does a button with `{ref.current}` in its text show after two clicks on it?
2. Why does `input.current.focus()` in the component body fail on the first render?
3. How to save the first value within 20 ms instead of the last?

<details>
<summary>Answers</summary>

1. Nothing changes at once: clicks change `ref.current` but there is no re-render; the new value appears after any other render.
2. The DOM node is created after rendering so `input.current` is `null` and accessing `focus` throws; focus is set in an effect or handler.
3. Do not cancel the timer on new keystrokes: start it only if `timer.current` is empty and clear it after it fires (the throttle technique).

</details>

## Beginner mistakes

- ❌ Showing `ref.current` in JSX → ✅ state.
- ❌ Using a ref during render → ✅ in a handler or an effect.
- ❌ Removing a React node with `remove()` → ✅ change state.
- ❌ A module variable for a timer id → ✅ a ref: each instance gets its own.

## Summary

- `useRef` returns a stable `{ current }` object; changing it causes no re-render.
- For a DOM node a `ref` is passed to an element; `current` is filled after commit and cleared on removal.
- A ref is read and changed in handlers and effects and not during render.
- Timers, connections and counters that do not affect the screen are stored in a ref (each instance gets its own).
- If a value must be displayed it is state.

**Next:** how to pass data deep down the tree without a chain of props and how to assemble complex update logic — in [module 08](../08-context-and-reducers/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md)

## Sources

- [React: useRef](https://react.dev/reference/react/useRef)
- [React: manipulating the DOM with refs](https://react.dev/learn/manipulating-the-dom-with-refs)
