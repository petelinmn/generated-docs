---
title: "Типы для асинхронного кода: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 12-async-types
part: 2
tags: [typescript,async-await,promise,awaited,async-iterator,async-generator]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Типы для асинхронного кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Дженерики](../06-generics/overview.ru.md), [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/basics.ru.md) · Все примеры проверены: TypeScript 7.0.2 (`strict`, `module: nodenext`), Node.js 24.15, запуск через `tsx`.

Приём, который встретится ниже: присваивание `const x: never = значение` намеренно вызывает ошибку, и в её тексте компилятор показывает выведенный тип значения.

## Зачем типы для асинхронного кода

Промис в JavaScript — просто объект; без типов легко перепутать «значение» и «обещание значения». TypeScript делает это различие видимым: `Promise<User>` и `User` — разные типы, и компилятор не даст использовать одно вместо другого.

## Async-функции и Promise

```ts
interface User { id: number; name: string }

async function getUser(id: number): Promise<User> {
  return { id, name: `user${id}` };      // a plain value: TypeScript wraps it into Promise<User>
}

const user = await getUser(1);            // await unwraps Promise<User> into User
console.log(user.name);
```

```text
user1
```

- Внутри `async`-функции вы возвращаете обычное значение `User`, снаружи получаете `Promise<User>`.
- Аннотация возвращаемого типа обязана быть `Promise<...>`:

```ts
async function count(): number {
  return 1;
}
```

```text
snippet.ts(1,25): error TS1064: The return type of an async function or method must be the global Promise<T> type. Did you mean to write 'Promise<number>'?
```

- Если аннотации нет, тип выводится: для `return 1` это `Promise<number>`.
- Функция без значимого результата возвращает `Promise<void>`:

```ts
async function save(): Promise<void> {
  await Promise.resolve();
}

const r = await save();
console.log(r);
```

```text
undefined
```

## Забытый await

Компилятор сообщает о забытом `await` только там, где тип промиса явно не подходит: при обращении к свойству и в условии.

```ts
interface User { id: number; name: string }
declare function getUser(id: number): Promise<User>;
declare function isAdmin(id: number): Promise<boolean>;

async function main() {
  const user = getUser(1);
  console.log(user.name);
  if (isAdmin(1)) {
    console.log("admin");
  }
}
```

```text
snippet.ts(7,20): error TS2339: Property 'name' does not exist on type 'Promise<User>'.
snippet.ts(8,7): error TS2801: This condition will always return true since this 'Promise<boolean>' is always defined.
```

Ошибка `TS2801` специально предупреждает: промис всегда истинен, поэтому `if (isAdmin(1))` выполнится при любом результате. В остальных местах (например, вызов без `await` как отдельная инструкция) ошибки не будет: см. [плавающие промисы](advanced.ru.md#плавающие-промисы).

## Создание промиса: new Promise

```ts
function delay<T>(ms: number, value: T): Promise<T> {
  return new Promise<T>((resolve) => setTimeout(() => resolve(value), ms));
}

console.log(await delay(5, "ok"));

const lost = new Promise((resolve) => resolve(1));   // without <T> it is Promise<unknown>
const n: number = await lost;
```

```text
snippet.ts(8,7): error TS2322: Type 'unknown' is not assignable to type 'number'.
```

У `new Promise` есть параметр типа. Без него вывод даёт `Promise<unknown>`, и результат нельзя использовать как `number`. Пишите `new Promise<T>(...)`.

## Ошибки в catch

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {                     // strict: e is unknown, not any
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}

try {
  await fail();
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(15,15): error TS18046: 'e' is of type 'unknown'.
```

В режиме `strict` (опция `useUnknownInCatchVariables`) переменная в `catch` имеет тип `unknown`: бросить можно что угодно, не только `Error`. Сужайте тип проверкой:

```ts
async function fail(): Promise<never> {
  throw new Error("boom");
}

try {
  await fail();
} catch (e) {
  if (e instanceof Error) console.log("Error:", e.message);
  else console.log("not an Error:", e);
}
```

```text
Error: boom
```

Подробнее о проверках на границах — в модуле [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md).

## Несколько промисов: Promise.all

```ts
const a = Promise.resolve(1);
const b = Promise.resolve("two");

const [n, s] = await Promise.all([a, b]);
const first: never = n;        // reveal the inferred types
const second: never = s;
const list = await Promise.all([a, a, a]);
const l: never = list;
```

```text
snippet.ts(5,7): error TS2322: Type 'number' is not assignable to type 'never'.
snippet.ts(6,7): error TS2322: Type 'string' is not assignable to type 'never'.
snippet.ts(8,7): error TS2322: Type '[number, number, number]' is not assignable to type 'never'.
```

`Promise.all` принимает массив-кортеж и возвращает кортеж результатов: типы позиций сохраняются, значения не-промисов (`true`) тоже допустимы:

```ts
const wait = <T,>(ms: number, v: T) => new Promise<T>((r) => setTimeout(r, ms, v));
const [n, s, flag] = await Promise.all([wait(5, 1), wait(1, "two"), true]);
console.log(n + 1, s.toUpperCase(), flag);
```

```text
2 TWO true
```

## Ошибки новичков

- Аннотировать `async`-функцию типом `T`, а не `Promise<T>`.
- Использовать `new Promise(...)` без `<T>` и получать `unknown`.
- Считать, что `forEach(async ...)` дождётся колбэков: тип это не проверяет (см. [продвинутую теорию](advanced.ru.md#плавающие-промисы)).
- Писать `catch (e)` и сразу `e.message`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md), [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [JavaScript: промисы и async/await](../../../javascript/modules/12-promises-and-async-await/basics.ru.md)

## Источники

- [TypeScript Handbook: Everyday Types](https://www.typescriptlang.org/docs/handbook/2/everyday-types.html)
- [TypeScript: TSConfig, useUnknownInCatchVariables](https://www.typescriptlang.org/tsconfig/#useUnknownInCatchVariables)
- [TypeScript 4.5: тип Awaited](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#the-awaited-type-and-promise-improvements)
