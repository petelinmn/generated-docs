---
title: "Упражнения: MobX"
lang: ru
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

# Упражнения: MobX

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Список задач

**Задача:** хранилище с `add`, `toggle` и computed-числом незавершённых.

<details><summary>Решение</summary>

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

Вывод `[0, 1, 2, 1]`.

</details>

## 2. 🟡 Сохранять только при изменении названий

**Задача:** вызывать «сохранение», когда меняется список названий, но не при отметке выполнения.

<details><summary>Решение</summary>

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

Вывод `['a,b']`: отметка не изменила строку названий.

</details>

## 3. 🔴 Только последняя загрузка побеждает

**Задача:** повторный вызов загрузки отменяет предыдущий.

<details><summary>Решение</summary>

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

Печатается `new`: старый поток отменён и не перезаписал результат.

</details>
