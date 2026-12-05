---
title: "type-fest: продвинутая теория"
lang: ru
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

# type-fest: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15.

## Глубокие типы

`PartialDeep` делает необязательными все вложенные поля, `ReadonlyDeep` — неизменяемыми:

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

## Открытые объединения: LiteralUnion

`LiteralUnion<"red" | "green", string>` подсказывает известные значения и всё же принимает любую строку (обычное `"red" | "green" | string` схлопывается в `string` и подсказок не даёт):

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

## Номинальные типы: Tagged

`Tagged` создаёт «меченый» тип — аналог брендов из [модуля 21](../../modules/21-typescript-in-production/overview.ru.md), готовый к использованию:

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

## Регистр и имена полей

`CamelCase`, `KebabCase` и `CamelCasedProperties` преобразуют строковые литералы и ключи (приём — шаблонные литеральные типы из [модуля 18](../../modules/18-type-level-programming/overview.ru.md)):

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

## Пути и значения: Paths и Get

`Paths` перечисляет все пути вложенного объекта, `Get` возвращает тип значения по пути:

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

`Jsonify<T>` описывает тип после `JSON.stringify` и `JSON.parse`: `Date` становится строкой, функции исчезают:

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

## Частые ошибки

- **Считать тип проверкой выполнения:** `Jsonify` описывает форму, но не проверяет данные (см. [модуль 13](../../modules/13-errors-and-validation/overview.ru.md)).
- **Глубокие типы в публичном API:** дорогая проверка.
- **Подключать пакет ради одного типа:** проще написать его самому.
- **Тип из `Tagged` без проверки значения:** метка не проверяется при выполнении.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [18 · Программирование на уровне типов](../../modules/18-type-level-programming/overview.ru.md)

## Источники

- [type-fest: LiteralUnion](https://github.com/sindresorhus/type-fest/blob/main/source/literal-union.d.ts)
- [type-fest: Tagged](https://github.com/sindresorhus/type-fest/blob/main/source/tagged.d.ts)
- [type-fest: Jsonify](https://github.com/sindresorhus/type-fest/blob/main/source/jsonify.d.ts)
- [type-fest: Paths](https://github.com/sindresorhus/type-fest/blob/main/source/paths.d.ts)
