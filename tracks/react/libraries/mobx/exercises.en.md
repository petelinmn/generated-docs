---
title: "Exercises: MobX"
lang: en
track: react
kind: library
doc: exercises
slug: mobx
part: 2
tags: [mobx,react,state-management,observable,reactivity]
versions: "MobX 7.1, mobx-react-lite 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Exercises: MobX

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 A todo list

**Task:** a store with `add`, `toggle` and a computed count of open items.

<details><summary>Solution</summary>

```ts
import { autorun, makeAutoObservable } from 'mobx';

class Todos {
  list: { title: string; done: boolean }[] = [];
  constructor() { makeAutoObservable(this); }
  get open() { return this.list.filter((t) => !t.done).length; }
  add(title: string) { this.list.push({ title, done: false }); }
  toggle(i: number) { this.list[i].done = !this.list[i].done; }
}

const todos = new Todos();
const seen: number[] = [];
autorun(() => seen.push(todos.open));
todos.add('a'); todos.add('b'); todos.toggle(0);
console.log(seen);
```

Output `[0, 1, 2, 1]`.

</details>

## 2. 🟡 Save only when titles change

**Task:** call "save" when the list of titles changes, not when a task is ticked.

<details><summary>Solution</summary>

```ts
import { makeAutoObservable, reaction } from 'mobx';

const store = makeAutoObservable({
  list: [{ title: 'a', done: false }],
  toggle() { this.list[0].done = !this.list[0].done; },
  add(title: string) { this.list.push({ title, done: false }); },
});
const saved: string[] = [];
reaction(() => store.list.map((t) => t.title).join(','), (titles) => saved.push(titles));
store.toggle(); store.add('b');
console.log(saved);
```

Output `['a,b']`: ticking did not change the titles string.

</details>

## 3. 🔴 Only the latest load wins

**Task:** calling load again cancels the previous one.

<details><summary>Solution</summary>

```ts
import { flow, makeAutoObservable } from 'mobx';

class Search {
  result = '';
  private running?: { cancel(): void };
  constructor() { makeAutoObservable<Search, 'running'>(this, { running: false, run: false }); }
  private task = flow(function* (this: Search, q: string, ms: number) {
    yield new Promise((r) => setTimeout(r, ms));
    this.result = q;
  }).bind(this);
  run(q: string, ms: number) {
    this.running?.cancel();
    const p = this.task(q, ms);
    p.catch(() => {});          // cancellation rejects the promise
    this.running = p;
    return p;
  }
}

const search = new Search();
search.run('old', 30);
await search.run('new', 5);
await new Promise((r) => setTimeout(r, 50));
console.log(search.result);
```

It prints `new`: the old flow was cancelled and did not overwrite the result.

</details>
