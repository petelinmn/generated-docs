---
title: "Функции: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 04-functions
part: 1
tags: [typescript,functions,overloads,this,void,type-guard,assertion-function,contextual-typing]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15.

## Параметры и результат

```ts
function add(a: number, b: number): number {
  return a + b;
}
const mul = (a: number, b: number) => a * b;       // the return type is inferred

console.log(add(2, 3), mul(2, 3));
```

```text
5 6
```

Число и типы аргументов проверяются при вызове:

```ts
function add(a: number, b: number): number { return a + b; }
add(1);
add(1, 2, 3);
add("1", 2);
```

```text
snippet.ts(2,1): error TS2554: Expected 2 arguments, but got 1.
snippet.ts(3,11): error TS2554: Expected 2 arguments, but got 3.
snippet.ts(4,5): error TS2345: Argument of type 'string' is not assignable to parameter of type 'number'.
```

## Необязательные, по умолчанию и остаточные параметры

```ts
function greet(name: string, greeting = "Hello", punct?: string): string {
  return `${greeting}, ${name}${punct ?? "!"}`;
}
console.log(greet("Ann"), greet("Bob", "Hi"), greet("Cy", "Yo", "?"));

function sum(...nums: number[]): number {
  return nums.reduce((a, b) => a + b, 0);
}
console.log(sum(), sum(1, 2, 3));
```

```text
Hello, Ann! Hi, Bob! Yo, Cy?
0 6
```

Параметр с значением по умолчанию автоматически необязателен, а его тип выводится из значения. Необязательный параметр не может стоять перед обязательным.

## Типы функций

```ts
type BinaryOp = (a: number, b: number) => number;
const ops: Record<string, BinaryOp> = {
  add: (a, b) => a + b,          // parameter types come from the context
  sub: (a, b) => a - b,
};
console.log(ops.add(5, 3), ops.sub(5, 3));

function apply(op: BinaryOp, x: number, y: number) {
  return op(x, y);
}
console.log(apply(Math.max, 3, 9));
```

```text
8 2
9
```

Параметры `a` и `b` в литерале не аннотированы: типы приходят из `BinaryOp`. Такой вывод называется контекстной типизацией.

```ts
function bad(x) {
  return x;
}
const arr = [1, 2, 3].map((n) => n * 2);   // contextual typing: n is number
```

```text
snippet.ts(1,14): error TS7006: Parameter 'x' implicitly has an 'any' type.
```

Без контекста параметр получает неявный `any`, что запрещено режимом `noImplicitAny`.

## void

```ts
function log(msg: string): void {
  console.log(msg);
}
const r = log("hi");
console.log(r);

const callbacks: Array<() => void> = [];
callbacks.push(() => 42);          // a callback typed void may return a value
console.log(callbacks[0]());
```

```text
hi
undefined
42
```

```ts
function f(): void {
  return 42;
}
```

```text
snippet.ts(2,3): error TS2322: Type 'number' is not assignable to type 'void'.
```

Функция с аннотацией `: void` не может вернуть значение, но *тип функции* `() => void` принимает функции с любым результатом: возвращаемое значение просто игнорируется.

## Вывод типа результата

```ts
function parse(s: string) {
  if (s === "") return null;
  return Number(s);
}
const r = parse("5");                     // number | null
console.log(r === null ? "empty" : r + 1);
type R = ReturnType<typeof parse>;
const check: R = null;
console.log(check);
```

```text
6
null
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [04 · Функции (JavaScript)](../../../javascript/modules/04-functions/overview.ru.md)

## Источники

- [TypeScript Handbook: More on Functions](https://www.typescriptlang.org/docs/handbook/2/functions.html)
- [TypeScript Handbook: Everyday Types — Functions](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html#functions)
