---
title: "ts-pattern"
lang: ru
track: typescript
kind: library
doc: overview
slug: ts-pattern
part: 2
levels: [1, 2, 3, 4]
tags: [ts-pattern,pattern-matching,discriminated-unions,exhaustive,typescript]
versions: "ts-pattern 5.9.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# ts-pattern

🌐 **Русский** · [English](overview.en.md)

> ts-pattern — библиотека сопоставления с образцом для TypeScript: выражение `match(...).with(...).exhaustive()`, которое сужает типы и проверяет, что разобраны все варианты.

## Коротко

В TypeScript нет оператора `match`; обычно его заменяют цепочкой `if` или `switch`. Библиотека `ts-pattern` добавляет выражение `match(значение).with(образец, обработчик)...`, где образец может быть литералом, частью объекта, предикатом или конструкцией из `P`. Тип значения в обработчике сужается по образцу, а `.exhaustive()` не компилируется, если какой-то вариант не разобран. Это естественный способ работать с размеченными объединениями из [модуля 06](../../modules/05-unions-and-narrowing/overview.ru.md).

## Ключевые идеи

- `match(x).with(образец, (v) => ...)` — выражение, возвращающее значение.
- `.exhaustive()` проверяет полноту: пропущенный вариант — ошибка компиляции (и исключение при выполнении).
- `.otherwise(...)` — ветка по умолчанию.
- `P` — набор образцов: `P.string`, `P.number`, `P.array`, `P.union`, `P.select`, `P.nullish`, `P.when`.
- `isMatching(образец)` создаёт защитник типа.
- Образцы сужают тип значения в обработчике.
- Библиотека работает во время выполнения, поэтому добавляет небольшую стоимость.

## Минимальный пример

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

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Размеченные объединения с несколькими вариантами | `match` + `.exhaustive()` |
| Сложные условия с вложенными объектами | `match` с образцами |
| Один простой `if` | обычный `if` |
| Горячий цикл, критичный к скорости | `switch` |

- ❌ Не оставляйте `.otherwise` там, где нужна проверка полноты: новый вариант пройдёт молча.
- ❌ Не оборачивайте в `match` одну проверку: это усложняет код.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `match`, `.with`, `.exhaustive`, `.otherwise` |
| [2. Продвинутая теория](advanced.ru.md) | образцы `P`, `P.select`, `P.union`, кортежи, `isMatching` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript ts-pattern level 5` |
| 6. Тесты | пока не создан — `/learn typescript ts-pattern level 6` |

## Связанные материалы

- [05 · Объединения и сужение типов](../../modules/05-unions-and-narrowing/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)
- [type-fest](../type-fest/overview.ru.md)
