---
title: "Zod: экспертная теория"
lang: ru
track: javascript
kind: library
doc: expert
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript]
versions: "zod 4.6.7, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15, zod 4.6.7.

## Справочник

| Область | Возможности |
|---|---|
| Примитивы | `z.string()`, `z.number()`, `z.boolean()`, `z.bigint()`, `z.date()`, `z.symbol()`, `z.undefined()`, `z.null()`, `z.any()`, `z.unknown()`, `z.never()` |
| Форматы строк | `z.email()`, `z.uuid()`, `z.url()`, `z.iso.date()`, `z.iso.time()`, `z.iso.datetime()`, `z.ipv4()`, `z.ipv6()`, `z.base64()`, `z.jwt()` |
| Проверки строк | `min`, `max`, `length`, `regex`, `startsWith`, `endsWith`, `includes`, `trim`, `toLowerCase`, `toUpperCase` |
| Проверки чисел | `min`/`gte`, `max`/`lte`, `gt`, `lt`, `int`, `positive`, `negative`, `multipleOf` |
| Коллекции | `z.array`, `z.tuple`, `z.record`, `z.map`, `z.set`, `z.object`, `z.strictObject`, `z.looseObject` |
| Варианты | `z.union`, `z.discriminatedUnion`, `z.intersection`, `z.enum`, `z.literal` |
| Обёртки | `optional`, `nullable`, `nullish`, `default`, `catch`, `readonly`, `brand` |
| Составление | `transform`, `pipe`, `refine`, `superRefine`, `z.preprocess`, `z.lazy` (рекурсивные схемы) |
| Приведение | `z.coerce.string/number/boolean/bigint/date`, `z.stringbool()` |
| Запуск | `parse`, `safeParse`, `parseAsync`, `safeParseAsync` |
| Ошибки | `z.flattenError`, `z.treeifyError`, `z.prettifyError`, `error.issues` |
| Вывод | `z.infer`, `z.input`, `z.output`, `z.toJSONSchema`, `z.fromJSONSchema` |


## Внутреннее устройство

Схема — объект с набором проверок; `parse` проходит по схеме рекурсивно, собирает проблемы (`issues`) и, если их нет, возвращает **новый** объект (вход не изменяется).

```js
import { z } from "zod";
const S = z.object({ a: z.number(), nested: z.object({ b: z.number() }) });
const input = { a: 1, nested: { b: 2 }, extra: 0 };
const out = S.parse(input);
console.log(out === input, out.nested === input.nested, "extra" in input);
console.log(S.optional() === S);
```

```text
false false true
false
```

TypeScript-тип выводится из схемы, но существует только при компиляции; во время выполнения работают только проверки. У `z.input` и `z.output` разные типы, если есть `transform` или `default`.

## Подвохи

- **Лишние ключи отбрасываются** — удобно, но данные «теряются»; для строгих API берите `strictObject`.
- **`coerce.boolean`** считает `"false"` истиной; **`coerce.number`** превращает `""` в `0`.
- **`default` не заменяет `null`**, только `undefined`.
- **`refine` на объекте не вызывается**, если поле имеет неверный **тип**; на «мягкие» ошибки (`too_small` и т. п.) уточнение всё равно срабатывает:

```js
import { z } from "zod";
const A = z
  .object({ a: z.string().min(3), b: z.string() })
  .refine(() => false, { error: "cross-field" });

// a is too short (a soft issue): the object refinement still runs
console.log(A.safeParse({ a: "x", b: "y" }).error.issues.map((i) => i.code));
// b has the wrong type (a hard issue): the object refinement is skipped
console.log(A.safeParse({ a: "xyz", b: 1 }).error.issues.map((i) => i.code));
```

```text
[ 'too_small', 'custom' ]
[ 'invalid_type' ]
```

- **`brand`** существует только в типах — во время выполнения это обычное значение:

```js
import { z } from "zod";
const UserId = z.uuid().brand("UserId");
const id = UserId.parse("00000000-0000-4000-8000-000000000000");
console.log(typeof id, id.length);   // a brand exists only in the type system
```

```text
string 36
```

- **`catch`** скрывает ошибки данных значением по умолчанию — используйте осознанно:

```js
import { z } from "zod";
const Level = z.enum(["low", "high"]).catch("low");
console.log(Level.parse("nope"), Level.parse("high"));

const Safe = z.object({ n: z.number().catch(0) });
console.log(Safe.parse({ n: "x" }));
```

```text
low high
{ n: 0 }
```

- **Проверки чисел и дат**: `NaN`, `Infinity` и неверные даты не проходят:

```js
import { z } from "zod";
console.log(z.number().safeParse(NaN).success, z.string().safeParse(undefined).success);
console.log(z.string().min(3).max(5).safeParse("abcdef").error.issues[0].code);
console.log(z.number().gt(0).lte(10).safeParse(10).success);
console.log(z.string().startsWith("ab").endsWith("yz").safeParse("ab..yz").success);
console.log(z.bigint().safeParse(1n).success, z.date().safeParse(new Date("x")).success);
```

```text
false false
too_big
true
true
true false
```

- **Асинхронные проверки** требуют `parseAsync`; обычный `parse` бросит ошибку.
- **Размер бандла**: zod — полноценная зависимость; для небольшой проверки иногда достаточно ручного кода.

## Компромиссы и альтернативы

- **Valibot** — модульная, меньше по размеру бандла; **ArkType** — синтаксис на строках типов; **Yup/Joi** — более старые.
- **JSON Schema + Ajv** — стандарт для обмена схемами между языками; zod удобнее в TypeScript-коде.
- **Только TypeScript** без проверки во время выполнения — небезопасен на границе системы.

## Вопросы с собеседований

<details><summary>1. Чем `parse` отличается от `safeParse`?</summary>

`parse` возвращает значение или бросает `ZodError`; `safeParse` возвращает `{ success, data }` или `{ success: false, error }` и не бросает.

→ [basics](basics.ru.md#схемы-parse-и-safeparse)

</details>

<details><summary>2. Что происходит с лишними ключами объекта?</summary>

По умолчанию `z.object` их **отбрасывает**. `strictObject` даёт ошибку, `looseObject` сохраняет.

→ [basics](basics.ru.md#объекты)

</details>

<details><summary>3. Чем `optional` отличается от `nullable` и `default`?</summary>

`optional` допускает `undefined`, `nullable` — `null`, `nullish` — оба. `default` подставляет значение только вместо `undefined` (не вместо `null`).

→ [basics](basics.ru.md#необязательные-значения-и-значения-по-умолчанию)

</details>

<details><summary>4. Почему `z.coerce.boolean().parse("false")` даёт `true`?</summary>

Коэрсия использует `Boolean(value)`: любая непустая строка истинна. Для строк `"true"/"false"` нужен `z.stringbool()`.

→ [advanced](advanced.ru.md#коэрсия)

</details>

<details><summary>5. Как получить тип TypeScript из схемы?</summary>

`type User = z.infer<typeof User>` (вход — `z.input`, выход — `z.output`): схема остаётся единственным источником правды.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>6. Когда использовать `discriminatedUnion`, а не `union`?</summary>

Когда у вариантов есть общее поле-метка: проверка идёт по нему сразу, а ошибка указывает на нужный вариант; в `union` пробуются все варианты.

→ [advanced](advanced.ru.md#объединения-и-коллекции)

</details>

<details><summary>7. Почему `refine` на объекте может не сработать?</summary>

Если поле имеет неверный тип (жёсткая ошибка), «уточнение» всего объекта пропускается; на мягкие ошибки вроде `too_small` оно срабатывает.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>8. Что нужно для асинхронного `refine`?</summary>

Использовать `parseAsync`/`safeParseAsync`: обычный `parse` бросает ошибку, что схема содержит асинхронные операции.

→ [advanced](advanced.ru.md#асинхронные-проверки)

</details>

<details><summary>9. Чем `transform` отличается от `pipe`?</summary>

`transform` меняет значение функцией; `pipe` передаёт результат следующей схеме, чтобы проверить уже преобразованное значение.

→ [advanced](advanced.ru.md#преобразования-и-уточнения)

</details>

<details><summary>10. Проверяет ли zod данные во время компиляции TypeScript?</summary>

Нет: типы стираются, zod проверяет данные **во время выполнения** на границах системы (ввод пользователя, сеть, файл).

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Аналоги: [Python: Pydantic](../../../python/libraries/pydantic/overview.ru.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)

## Источники

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: Error formatting](https://zod.dev/error-formatting)
- [Zod: JSON Schema](https://zod.dev/json-schema)
