---
title: "ts-pattern: продвинутая теория"
lang: ru
track: typescript
kind: library
doc: advanced
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15.

## Образцы P

Объект `P` содержит готовые образцы: типы (`P.string`, `P.number`), условия (`P.number.gt(100)`), массивы (`P.array(...)`), `P.nullish` и др. Ветки проверяются сверху вниз, срабатывает первая подходящая:

```ts
import { match, P } from "ts-pattern";

const classify = (v: unknown): string =>
  match(v)
    .with(P.string, (s) => `string of length ${s.length}`)
    .with(P.number.gt(100), (n) => `big number ${n}`)
    .with(P.number, (n) => `number ${n}`)
    .with(P.array(P.string), (a) => `strings: ${a.join(",")}`)
    .with({ id: P.number }, (o) => `object with id ${o.id}`)
    .with(P.nullish, () => "nothing")
    .otherwise(() => "unknown");

console.log(classify("hey"));
console.log(classify(500));
console.log(classify(5));
console.log(classify(["a", "b"]));
console.log(classify({ id: 7 }));
console.log(classify(null));
console.log(classify(true));
```

```text
string of length 3
big number 500
number 5
strings: a,b
object with id 7
nothing
unknown
```

## Выбор части значения: P.select

`P.select()` передаёт в обработчик не всё значение, а выбранную часть:

```ts
import { match, P } from "ts-pattern";

type Result =
  | { status: "ok"; data: { items: string[] } }
  | { status: "error"; message: string };

const show = (r: Result): string =>
  match(r)
    .with({ status: "ok", data: { items: P.select() } }, (items) => `items: ${items.length}`)
    .with({ status: "error", message: P.select() }, (m) => `error: ${m}`)
    .exhaustive();

console.log(show({ status: "ok", data: { items: ["a", "b"] } }));
console.log(show({ status: "error", message: "boom" }));
```

```text
items: 2
error: boom
```

## Несколько вариантов: P.union

`P.union(a, b)` объединяет несколько значений в одном образце:

```ts
import { match, P } from "ts-pattern";

type Event =
  | { type: "click"; x: number }
  | { type: "key"; key: string }
  | { type: "scroll"; dy: number };

const isPointer = (e: Event): boolean =>
  match(e)
    .with({ type: P.union("click", "scroll") }, () => true)
    .with({ type: "key" }, () => false)
    .exhaustive();

console.log(isPointer({ type: "click", x: 1 }), isPointer({ type: "key", key: "a" }));
```

```text
true false
```

## Кортежи

Сопоставление пары значений удобно для конечных автоматов; `P.any` — «любое значение»:

```ts
import { match, P } from "ts-pattern";

type State = "idle" | "loading" | "done";
type Action = "start" | "finish" | "reset";

const next = (s: State, a: Action): State =>
  match([s, a] as const)
    .with(["idle", "start"], () => "loading" as const)
    .with(["loading", "finish"], () => "done" as const)
    .with([P.any, "reset"], () => "idle" as const)
    .otherwise(() => s);

console.log(next("idle", "start"), next("loading", "finish"), next("done", "reset"), next("idle", "finish"));
```

```text
loading done idle idle
```

## Защитник типа: isMatching

`isMatching(образец)` возвращает функцию-защитник, подходящую для проверки данных с границы (но полноценную проверку, например с сообщениями об ошибках, даёт [zod](../zod/overview.ru.md)):

```ts
import { isMatching, P } from "ts-pattern";

const isUser = isMatching({ id: P.number, name: P.string });

const data: unknown = JSON.parse('{"id":1,"name":"Ann"}');
if (isUser(data)) {
  console.log(data.name.toUpperCase());
}
console.log(isUser({ id: "1" }));
```

```text
ANN
false
```

## Что происходит при невыполненной полноте во время выполнения

Типы можно обойти приведением; тогда `.exhaustive()` выбросит ошибку во время выполнения:

```ts
import { match } from "ts-pattern";

type Shape = { kind: "circle" } | { kind: "square" };

const bad = { kind: "triangle" } as unknown as Shape;
try {
  match(bad)
    .with({ kind: "circle" }, () => 1)
    .with({ kind: "square" }, () => 2)
    .exhaustive();
} catch (e) {
  console.log((e as Error).message);
}
```

```text
Pattern matching error: no pattern matches value {"kind":"triangle"}
```

## Частые ошибки

- **`.otherwise` вместо `.exhaustive()`:** новый вариант не вызовет ошибку компиляции.
- **Порядок веток:** первая подходящая выигрывает; частный случай ставьте выше общего.
- **Приведение типа перед `match`:** обходит проверку полноты.
- **Образец вместо проверки данных:** `isMatching` не сообщает, какое поле неверно.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [05 · Объединения и сужение типов](../../modules/05-unions-and-narrowing/overview.ru.md)
- [zod](../zod/overview.ru.md)

## Источники

- [ts-pattern: Patterns](https://github.com/gvergnaud/ts-pattern#patterns)
- [ts-pattern: P.select](https://github.com/gvergnaud/ts-pattern#pselect)
- [ts-pattern: isMatching](https://github.com/gvergnaud/ts-pattern#ismatching)
