---
title: "Zod: базовая теория"
lang: ru
track: typescript
kind: library
doc: basics
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены компилятором `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15, zod 4.6.7. Библиотека протестирована с TypeScript 5.5 и новее и требует включённого режима `strict` в `tsconfig.json`.

## Установка

```console
npm install zod
```

## Схема и тип

```ts
import { z } from "zod";
const User = z.object({
  name: z.string().min(1),
  age: z.number().int().min(0),
  email: z.email(),
});

type User = z.infer<typeof User>;

const ok: User = User.parse({ name: "Ann", age: 30, email: "ann@example.com" });
console.log(ok);

const raw: unknown = JSON.parse('{"name":"","age":-1,"email":"nope"}');
const r = User.safeParse(raw);
if (!r.success) {
  console.log(r.error.issues.map((i) => `${i.path.join(".")}: ${i.code}`));
}
```

```text
{ name: 'Ann', age: 30, email: 'ann@example.com' }
[ 'name: too_small', 'age: too_small', 'email: invalid_format' ]
```

- `User` — значение (схема), `type User` — тип; у них одно имя, это допустимо в TypeScript.
- `parse` возвращает значение типа `User` или бросает `ZodError`.
- `JSON.parse` возвращает `any`: компилятор ничего не проверяет. Схема превращает такое значение в проверенное:

```ts
import { z } from "zod";
const data = JSON.parse('{"a":1}');   // any: no checking at all
const n: string = data.a;             // compiles, but is wrong
console.log(typeof n);
const typed = z.object({ a: z.string() }).safeParse(data);
console.log(typed.success);
```

```text
number
false
```

Неправильный тип `n` компилятор пропустил: `JSON.parse` вернул `any`, поэтому `typeof n` оказался `number` вопреки аннотации. `safeParse` с тем же значением честно сообщает `false`.

Схема и тип согласованы: присвоить значение неверной формы переменной типа `z.infer` компилятор не даст:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
type S = z.infer<typeof S>;
const s: S = { id: "1" };
```

```console
$ tsc --noEmit --strict
snippet.ts(4,16): error TS2322: Type 'string' is not assignable to type 'number'.
```

## Результат safeParse и сужение типа

`safeParse` возвращает объединение двух вариантов, поэтому до проверки `success` обращаться к `data` нельзя:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
const r = S.safeParse({ id: 1 });
console.log(r.data.id);
```

```console
$ tsc --noEmit --strict
snippet.ts(4,13): error TS18048: 'r.data' is possibly 'undefined'.
```

После проверки TypeScript сужает тип сам:

```ts
import { z } from "zod";
const S = z.object({ id: z.number() });
const r = S.safeParse({ id: 1 });
if (r.success) {
  console.log(r.data.id);       // r.data: { id: number }
} else {
  console.log(r.error.issues);  // r.error: ZodError
}
```

```text
1
```

Внешние данные удобно принимать как `unknown`, а проверять схемой:

```ts
import { z } from "zod";
function handle(body: unknown): string {
  const S = z.object({ id: z.number() });
  const r = S.safeParse(body);
  return r.success ? `id=${r.data.id}` : `invalid (${r.error.issues.length})`;
}
console.log(handle({ id: 7 }), handle("x"));
```

```text
id=7 invalid (1)
```

## Необязательные значения

`optional`, `nullable`, `nullish` и `default` по-разному влияют на тип. Для `default` важно различать вход и выход:

```ts
import { z } from "zod";
const S = z.object({
  a: z.string().optional(),
  b: z.string().nullable(),
  c: z.string().nullish(),
  d: z.string().default("x"),
});
type In = z.input<typeof S>;
type Out = z.output<typeof S>;

const i: In = { b: null };                       // a, c, d may be omitted on input
const o: Out = { b: null, d: "x" };              // d is always present on output
console.log(S.parse(i), o);
// @ts-expect-error: b is required (null is allowed, a missing key is not)
const bad: In = {};
```

```text
{ b: null, d: 'x' } { b: null, d: 'x' }
```

- `a?: string | undefined` — ключ можно опустить, `b: string | null` — ключ обязателен, но допускает `null`.
- В `z.input` у `default`-поля ключ необязателен, в `z.output` — всегда присутствует.

Схема даёт ровно тот тип, который вы ожидаете. Это можно проверить на уровне типов:

```ts
import { z } from "zod";
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends <T>() => T extends B ? 1 : 2 ? true : false;

const S = z.object({ id: z.number(), tag: z.enum(["a", "b"]).optional() });
type T = z.infer<typeof S>;
const same: Equal<T, { id: number; tag?: "a" | "b" | undefined }> = true;
const sameOut: Equal<z.infer<typeof S>, z.output<typeof S>> = true;
console.log(same, sameOut);
```

```text
true true
```

## Перечисления, кортежи и записи

```ts
import { z } from "zod";
const Pair = z.tuple([z.string(), z.number()]);
const Rec = z.record(z.string(), z.number());
const Role = z.enum(["admin", "user"]);
type Pair = z.infer<typeof Pair>;     // [string, number]
type Rec = z.infer<typeof Rec>;       // Record<string, number>
type Role = z.infer<typeof Role>;     // "admin" | "user"

const roles: Role[] = Role.options;
console.log(Pair.parse(["a", 1]), Rec.parse({ x: 1 }), roles, Role.enum.admin);
```

```text
[ 'a', 1 ] { x: 1 } [ 'admin', 'user' ] admin
```

`z.enum([...])` даёт объединение литералов, `Role.options` — массив значений, `Role.enum` — объект «имя → значение».

## Объекты и лишние ключи

По умолчанию `z.object` отбрасывает неизвестные ключи при разборе, а `z.looseObject` пропускает их и добавляет сигнатуру индекса к типу:

```ts
import { z } from "zod";
const Loose = z.object({ a: z.string() });
const Strict = z.strictObject({ a: z.string() });
const LooseObj = z.looseObject({ a: z.string() });
type L = z.infer<typeof Loose>;
type St = z.infer<typeof Strict>;
type Lo = z.infer<typeof LooseObj>;
const lo: Lo = { a: "x", anything: 1 };      // loose adds an index signature
console.log(lo.anything);
const l: L = { a: "x" };
console.log(l.a);
```

```text
1
x
```

Компилятор проверяет лишние ключи только в литерале объекта, а не в переменной:

```ts
import { z } from "zod";
const Loose = z.object({ a: z.string() });
type L = z.infer<typeof Loose>;
const l: L = { a: "x", extra: 1 };
const l2 = { a: "x", extra: 1 };
const ok: L = l2;       // a variable is not checked for extra keys
console.log(ok);
```

```console
$ tsc --noEmit --strict
snippet.ts(4,24): error TS2353: Object literal may only specify known properties, and 'extra' does not exist in type '{ a: string; }'.
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Zod в треке JavaScript](../../../javascript/libraries/zod/overview.ru.md) — рантайм: коэрсия, ошибки, асинхронные проверки
- [13 · Ошибки и валидация данных](../../modules/13-errors-and-validation/overview.ru.md)

## Источники

- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Installation (раздел Requirements: TypeScript 5.5+, режим strict)](https://zod.dev/)
