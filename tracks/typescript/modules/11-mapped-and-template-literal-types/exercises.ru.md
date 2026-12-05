---
title: "Упражнения: отображаемые и шаблонные типы"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 11-mapped-and-template-literal-types
part: 2
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: отображаемые и шаблонные типы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Тип флагов

**Задача:** напишите `Flags<T>` — объект с теми же ключами, но значениями `boolean`; создайте `Flags<{ dark: string; beta: number }>`.

**Ожидаемый результат:** `{ dark: true, beta: false }`.

<details><summary>Подсказка</summary>

`{ [K in keyof T]: boolean }`.

</details>

<details><summary>Решение</summary>

```ts
type Flags<T> = { [K in keyof T]: boolean };
const f: Flags<{ dark: string; beta: number }> = { dark: true, beta: false };
console.log(f);
```

```text
{ dark: true, beta: false }
```

</details>

## 2. 🟡 Геттеры

**Задача:** напишите `Getters<T>`, превращающий `{ name: string; age: number }` в `{ getName(): string; getAge(): number }`, и реализуйте объект этого типа.

**Ожидаемый результат:** `Ann 30`.

<details><summary>Подсказка</summary>

`as` с `Capitalize<string & K>`.

</details>

<details><summary>Решение</summary>

```ts
type Getters<T> = { [K in keyof T as `get${Capitalize<string & K>}`]: () => T[K] };
type P = { name: string; age: number };
const g: Getters<P> = { getName: () => "Ann", getAge: () => 30 };
console.log(g.getName(), g.getAge());
```

```text
Ann 30
```

</details>

## 3. 🔴 Типизированный эмиттер событий

**Задача:** по типу `{ open: { id: number }; close: undefined }` постройте тип обработчиков `{ onOpen: (p: { id: number }) => void; onClose: (p: undefined) => void }` и реализуйте объект.

**Ожидаемый результат:** `opened 7` и `closed`.

<details><summary>Подсказка</summary>

``as `on${Capitalize<string & K>}` ``.

</details>

<details><summary>Решение</summary>

```ts
type Events = { open: { id: number }; close: undefined };
type Handlers<E> = { [K in keyof E as `on${Capitalize<string & K>}`]: (p: E[K]) => void };

const h: Handlers<Events> = {
  onOpen: (p) => console.log("opened", p.id),
  onClose: () => console.log("closed"),
};
h.onOpen({ id: 7 });
h.onClose(undefined);
```

```text
opened 7
closed
```

</details>
