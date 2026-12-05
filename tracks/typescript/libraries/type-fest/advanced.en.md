---
title: "type-fest: advanced"
lang: en
track: typescript
kind: library
doc: advanced
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Version: type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15.

## Deep types

`PartialDeep` makes all nested fields optional, `ReadonlyDeep` makes them immutable:

```ts
import type { PartialDeep, ReadonlyDeep } from "type-fest";

interface Settings {
  ui: { theme: "light" | "dark"; fontSize: number };
  network: { retries: number };
}

const patch: PartialDeep<Settings> = { ui: { theme: "dark" } };
console.log(patch);

declare const frozen: ReadonlyDeep<Settings>;
// @ts-expect-error nested properties are readonly
frozen.ui.fontSize = 16;
console.log(frozen.ui.fontSize);
```

```ts
import type { ReadonlyDeep } from "type-fest";

interface Settings {
  ui: { fontSize: number };
}

declare const frozen: ReadonlyDeep<Settings>;
frozen.ui.fontSize = 16;
```

```text
snippet.ts(8,11): error TS2540: Cannot assign to 'fontSize' because it is a read-only property.
```

## Open unions: LiteralUnion

`LiteralUnion<"red" | "green", string>` suggests the known values and still accepts any string (plain `"red" | "green" | string` collapses to `string` and gives no suggestions):

```ts
import type { IsEqual, LiteralUnion } from "type-fest";

// A plain union with string collapses to string, so it gives no suggestions
const collapsed: IsEqual<"red" | "green" | string, string> = true;

type Color = LiteralUnion<"red" | "green", string>;

const a: Color = "red";
const b: Color = "mauve"; // any string is accepted, known values are suggested
console.log(a, b, collapsed);
```

```text
red mauve true
```

## Nominal types: Tagged

`Tagged` creates a "tagged" type — a ready-made analogue of the brands from [module 21](../../modules/21-typescript-in-production/overview.en.md):

```ts
import type { Tagged } from "type-fest";

type UserId = Tagged<string, "UserId">;
type OrderId = Tagged<string, "OrderId">;

declare const u: UserId;
declare const o: OrderId;

const s: string = u; // a tagged value is still a string
console.log(typeof s);
// @ts-expect-error an OrderId is not a UserId
const x: UserId = o;
console.log(x);
```

## Case and field names

`CamelCase`, `KebabCase` and `CamelCasedProperties` transform string literals and keys (the technique is template literal types from [module 18](../../modules/18-type-level-programming/overview.en.md)):

```ts
import type { IsEqual } from "type-fest";
import type { CamelCase, CamelCasedProperties, KebabCase } from "type-fest";

const a: IsEqual<CamelCase<"foo-bar-baz">, "fooBarBaz"> = true;
const b: IsEqual<KebabCase<"fooBarBaz">, "foo-bar-baz"> = true;

interface Row {
  user_id: number;
  first_name: string;
}
const c: IsEqual<CamelCasedProperties<Row>, { userId: number; firstName: string }> = true;
console.log(a, b, c);
```

```text
true true true
```

## Paths and values: Paths and Get

`Paths` lists all paths of a nested object, `Get` returns the type of the value at a path:

```ts
import type { IsEqual } from "type-fest";
import type { Get, Paths } from "type-fest";

interface Config {
  db: { host: string; port: number };
  debug: boolean;
}

const p: IsEqual<Paths<Config>, "db" | "debug" | "db.host" | "db.port"> = true;
const g: IsEqual<Get<Config, "db.port">, number> = true;
console.log(p, g);
```

```text
true true
```

## JSON: Jsonify

`Jsonify<T>` describes the type after `JSON.stringify` and `JSON.parse`: `Date` becomes a string, functions disappear:

```ts
import type { IsEqual } from "type-fest";
import type { Jsonify } from "type-fest";

interface Event {
  at: Date;
  id: number;
  run: () => void;
}

// JSON.stringify turns Date into string and drops functions
const j: IsEqual<Jsonify<Event>, { at: string; id: number }> = true;
const text = JSON.stringify({ at: new Date(0), id: 1, run() {} });
console.log(j, text);
```

```text
true {"at":"1970-01-01T00:00:00.000Z","id":1}
```

## Common mistakes

- **Treating a type as a run-time check:** `Jsonify` describes a shape but does not validate data (see [module 13](../../modules/13-errors-and-validation/overview.en.md)).
- **Deep types in a public API:** expensive checking.
- **Adding the package for one type:** it is easier to write it yourself.
- **A `Tagged` type without checking the value:** the tag is not checked at run time.

## Related materials

- [Basic theory](basics.en.md)
- [Expert theory](expert.en.md)
- [18 · Type-level programming](../../modules/18-type-level-programming/overview.en.md)

## Sources

- [type-fest: LiteralUnion](https://github.com/sindresorhus/type-fest/blob/main/source/literal-union.d.ts)
- [type-fest: Tagged](https://github.com/sindresorhus/type-fest/blob/main/source/tagged.d.ts)
- [type-fest: Jsonify](https://github.com/sindresorhus/type-fest/blob/main/source/jsonify.d.ts)
- [type-fest: Paths](https://github.com/sindresorhus/type-fest/blob/main/source/paths.d.ts)
