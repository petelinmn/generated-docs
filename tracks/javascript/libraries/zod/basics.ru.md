---
title: "Zod: базовая теория"
lang: ru
track: javascript
kind: library
doc: basics
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Node.js 24.15, zod 4.6.7 (ESM: `import { z } from "zod"`).

## Установка

```console
npm install zod
```

## Схемы, parse и safeParse

```js
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

console.log(User.parse({ name: "Ann", age: 30, email: "ann@example.com" }));

const bad = User.safeParse({ name: "", age: -1.5, email: "nope" });
console.log(bad.success);
console.log(bad.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
false
[ 'name: too_small', 'age: invalid_type', 'email: invalid_format' ]
```

- `parse(value)` возвращает проверенное значение или бросает `ZodError`.
- `safeParse(value)` не бросает: смотрите `success`, затем `data` или `error`.
- `error.issues` — список проблем с `path` (путь до поля), `code` и `message`.

## Примитивы и форматы

```js
import { z } from "zod";
console.log(z.string().safeParse("x").success, z.string().safeParse(1).success);
console.log(z.number().safeParse(NaN).success, z.number().safeParse(Infinity).success);
console.log(z.number().int().safeParse(1.5).success);
console.log(z.uuid().safeParse("00000000-0000-4000-8000-000000000000").success);
console.log(z.url().safeParse("https://example.com/a?b=1").success, z.url().safeParse("not a url").success);
console.log(z.iso.datetime().safeParse("2026-12-04T10:00:00Z").success);
console.log(z.enum(["draft", "published"]).parse("draft"));
console.log(z.literal(42).safeParse(41).success);
```

```text
true false
false false
false
true
true false
true
draft
false
```

`NaN` и `Infinity` числом не считаются. Форматы строк (`z.email()`, `z.uuid()`, `z.url()`, `z.iso.datetime()`) — функции верхнего уровня `z`.

## Объекты

```js
import { z } from "zod";
const Base = z.object({ id: z.number(), name: z.string() });

console.log(Base.parse({ id: 1, name: "a", extra: true }));            // unknown keys are stripped
console.log(Base.strict().safeParse({ id: 1, name: "a", extra: 1 }).success);
console.log(z.looseObject({ id: z.number() }).parse({ id: 1, extra: 1 }));

console.log(Object.keys(Base.partial().shape));
console.log(Object.keys(Base.pick({ id: true }).shape), Object.keys(Base.omit({ id: true }).shape));
console.log(Object.keys(Base.extend({ role: z.string() }).shape));
```

```text
{ id: 1, name: 'a' }
false
{ id: 1, extra: 1 }
[ 'id', 'name' ]
[ 'id' ] [ 'name' ]
[ 'id', 'name', 'role' ]
```

- `z.object` отбрасывает неизвестные ключи, `strict()` (или `z.strictObject`) — запрещает, `z.looseObject` — сохраняет.
- `partial`, `pick`, `omit`, `extend` строят новые схемы из существующих.

## Необязательные значения и значения по умолчанию

```js
import { z } from "zod";
const S = z.object({
  a: z.string().optional(),
  b: z.string().nullable(),
  c: z.string().default("dflt"),
  d: z.string().nullish(),
});

console.log(S.parse({ b: null }));
console.log(S.safeParse({}).success);                       // b is required (null allowed, undefined not)
console.log(z.string().default("x").parse(undefined), z.string().default("x").safeParse(null).success);
```

```text
{ b: null, c: 'dflt' }
false
x false
```

`optional` допускает `undefined`, `nullable` — `null`, `nullish` — оба. `default` срабатывает только на `undefined`.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [14 · Ошибки и отладка](../../modules/14-errors-and-debugging/overview.ru.md)
- Аналоги: [Python: Pydantic](../../../python/libraries/pydantic/overview.ru.md)

## Источники

- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Release notes (Zod 4)](https://zod.dev/v4)
