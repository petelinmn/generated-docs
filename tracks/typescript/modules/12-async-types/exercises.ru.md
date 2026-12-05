---
title: "Упражнения: типы для асинхронного кода"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: типы для асинхронного кода

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Загрузка пользователей

**Задача:** опишите `interface User`, асинхронную `fetchUser(id): Promise<User | undefined>` (данные из `Map`) и `fetchMany(ids)`, которая возвращает `Promise<User[]>` без `undefined` (отфильтруйте).

**Ожидаемый результат:** `['Ann', 'Bob']`.

<details><summary>Подсказка</summary>

`Promise.all(ids.map(fetchUser))`, затем `filter` с защитником типа `(u): u is User`.

</details>

<details><summary>Решение</summary>

```ts
interface User { id: number; name: string }

const db = new Map<number, User>([[1, { id: 1, name: "Ann" }], [2, { id: 2, name: "Bob" }]]);

async function fetchUser(id: number): Promise<User | undefined> {
  return db.get(id);
}

async function fetchMany(ids: number[]): Promise<User[]> {
  const users = await Promise.all(ids.map(fetchUser));
  return users.filter((u): u is User => u !== undefined);
}

console.log((await fetchMany([1, 99, 2])).map((u) => u.name));
```

```text
[ 'Ann', 'Bob' ]
```

</details>

## 2. 🟡 Сбор результатов

**Задача:** напишите `settleAll<T>(items: Promise<T>[])`, которая возвращает `{ values: T[]; errors: unknown[] }`. Типы должны сохраняться: `values` для `Promise<number>[]` — `number[]`.

**Ожидаемый результат:** `{ values: [1, 3], errors: ['bad'] }`.

<details><summary>Подсказка</summary>

`Promise.allSettled`, затем цикл с проверкой `status`.

</details>

<details><summary>Решение</summary>

```ts
async function settleAll<T>(items: Promise<T>[]): Promise<{ values: T[]; errors: unknown[] }> {
  const values: T[] = [];
  const errors: unknown[] = [];
  for (const r of await Promise.allSettled(items)) {
    if (r.status === "fulfilled") values.push(r.value);
    else errors.push(r.reason);
  }
  return { values, errors };
}

const out = await settleAll([Promise.resolve(1), Promise.reject("bad"), Promise.resolve(3)]);
const total: number = out.values.reduce((a, b) => a + b, 0);   // values is number[]
console.log(out, total);
```

```text
{ values: [ 1, 3 ], errors: [ 'bad' ] } 4
```

</details>

## 3. 🟡 Ограничение параллелизма

**Задача:** напишите `mapLimit<T, R>(items, limit, fn)`, которая запускает не более `limit` вызовов `fn` одновременно и сохраняет порядок результатов. Выведите максимальное число одновременных вызовов.

**Ожидаемый результат:** `[2, 4, 6, 8, 10]` и `max 2`.

<details><summary>Подсказка</summary>

общий индекс `next` и `limit` «рабочих» циклов `while`, выполняемых через `Promise.all`.

</details>

<details><summary>Решение</summary>

```ts
async function mapLimit<T, R>(items: readonly T[], limit: number, fn: (item: T, i: number) => Promise<R>): Promise<R[]> {
  const results = new Array<R>(items.length);
  let next = 0;
  async function worker(): Promise<void> {
    while (next < items.length) {
      const i = next++;
      results[i] = await fn(items[i], i);
    }
  }
  await Promise.all(Array.from({ length: Math.min(limit, items.length) }, worker));
  return results;
}

let running = 0;
let max = 0;
const doubled = await mapLimit([1, 2, 3, 4, 5], 2, async (n) => {
  running++;
  max = Math.max(max, running);
  await new Promise((r) => setTimeout(r, 5));
  running--;
  return n * 2;
});
console.log(doubled, "max", max);
```

```text
[ 2, 4, 6, 8, 10 ] max 2
```

</details>

## 4. 🔴 Постраничный генератор

**Задача:** напишите `paginate<T>(fetchPage: (page: number) => Promise<T[]>): AsyncGenerator<T, void, undefined>`, который выдаёт элементы страниц до первой пустой, и функцию `take`, возвращающую первые `n` элементов любого `AsyncIterable<T>` в массиве `T[]`.

**Ожидаемый результат:** `[1, 2, 3]`.

<details><summary>Подсказка</summary>

`async function*` и `for await`; в `take` выйдите из цикла через `break`.

</details>

<details><summary>Решение</summary>

```ts
async function* paginate<T>(fetchPage: (page: number) => Promise<T[]>): AsyncGenerator<T, void, undefined> {
  for (let page = 1; ; page++) {
    const items = await fetchPage(page);
    if (items.length === 0) return;
    yield* items;
  }
}

async function take<T>(source: AsyncIterable<T>, n: number): Promise<T[]> {
  const out: T[] = [];
  if (n <= 0) return out;
  for await (const item of source) {
    out.push(item);
    if (out.length >= n) break;
  }
  return out;
}

const pages = [[1, 2], [3, 4], [5], []];
console.log(await take(paginate(async (p) => pages[p - 1] ?? []), 3));
```

```text
[ 1, 2, 3 ]
```

</details>
