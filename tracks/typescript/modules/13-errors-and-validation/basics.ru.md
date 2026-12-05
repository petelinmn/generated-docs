---
title: "Ошибки и валидация данных: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 13-errors-and-validation
part: 2
tags: [typescript,error-handling,unknown,type-guards,assertion-functions,result-type,validation,zod]
versions: "TypeScript 7.0.2, Node.js 24.15, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Ошибки и валидация данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15; пример с Zod — на zod 4.6.7.

## unknown в catch

Бросить можно любое значение, поэтому тип переменной `catch` — `unknown`. Обращаться к `e.message` напрямую нельзя:

```ts
try {
  JSON.parse("{");
} catch (e) {
  console.log(e.message);
}
```

```text
snippet.ts(4,15): error TS18046: 'e' is of type 'unknown'.
```

Аннотация допускает только `unknown` и `any`:

```ts
try { throw 1; } catch (e: string) { }
```

```text
snippet.ts(1,28): error TS1196: Catch clause variable type annotation must be 'any' or 'unknown' if specified.
```

Типичное решение — функция-нормализатор:

```ts
function toError(e: unknown): Error {
  if (e instanceof Error) return e;
  return new Error(typeof e === "string" ? e : JSON.stringify(e));
}

try {
  throw "plain string";
} catch (e) {
  console.log(toError(e).message);
}
try {
  throw { code: 7 };
} catch (e) {
  console.log(toError(e).message);
}
```

```text
plain string
{"code":7}
```

## Собственные ошибки

Класс ошибки наследует `Error`, задаёт `name` и может нести дополнительные данные. Параметр `cause` сохраняет исходную причину:

```ts
class HttpError extends Error {
  constructor(readonly status: number, message: string, options?: ErrorOptions) {
    super(message, options);
    this.name = "HttpError";
  }
}

try {
  try {
    throw new TypeError("socket closed");
  } catch (e) {
    throw new HttpError(502, "upstream failed", { cause: e });
  }
} catch (e) {
  if (e instanceof HttpError) {
    console.log(e.name, e.status, e.message);
    console.log(e.cause instanceof TypeError, (e.cause as Error).message);
  }
}
```

```text
HttpError 502 upstream failed
true socket closed
```

## try / finally

Блок `finally` выполняется всегда — и после `return`, и после исключения:

```ts
function f(): number {
  try { return 1; } finally { console.log("cleanup"); }
}
console.log(f());
```

```text
cleanup
1
```

## Проверка данных из внешнего мира

`JSON.parse` возвращает `any`, и опечатка в имени поля остаётся незамеченной. Присвойте результат `unknown`, и компилятор потребует проверку:

```ts
const data = JSON.parse('{"name":"Ann"}');       // any: the typo below is not caught
const typed: unknown = JSON.parse('{"name":"Ann"}');
console.log(data.nme);
console.log(typed.name);
```

```text
snippet.ts(4,13): error TS18046: 'typed' is of type 'unknown'.
```

## Защитники типов

Функция с возвращаемым типом `v is T` сужает тип в ветке `if`:

```ts
interface User { id: number; name: string }

function isUser(v: unknown): v is User {
  return typeof v === "object" && v !== null
    && "id" in v && typeof v.id === "number"
    && "name" in v && typeof v.name === "string";
}

const raw: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(raw)) console.log(raw.name.toUpperCase());
```

```text
ANN
```

## Схема Zod

Схема проверяет данные во время выполнения и выводит тип; подробности — в [материале по Zod](../../libraries/zod/overview.ru.md). Пример в начале обзора показывает `safeParse` и `parse`.

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)

## Источники

- [TypeScript Handbook: Narrowing](https://www.typescriptlang.org/docs/handbook/2/narrowing.html)
- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
