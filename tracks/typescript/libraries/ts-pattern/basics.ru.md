---
title: "ts-pattern: базовая теория"
lang: ru
track: typescript
kind: library
doc: basics
slug: ts-pattern
part: 2
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на ts-pattern 5.9.2, TypeScript 7.0.2 (`strict`) и Node.js 24.15.

## Первое выражение match

`match(значение)` начинает цепочку, `.with(образец, обработчик)` добавляет ветки, `.exhaustive()` завершает её. Обработчик получает значение, суженное образцом: в ветке `circle` доступно `r`, в `square` — `side`.

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number }
  | { kind: "rect"; w: number; h: number };

const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .with({ kind: "square" }, ({ side }) => side ** 2)
    .with({ kind: "rect" }, ({ w, h }) => w * h)
    .exhaustive();

console.log(area({ kind: "square", side: 3 }));
console.log(area({ kind: "rect", w: 2, h: 5 }));
console.log(area({ kind: "circle", r: 1 }).toFixed(3));
```

```text
9
10
3.142
```

## Проверка полноты

Если убрать ветку, `.exhaustive()` перестаёт компилироваться:

```ts
import { match } from "ts-pattern";

type Shape =
  | { kind: "circle"; r: number }
  | { kind: "square"; side: number };

export const area = (s: Shape): number =>
  match(s)
    .with({ kind: "circle" }, ({ r }) => Math.PI * r ** 2)
    .exhaustive();
```

```text
snippet.ts(10,6): error TS2349: This expression is not callable.
  Type 'NonExhaustiveError<{ kind: "square"; side: number; }>' has no call signatures.
```

Сообщение ссылается на непокрытый вариант `square`. Так добавление нового варианта в тип сразу показывает все места, где его нужно разобрать.

## Ветка по умолчанию: otherwise

Когда вариантов слишком много (например, числа), используют `.otherwise` — ветку по умолчанию:

```ts
import { match } from "ts-pattern";

const describe = (n: number): string =>
  match(n)
    .with(0, () => "zero")
    .with(1, () => "one")
    .otherwise((x) => `many (${x})`);

console.log(describe(0), describe(1), describe(7));
```

```text
zero one many (7)
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [05 · Объединения и сужение типов](../../modules/05-unions-and-narrowing/overview.ru.md)

## Источники

- [ts-pattern: README](https://github.com/gvergnaud/ts-pattern)
- [ts-pattern: match](https://github.com/gvergnaud/ts-pattern#match)
- [ts-pattern: exhaustive](https://github.com/gvergnaud/ts-pattern#exhaustive)
