---
title: "Упражнения: объекты и интерфейсы"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 03-objects-and-interfaces
part: 1
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: объекты и интерфейсы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Интерфейс товара

**Задача:** опишите `interface Product { id: number; title: string; price: number; tags?: string[] }` и функцию `total(items)`, суммирующую цены.

**Ожидаемый результат:** `30`.

<details><summary>Подсказка</summary>

`reduce`.

</details>

<details><summary>Решение</summary>

```ts
interface Product { id: number; title: string; price: number; tags?: string[] }

function total(items: readonly Product[]): number {
  return items.reduce((sum, p) => sum + p.price, 0);
}

console.log(total([{ id: 1, title: "a", price: 10 }, { id: 2, title: "b", price: 20, tags: ["x"] }]));
```

```text
30
```

</details>

## 2. 🟡 Расширение интерфейса

**Задача:** создайте `interface Entity { id: number }`, `interface Timestamped { createdAt: Date }` и `Post`, наследующий оба и добавляющий `title`. Напишите `describe(p: Post)`.

**Ожидаемый результат:** `#1 Hello (1970-01-01)`.

<details><summary>Подсказка</summary>

`interface Post extends Entity, Timestamped`.

</details>

<details><summary>Решение</summary>

```ts
interface Entity { id: number }
interface Timestamped { createdAt: Date }
interface Post extends Entity, Timestamped { title: string }

function describe(p: Post): string {
  return `#${p.id} ${p.title} (${p.createdAt.toISOString().slice(0, 10)})`;
}

console.log(describe({ id: 1, title: "Hello", createdAt: new Date(0) }));
```

```text
#1 Hello (1970-01-01)
```

</details>

## 3. 🔴 Типобезопасный доступ

**Задача:** напишите `pluck<T, K extends keyof T>(items: T[], key: K): T[K][]`. Покажите, что для `{ id: number; name: string }` результат по ключу `name` — `string[]`.

**Ожидаемый результат:** `['Ann', 'Bob']`.

<details><summary>Подсказка</summary>

`items.map((i) => i[key])`.

</details>

<details><summary>Решение</summary>

```ts
function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map((i) => i[key]);
}

const people = [{ id: 1, name: "Ann" }, { id: 2, name: "Bob" }];
const names: string[] = pluck(people, "name");
console.log(names);
```

```text
[ 'Ann', 'Bob' ]
```

</details>
