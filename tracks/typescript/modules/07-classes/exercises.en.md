---
title: "Exercises: classes"
lang: en
track: typescript
kind: module
doc: exercises
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Exercises: classes

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were checked with TypeScript 7.0.2 on Node.js 24.

## 1. 🟢 An account

**Task:** create a class `Account` with a private balance, methods `deposit`/`withdraw` (cannot go negative, throw `Error`) and a getter `balance`.

**Expected result:** `70` and `insufficient funds`.

<details><summary>Hint</summary>

`#balance` and `get balance()`.

</details>

<details><summary>Solution</summary>

```ts
class Account {
  #balance = 0;
  get balance(): number { return this.#balance; }
  deposit(n: number): void { this.#balance += n; }
  withdraw(n: number): void {
    if (n > this.#balance) throw new Error("insufficient funds");
    this.#balance -= n;
  }
}
const a = new Account();
a.deposit(100);
a.withdraw(30);
console.log(a.balance);
try { a.withdraw(500); } catch (e) { console.log((e as Error).message); }
```

```text
70
insufficient funds
```

</details>

## 2. 🟡 An abstract shape

**Task:** make an `abstract class Shape` with an abstract `area()` and a method `describe()`; implement `Rect` and `Circle` and print the descriptions.

**Expected result:** `rect=6.00`, `circle=3.14`.

<details><summary>Hint</summary>

`describe` calls `this.area()`.

</details>

<details><summary>Solution</summary>

```ts
abstract class Shape {
  abstract readonly name: string;
  abstract area(): number;
  describe(): string { return `${this.name}=${this.area().toFixed(2)}`; }
}
class Rect extends Shape {
  readonly name = "rect";
  constructor(private w: number, private h: number) { super(); }
  area() { return this.w * this.h; }
}
class Circle extends Shape {
  readonly name = "circle";
  constructor(private r: number) { super(); }
  area() { return Math.PI * this.r ** 2; }
}
console.log([new Rect(2, 3), new Circle(1)].map((s) => s.describe()).join(", "));
```

```text
rect=6.00, circle=3.14
```

</details>

## 3. 🔴 A chain with this

**Task:** write a `QueryBuilder` with methods `select`, `from`, `where` that return `this`, and `build()`; then a subclass `PgQueryBuilder` with `limit` — the chain must compile in any order.

**Expected result:** `SELECT a FROM t WHERE a > 1 LIMIT 5`.

<details><summary>Hint</summary>

the result type of the methods is `this`.

</details>

<details><summary>Solution</summary>

```ts
class QueryBuilder {
  protected parts: string[] = [];
  select(cols: string): this { this.parts.push(`SELECT ${cols}`); return this; }
  from(table: string): this { this.parts.push(`FROM ${table}`); return this; }
  where(cond: string): this { this.parts.push(`WHERE ${cond}`); return this; }
  build(): string { return this.parts.join(" "); }
}
class PgQueryBuilder extends QueryBuilder {
  limit(n: number): this { this.parts.push(`LIMIT ${n}`); return this; }
}
console.log(new PgQueryBuilder().select("a").from("t").where("a > 1").limit(5).build());
```

```text
SELECT a FROM t WHERE a > 1 LIMIT 5
```

</details>
