---
title: "Упражнения: объединения и сужение"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 05-unions-and-narrowing
part: 1
tags: [typescript,union-types,intersection-types,narrowing,discriminated-union,type-guard,never]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: объединения и сужение

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Формат идентификатора

**Задача:** напишите `fmt(id: string | number): string`: число — с ведущими нулями до 4 знаков, строка — в верхнем регистре.

**Ожидаемый результат:** `0042` и `AB`.

<details><summary>Подсказка</summary>

`typeof id === "number"`.

</details>

<details><summary>Решение</summary>

```ts
function fmt(id: string | number): string {
  return typeof id === "number" ? String(id).padStart(4, "0") : id.toUpperCase();
}
console.log(fmt(42), fmt("ab"));
```

```text
0042 AB
```

</details>

## 2. 🟡 Размеченные события

**Задача:** опишите события `{ type: "click"; x: number; y: number }`, `{ type: "key"; key: string }`, `{ type: "close" }` и функцию `describe(e)` с проверкой исчерпывающести.

**Ожидаемый результат:** `click@1,2`, `key:a`, `close`.

<details><summary>Подсказка</summary>

`switch (e.type)` и `never` в `default`.

</details>

<details><summary>Решение</summary>

```ts
type Ev =
  | { type: "click"; x: number; y: number }
  | { type: "key"; key: string }
  | { type: "close" };

function describe(e: Ev): string {
  switch (e.type) {
    case "click": return `click@${e.x},${e.y}`;
    case "key": return `key:${e.key}`;
    case "close": return "close";
    default: {
      const unreachable: never = e;
      return unreachable;
    }
  }
}
console.log([{ type: "click", x: 1, y: 2 }, { type: "key", key: "a" }, { type: "close" }].map((e) => describe(e as Ev)).join(", "));
```

```text
click@1,2, key:a, close
```

</details>

## 3. 🔴 Result и цепочка

**Задача:** реализуйте `type Result<T> = { ok: true; value: T } | { ok: false; error: string }` и функцию `map<T, U>(r: Result<T>, f: (t: T) => U): Result<U>`. Примените её к успешному и неуспешному результатам.

**Ожидаемый результат:** `{ ok: true, value: 6 }` и `{ ok: false, error: 'bad' }`.

<details><summary>Подсказка</summary>

ветка `r.ok` сужает `r`.

</details>

<details><summary>Решение</summary>

```ts
type Result<T> = { ok: true; value: T } | { ok: false; error: string };

function map<T, U>(r: Result<T>, f: (t: T) => U): Result<U> {
  return r.ok ? { ok: true, value: f(r.value) } : r;
}

console.log(map({ ok: true, value: 3 }, (n) => n * 2), map({ ok: false, error: "bad" }, (n: number) => n * 2));
```

```text
{ ok: true, value: 6 } { ok: false, error: 'bad' }
```

</details>
