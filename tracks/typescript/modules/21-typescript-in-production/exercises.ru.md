---
title: "Упражнения: TypeScript в продакшене"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 21-typescript-in-production
part: 3
tags: [typescript,migration,allowjs,checkjs,jsdoc,strict,api-design,branded-types,ts-expect-error]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: TypeScript в продакшене

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Включить проверку JS

**Задача:** включите `checkJs` и посмотрите ошибки неявных параметров в `.js`.

**Ожидаемый результат:** TS7006 для параметров без типа.

<details><summary>Подсказка</summary>

`allowJs: true`, `checkJs: true`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc -p .   # allowJs, checkJs: true
src/total.js(1,23): error TS7006: Parameter 'items' implicitly has an 'any' type.
src/total.js(2,24): error TS7006: Parameter 's' implicitly has an 'any' type.
src/total.js(2,27): error TS7006: Parameter 'i' implicitly has an 'any' type.
```

</details>

## 2. 🟡 JSDoc вместо переименования

**Задача:** добавьте JSDoc-типы к функции и поймайте неверный вызов.

**Ожидаемый результат:** ошибка TS2322 в вызове.

<details><summary>Подсказка</summary>

теги `@param` и `@returns`.

</details>

<details><summary>Решение</summary>

`src/total.js`:

```js
/**
 * @param {{ price: number }[]} items
 * @returns {number}
 */
export function total(items) {
  return items.reduce((s, i) => s + i.price, 0);
}

total([{ price: "10" }]);
```

```console
$ npx tsc -p .
src/total.js(9,10): error TS2322: Type 'string' is not assignable to type 'number'.
```

</details>

## 3. 🔴 Бренды идентификаторов

**Задача:** сделайте `UserId` и `OrderId` несовместимыми.

**Ожидаемый результат:** передача `OrderId` в функцию для `UserId` даёт ошибку.

<details><summary>Подсказка</summary>

пересечение `string & { readonly __brand: ... }`.

</details>

<details><summary>Решение</summary>

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

const userId = (s: string) => s as UserId;
const orderId = (s: string) => s as OrderId;

function loadUser(id: UserId): string {
  return `user:${id}`;
}

console.log(loadUser(userId("u1")));
// @ts-expect-error an OrderId is not a UserId
loadUser(orderId("o1"));
```

```text
user:u1
```

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

declare const o: OrderId;
declare function loadUser(id: UserId): string;
loadUser(o);
loadUser("u1");
```

```text
snippet.ts(7,10): error TS2345: Argument of type 'OrderId' is not assignable to parameter of type 'UserId'.
  Type 'OrderId' is not assignable to type '{ readonly __brand: "UserId"; }'.
    Types of property '__brand' are incompatible.
      Type '"OrderId"' is not assignable to type '"UserId"'.
snippet.ts(8,10): error TS2345: Argument of type 'string' is not assignable to parameter of type 'UserId'.
  Type 'string' is not assignable to type '{ readonly __brand: "UserId"; }'.
```

</details>
