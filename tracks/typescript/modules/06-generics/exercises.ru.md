---
title: "Упражнения: дженерики"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 06-generics
part: 1
tags: [typescript,generics,type-parameters,constraints,keyof,inference,variance]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: дженерики

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Обёртка

**Задача:** напишите `wrap<T>(value: T): { value: T }` и покажите, что `wrap(5).value` — `number`.

**Ожидаемый результат:** `6`.

<details><summary>Подсказка</summary>

тип выводится.

</details>

<details><summary>Решение</summary>

```ts
function wrap<T>(value: T): { value: T } {
  return { value };
}
const n: number = wrap(5).value;
console.log(n + 1);
```

```text
6
```

</details>

## 2. 🟡 Группировка

**Задача:** напишите `groupBy<T, K extends string>(items: T[], key: (t: T) => K): Record<K, T[]>`; сгруппируйте слова по длине-строке.

**Ожидаемый результат:** `{ '2': ['ab'], '3': ['abc', 'xyz'] }`.

<details><summary>Подсказка</summary>

`Partial<Record<K, T[]>>` внутри, приведение результата.

</details>

<details><summary>Решение</summary>

```ts
function groupBy<T, K extends string>(items: T[], key: (t: T) => K): Record<K, T[]> {
  const out: Partial<Record<K, T[]>> = {};
  for (const item of items) {
    (out[key(item)] ??= []).push(item);
  }
  return out as Record<K, T[]>;
}
console.log(groupBy(["abc", "ab", "xyz"], (s) => String(s.length)));
```

```text
{ '2': [ 'ab' ], '3': [ 'abc', 'xyz' ] }
```

</details>

## 3. 🔴 Типизированный эмиттер

**Задача:** реализуйте класс `Emitter<E extends Record<string, unknown>>` с методами `on(name, handler)` и `emit(name, payload)`, где тип полезной нагрузки определяется именем события.

**Ожидаемый результат:** `hello Ann` и `3`.

<details><summary>Подсказка</summary>

`K extends keyof E` и `E[K]`.

</details>

<details><summary>Решение</summary>

```ts
class Emitter<E extends Record<string, unknown>> {
  private handlers: { [K in keyof E]?: Array<(p: E[K]) => void> } = {};

  on<K extends keyof E>(name: K, handler: (p: E[K]) => void): void {
    (this.handlers[name] ??= []).push(handler);
  }
  emit<K extends keyof E>(name: K, payload: E[K]): void {
    this.handlers[name]?.forEach((h) => h(payload));
  }
}

const em = new Emitter<{ greet: string; count: number }>();
em.on("greet", (s) => console.log("hello", s));
em.on("count", (n) => console.log(n + 1));
em.emit("greet", "Ann");
em.emit("count", 2);
```

```text
hello Ann
3
```

</details>
