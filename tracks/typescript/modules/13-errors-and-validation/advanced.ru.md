---
title: "Ошибки и валидация данных: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Ошибки и валидация данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Функции-утверждения

`asserts v is T` сужает тип *после* вызова: если проверка не прошла, функция бросает исключение.

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

function assertUser(v: unknown): asserts v is User {
  if (!isUser(v)) throw new TypeError("not a User");
}

const bad: unknown = JSON.parse('{"id":"1"}');
try {
  assertUser(bad);
  console.log(bad.name);                 // here bad is User
} catch (e) {
  console.log((e as Error).message);
}
```

```text
not a User
```

Компилятор требует, чтобы вызываемое имя имело явную аннотацию типа: присвоение в `const` без аннотации ломает утверждение.

```ts
function assertString(v: unknown): asserts v is string {
  if (typeof v !== "string") throw new TypeError("no");
}
const check = assertString;              // no explicit type annotation on the call target
const x: unknown = "a";
check(x);
```

```text
snippet.ts(6,1): error TS2775: Assertions require every name in the call target to be declared with an explicit type annotation.
```

## Тип Result

Ожидаемые ошибки можно сделать частью типа. Объединение с дискриминантом `ok` заставляет проверить результат перед использованием значения:

```ts
type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };
const ok = <T,>(value: T): Result<T, never> => ({ ok: true, value });
const err = <E,>(error: E): Result<never, E> => ({ ok: false, error });

function parsePort(s: string): Result<number, string> {
  const n = Number(s);
  return Number.isInteger(n) && n > 0 && n < 65536 ? ok(n) : err(`bad port: ${s}`);
}

for (const s of ["8080", "x", "70000"]) {
  const r = parsePort(s);
  if (r.ok) console.log("port", r.value);
  else console.log("error", r.error);
}
```

```text
port 8080
error bad port: x
error bad port: 70000
```

Без проверки `ok` обратиться к `value` нельзя:

```ts
type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };
declare const r: Result<number, string>;
console.log(r.value);
```

```text
snippet.ts(3,15): error TS2339: Property 'value' does not exist on type 'Result<number, string>'.
  Property 'value' does not exist on type '{ ok: false; error: string; }'.
```

## Исчерпывающая проверка через never

Функция `assertNever(x: never)` принимает только значение типа `never`: при добавлении нового варианта в объединение вызов не скомпилируется.

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; a: number };

function assertNever(x: never): never {
  throw new Error(`unexpected: ${JSON.stringify(x)}`);
}

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return Math.PI * s.r ** 2;
    case "square": return s.a ** 2;
    default: return assertNever(s);
  }
}
console.log(area({ kind: "square", a: 3 }));
```

```text
9
```

```ts
type Shape = { kind: "circle"; r: number } | { kind: "square"; a: number } | { kind: "tri"; b: number };
function assertNever(x: never): never { throw new Error("x"); }

function area(s: Shape): number {
  switch (s.kind) {
    case "circle": return 1;
    case "square": return 2;
    default: return assertNever(s);        // "tri" is not handled
  }
}
```

```text
snippet.ts(8,33): error TS2345: Argument of type '{ kind: "tri"; b: number; }' is not assignable to parameter of type 'never'.
```

## Несколько асинхронных операций

`Promise.allSettled` ждёт все операции и возвращает результат каждой; `reason` имеет тип `any`, его приводят вручную.

```ts
const results = await Promise.allSettled([Promise.resolve(1), Promise.reject(new Error("no")), 3]);
for (const r of results) {
  if (r.status === "fulfilled") console.log("ok", r.value);
  else console.log("fail", (r.reason as Error).message);
}
```

```text
ok 1
fail no
ok 3
```

`Promise.any` отклоняется `AggregateError`, если отклонены все:

```ts
try {
  await Promise.any([Promise.reject(new Error("a")), Promise.reject(new Error("b"))]);
} catch (e) {
  if (e instanceof AggregateError) console.log(e.errors.map((x: Error) => x.message));
}
```

```text
[ 'a', 'b' ]
```

## Освобождение ресурсов: using

Объявление `using` вызывает `[Symbol.dispose]()` при выходе из блока, в том числе при исключении. Нужен `lib: esnext.disposable`:

```ts
class Conn {
  constructor(public name: string) { console.log("open", name); }
  [Symbol.dispose]() { console.log("close", this.name); }
}

function run() {
  using c = new Conn("db");
  throw new Error("fail in " + c.name);
}
try { run(); } catch (e) { console.log((e as Error).message); }
```

```text
open db
close db
fail in db
```

## Границы системы

Проверяйте данные там, где они входят в программу: ответ HTTP, содержимое файла, `process.env`, аргументы CLI. Внутри программы доверяйте типам. Схему Zod удобно хранить рядом с типом — см. [Zod](../../libraries/zod/overview.ru.md) и рецепт проверенной конфигурации.

## Частые ошибки

- **`as User` вместо проверки** — компилятор доверяет, программа падает позже.
- **Проглатывание ошибок:** пустой `catch` скрывает причину; как минимум логируйте.
- **Потеря причины:** при перебрасывании передавайте `{ cause: e }`.
- **Бросок не-`Error`:** у строк нет стека.
- **`any` в `reason` у `allSettled`:** приведите к `Error` после проверки.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [12 · Типы для асинхронного кода](../12-async-types/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing — type predicates, assertion functions](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [TypeScript 5.2: using declarations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-2.html)
- [MDN: Promise.allSettled](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/allSettled)
