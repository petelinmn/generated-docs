---
title: "Упражнения: классы"
lang: ru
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

# Упражнения: классы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Счёт

**Задача:** создайте класс `Account` с приватным балансом, методами `deposit`/`withdraw` (нельзя уйти в минус, бросать `Error`) и геттером `balance`.

**Ожидаемый результат:** `70` и `insufficient funds`.

<details><summary>Подсказка</summary>

`#balance` и `get balance()`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Абстрактная фигура

**Задача:** сделайте `abstract class Shape` с абстрактным `area()` и методом `describe()`; реализуйте `Rect` и `Circle` и выведите описания.

**Ожидаемый результат:** `rect=6.00`, `circle=3.14`.

<details><summary>Подсказка</summary>

`describe` вызывает `this.area()`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Цепочка с this

**Задача:** напишите `QueryBuilder` с методами `select`, `from`, `where`, возвращающими `this`, и `build()`; затем подкласс `PgQueryBuilder` с `limit` — цепочка должна компилироваться в любом порядке.

**Ожидаемый результат:** `SELECT a FROM t WHERE a > 1 LIMIT 5`.

<details><summary>Подсказка</summary>

тип результата методов — `this`.

</details>

<details><summary>Решение</summary>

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
