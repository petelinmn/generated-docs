---
title: "Zod: экспертная теория"
lang: ru
track: typescript
kind: library
doc: expert
slug: zod
part: 2
tags: [zod,schema-validation,runtime-validation,typescript,type-inference]
versions: "zod 4.6.7, TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Zod: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15, zod 4.6.7.

## Справочник

| Область | Возможности | Тип результата |
|---|---|---|
| Примитивы | `z.string()`, `z.number()`, `z.boolean()`, `z.bigint()`, `z.date()`, `z.symbol()`, `z.undefined()`, `z.null()`, `z.nan()`, `z.void()` | соответствующий тип |
| Широкие и пустые | `z.any()`, `z.unknown()`, `z.never()` | `any`, `unknown`, `never` |
| Форматы строк | `z.email()`, `z.uuid()`, `z.url()`, `z.iso.date()`, `z.iso.datetime()`, `z.ipv4()`, `z.ipv6()`, `z.base64()`, `z.jwt()`, `z.cuid2()`, `z.ulid()`, `z.nanoid()` | `string` |
| Числа | `z.int()`, `z.int32()`, `z.float64()`, методы `min`, `max`, `gt`, `lt`, `positive`, `multipleOf` | `number` (целостность в типе не отражается) |
| Коллекции | `z.array`, `z.tuple`, `z.record`, `z.partialRecord`, `z.map`, `z.set` | `T[]`, кортеж, `Record`, `Map`, `Set` |
| Объекты | `z.object`, `z.strictObject`, `z.looseObject`; `extend`, `safeExtend`, `pick`, `omit`, `partial`, `required`, `keyof`, `catchall` | объектный тип |
| Варианты | `z.union`, `z.discriminatedUnion`, `z.intersection`, `z.enum`, `z.literal`, `z.templateLiteral` | объединение |
| Обёртки | `optional`, `nullable`, `nullish`, `default`, `prefault`, `catch`, `readonly`, `brand`, `nonoptional` | меняют тип |
| Составление | `transform`, `pipe`, `preprocess`, `refine`, `superRefine`, `check`, `z.codec`, `z.lazy` | `z.output` меняется после `transform`/`codec` |
| Прочее | `z.custom`, `z.instanceof`, `z.file`, `z.json`, `z.function` | по определению |
| Приведение | `z.coerce.string/number/boolean/bigint/date`, `z.stringbool()` | вход `unknown` |
| Запуск | `parse`, `safeParse`, `parseAsync`, `safeParseAsync` | `z.output<S>` |
| Ошибки | `ZodError`, `z.flattenError`, `z.treeifyError`, `z.prettifyError` | `ZodError<T>` |
| Типы | `z.infer`, `z.input`, `z.output`, `z.ZodType<Output, Input>`, `z.core.$ZodType` | — |
| Другое | `z.toJSONSchema`, `z.fromJSONSchema`, `z.registry`, `z.config`, `z.locales` | — |

Наличие каждой функции из таблицы проверено запуском (`typeof z.<имя>`).

## Внутреннее устройство

- **Два параметра типа.** Базовый тип схемы — `ZodType<Output, Input, Internals>`. Выход и вход — «фантомные» параметры: они существуют только в типах. `z.output<S>` и `z.input<S>` читают их через `S["_zod"]["output"]` и `S["_zod"]["input"]`; именно по этому полю `satisfies z.ZodType<Account>` нашёл расхождение `_zod.output.email`.
- **`z.infer` ≡ `z.output`.** Проверено на уровне типов (`Equal<...>` в основах).
- **Схема неизменяема.** Каждый метод (`optional()`, `min()`, `extend()`) возвращает новую схему, а `parse` возвращает новое значение: вход не мутируется.
- **Вывод типа — ресурс компилятора.** Для крупных схем вывод стоит времени `tsc`; авторы zod 4 заявляют о существенном ускорении компиляции по сравнению с zod 3 (см. [Zod 4](https://zod.dev/v4)). Диагностика компилятора — модуль о производительности.
- **Рантайм и типы независимы.** `brand`, `readonly` (в части типа), `satisfies` существуют только до компиляции; проверка — отдельный код.

## Подвохи

- **`exactOptionalPropertyTypes` не запрещает `undefined`:** схема `z.string().optional()` даёт `a?: string | undefined`.

```ts
import { z } from "zod";
const S = z.object({ a: z.string().optional() });
type T = z.infer<typeof S>;
const t: T = { a: undefined };
console.log(t);
```

```text
{ a: undefined }
```

- **`z.int()`/`.int()` не меняют тип**: остаётся `number`; бренд для целых нужно добавлять вручную.
- **`z.coerce.*` на входе `unknown`** — компилятор не поймает неверный вход, а `A.parse(true)` даёт `1`, `A.parse(null)` — `0`:

```ts
import { z } from "zod";
const A = z.coerce.number();
type AIn = z.input<typeof A>;     // unknown
type AOut = z.output<typeof A>;   // number
const x: AIn = { anything: true };
console.log(A.safeParse(x).success, A.parse("5"), A.parse(true), A.parse(null));
```

```text
false 5 1 0
```

- **`satisfies` и аннотация**: `satisfies` сохраняет точный тип схемы (можно вызывать `.extend`), аннотация `: z.ZodType<T>` его сужает.
- **`enum` TypeScript в Node.js без tsx:** type stripping не умеет генерировать код. С tsx работает `z.enum(Color)`:

```ts
import { z } from "zod";
enum Color { Red = "red", Blue = "blue" }
const C = z.enum(Color);
type C = z.infer<typeof C>;
const c: C = C.parse("red");
console.log(c === Color.Red, C.safeParse("green").success);
```

```text
true false
```

Без tsx (`node snippet.ts`) тот же файл падает с `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX: TypeScript enum is not supported in strip-only mode` (это поведение Node.js 24.15, см. [Node.js: TypeScript](https://nodejs.org/docs/latest-v24.x/api/typescript.html)).
- **Пересечения и `extend`:** `z.intersection` проверяет оба варианта и сливает результат; для объектов `extend`/`safeExtend` проще и быстрее:

```ts
import { z } from "zod";
const A = z.object({ a: z.string() });
const B = z.object({ b: z.number() });
const AB = z.intersection(A, B);
const x: z.infer<typeof AB> = AB.parse({ a: "x", b: 1 });
const M = A.extend(B.shape);
const y: z.infer<typeof M> = M.parse({ a: "x", b: 1 });
console.log(x, y);
```

```text
{ a: 'x', b: 1 } { a: 'x', b: 1 }
```

- **Свои проверки через `check`** работают на объекте целиком:

```ts
import { z } from "zod";
const Range = z
  .object({ from: z.number(), to: z.number() })
  .check((ctx) => {
    if (ctx.value.from > ctx.value.to) {
      ctx.issues.push({ code: "custom", message: "from > to", input: ctx.value, path: ["to"] });
    }
  });
console.log(Range.safeParse({ from: 3, to: 1 }).error?.issues[0]?.message);
console.log(Range.parse({ from: 1, to: 3 }));
```

```text
from > to
{ from: 1, to: 3 }
```

- **`.default(fn)`** вызывается при каждом разборе, а `default` для схемы с `transform` должен иметь тип **выхода** (в примере `0`, а не строку).
- **JSON Schema** описывает выход (поля с `default` попадают в `required`):

```ts
import { z } from "zod";
const S = z.object({ id: z.number().int(), tags: z.array(z.string()).default([]) });
console.log(JSON.stringify(z.toJSONSchema(S)));
```

```text
{"$schema":"https://json-schema.org/draft/2020-12/schema","type":"object","properties":{"id":{"type":"integer","minimum":-9007199254740991,"maximum":9007199254740991},"tags":{"default":[],"type":"array","items":{"type":"string"}}},"required":["id","tags"],"additionalProperties":false}
```

## Компромиссы и альтернативы

- **Valibot** — модульные функции, рассчитанные на tree-shaking; **ArkType** — схемы в виде строк типов; **io-ts / Effect Schema** — функциональный стиль.
- **Только типы** без проверки во время выполнения небезопасны на границе системы.
- **Генерация типов из OpenAPI/JSON Schema** (openapi-typescript и т. п.) даёт типы, но не проверку; её можно добавить схемой с `satisfies`.
- Крупные схемы могут увеличивать время `tsc`: измеряйте (`tsc --extendedDiagnostics`) и выносите общие части в отдельные модули.

## Вопросы с собеседований

<details><summary>1. Чем `z.infer` отличается от `z.input` и `z.output`?</summary>

`z.infer` — синоним `z.output`: тип данных **после** разбора. `z.input` — тип данных, которые схема принимает. Они расходятся, когда есть `transform`, `default` или `coerce`.

→ [advanced](advanced.ru.md#вход-и-выход)

</details>

<details><summary>2. Почему `r.data.id` не компилируется до проверки `r.success`?</summary>

`safeParse` возвращает объединение `{ success: true, data } | { success: false, error }`. Пока вы не проверили `success`, `data` может быть `undefined`, и `tsc` сообщает `TS18048`.

→ [basics](basics.ru.md#результат-safeparse-и-сужение-типа)

</details>

<details><summary>3. Зачем нужна схема, если у нас уже есть типы TypeScript?</summary>

Типы стираются при компиляции и ничего не проверяют во время выполнения. `JSON.parse` возвращает `any`, и ошибка в данных всплывёт позже. Схема проверяет значение на границе и одновременно даёт тип.

→ [basics](basics.ru.md#схема-и-тип)

</details>

<details><summary>4. Как гарантировать, что схема совпадает с уже существующим интерфейсом?</summary>

Написать `schema satisfies z.ZodType<Account>`: при расхождении `tsc` сообщает, что `_zod.output.email` несовместим. Или объявить `const S: z.ZodType<Account> = ...`, но тогда теряются методы конкретной схемы.

→ [advanced](advanced.ru.md#схема-под-готовый-тип)

</details>

<details><summary>5. Как сделать исчерпывающую проверку размеченного объединения?</summary>

В `default` присвоить значение переменной типа `never`. Добавили вариант в схему — `tsc` сообщает, что новый вариант нельзя присвоить `never`.

→ [advanced](advanced.ru.md#размеченные-объединения)

</details>

<details><summary>6. Как описать рекурсивную схему в TypeScript?</summary>

Объявить тип вручную и дать схеме аннотацию `z.ZodType<Category>`; рекурсивную ссылку вынести в геттер объекта (или `z.lazy`). Без аннотации TypeScript не сможет вывести тип.

→ [advanced](advanced.ru.md#рекурсивные-схемы)

</details>

<details><summary>7. Что даёт `brand` и где он проверяется?</summary>

Номинальный тип: `UserId` и `OrderId` — оба строки, но не взаимозаменяемы. Проверка делается только компилятором; во время выполнения это обычная строка.

→ [advanced](advanced.ru.md#номинальные-типы-brand)

</details>

<details><summary>8. Какой тип у `z.coerce.number()` на входе?</summary>

`unknown`: коэрсия принимает что угодно. Поэтому `z.input` формы с коэрсией шире её `z.output`.

→ [advanced](advanced.ru.md#вход-и-выход)

</details>

<details><summary>9. Как написать функцию, принимающую любую схему и возвращающую её тип?</summary>

`function f<S extends z.ZodType>(schema: S): z.output<S>`: тип результата выводится из переданной схемы.

→ [advanced](advanced.ru.md#обобщённые-функции-над-схемами)

</details>

<details><summary>10. Что делает `exactOptionalPropertyTypes` с типом схемы?</summary>

Ничего неожиданного: `z.string().optional()` даёт `a?: string | undefined`, поэтому `{ a: undefined }` допустим даже при включённой опции — в отличие от ручного `a?: string`.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>11. Что показывает `satisfies z.ZodType<T>` по сравнению с аннотацией `: z.ZodType<T>`?</summary>

`satisfies` проверяет совместимость, но сохраняет точный тип схемы (`ZodObject<...>`, с `.shape`, `.extend`). Аннотация сужает тип до `ZodType<T>`.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>12. Почему нельзя использовать `enum` TypeScript, запуская `.ts` напрямую в Node.js?</summary>

Node.js только стирает типы и не умеет генерировать код: `enum` даёт `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`. Используйте `z.enum([...])` со строковыми литералами или запускайте через tsx.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>13. Что даёт `readonly()` в типе и во время выполнения?</summary>

В типе — неглубокий `Readonly<...>` (запись в поле — ошибка `TS2540`), во время выполнения — заморожен сам результат; вложенный массив в нашем запуске заморожен не был (`Object.isFrozen(c.ports)` — `false`).

→ [advanced](advanced.ru.md#неизменяемые-данные)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Zod в треке JavaScript](../../../javascript/libraries/zod/expert.ru.md)
- [Проверенная конфигурация](../../recipes/validated-config/overview.ru.md)
- Аналоги: [Python: Pydantic](../../../python/libraries/pydantic/overview.ru.md), [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)

## Источники

- [Zod: Defining schemas](https://zod.dev/api)
- [Zod: Basic usage](https://zod.dev/basics)
- [Zod: JSON Schema](https://zod.dev/json-schema)
- [Zod: Codecs](https://zod.dev/codecs)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
