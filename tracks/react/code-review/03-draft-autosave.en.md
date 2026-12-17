---
title: "03 · Autosaving a draft"
lang: en
track: react
kind: code-review
doc: task
slug: 03-draft-autosave
part: 3
tags: [code-review]
versions: "React 19.3, TypeScript 7.0, Vitest 5"
status: draft
updated: 2026-12-16
---


# 03 · Autosaving a draft 🔴

🌐 [Русский](03-draft-autosave.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

An editor saves a draft. Requirements:

- The draft is saved 5 seconds after the **last** change; `save` receives the current text.
- The same text is never saved twice in a row.
- The label "Saved: N" shows the number of saves.
- After the component is removed nothing is saved and no timers run.

## Code

`draft-autosave.tsx`:

```typescript
import { useEffect, useState } from 'react';

export function Draft({ save }: { save: (text: string) => void }) {
  const [text, setText] = useState('');
  const [saved, setSaved] = useState(0);

  useEffect(() => {
    setInterval(() => {
      save(text);
      setSaved(saved + 1);
    }, 5000);
  }, []);

  return (
    <div>
      <textarea aria-label="Draft" value={text} onChange={(e) => setText(e.target.value)} />
      <p>Saved: {saved}</p>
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

**Line 8 · blocker · the timer is never cleared**

The effect returns no cleanup. After the component is removed the interval keeps calling `save` and updating a component that no longer exists, and in development Strict Mode two intervals start at once. Keep the id and clear it in the `return`.

**PR comment:** "Blocker: a leaked interval, cleanup is needed"

</details>

<details><summary>Problem 2</summary>

**Line 8 · important · saving every 5 seconds instead of after a pause**

The interval fires whether or not the text changed: the same text is saved over and over, and in the middle of typing a half-written phrase is saved. The requirement asks for a pause after the last change and a comparison with what is already saved.

**PR comment:** "A debounce and a comparison with what is saved are needed"

</details>

<details><summary>Problem 3</summary>

**Line 9 · blocker · a stale closure**

The effect with `[]` runs once, and the timer remembers `text` and `saved` of the **first** render for ever: an empty string is always saved and the counter sticks at 1. Values the effect reads belong in the dependencies; for deferred saving a `setTimeout` recreated on every text change fits.

**PR comment:** "Blocker: an empty text is always saved"

</details>

<details><summary>Problem 4</summary>

**Line 10 · important · a counter from a stale value**

`saved + 1` takes the value from the closure. When the new state depends on the previous one, use the functional form: `setSaved((count) => count + 1)`.

**PR comment:** "A functional state update"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 3.** `save` is needed in the dependencies of the fixed effect. If the parent passes a new function on every render the timer restarts, so the parent should give a stable function (`useCallback`) or `save` should be kept in a ref.

</details>

<details><summary>Comments that do not count</summary>

A text waiting to be saved is lost when the page closes or the component is removed; an editor should also save on leaving.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/draft-autosave.tsx](code/fixed/draft-autosave.tsx), [code/tests/draft-autosave.test.tsx](code/tests/draft-autosave.test.tsx).

```bash
cd tracks/react/code-review/code
npx vitest run draft-autosave
```

</details>

<details><summary>Related materials</summary>

- [Effects](../modules/06-effects/overview.en.md)
- [State and events](../modules/03-state-and-events/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Synchronizing with Effects](https://react.dev/learn/synchronizing-with-effects)
- [Updating state based on the previous state](https://react.dev/reference/react/useState#updating-state-based-on-the-previous-state)

</details>
