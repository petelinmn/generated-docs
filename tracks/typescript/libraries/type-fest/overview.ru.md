---
title: "type-fest"
lang: ru
track: typescript
kind: library
doc: overview
slug: type-fest
part: 2
levels: [1, 2, 3, 4]
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest

🌐 **Русский** · [English](overview.en.md)

> type-fest — коллекция готовых служебных типов для TypeScript (`Simplify`, `SetOptional`, `PartialDeep`, `Tagged`, `Get`, `Jsonify` и многих других), дополняющая встроенные `Partial`, `Pick`, `Omit`.

## Коротко

Встроенных служебных типов TypeScript (`Partial`, `Pick`, `Omit`) хватает не всегда: нужны глубокое `Partial`, «сделать необязательным только одно поле», «хотя бы одно из полей», тип пути к вложенному значению. Пакет `type-fest` содержит такие типы. Он не добавляет кода во время выполнения: всё импортируется как `import type`. Многие типы построены на приёмах из [модулей 10 и 18](../../modules/18-type-level-programming/overview.ru.md); читать их исходники полезно как учебник.

## Ключевые идеи

- Только типы: `import type { ... } from "type-fest"`, нулевая стоимость в выполнении.
- Проверка результата типа — через `IsEqual` или присваивание значения.
- `Simplify` разворачивает пересечения в читаемый объект.
- `SetOptional`, `SetRequired`, `Except`, `PartialDeep`, `ReadonlyDeep` — точечные изменения объектов.
- `Tagged` — номинальные типы (идентификаторы).
- `Paths` и `Get` — безопасный доступ по строковому пути.
- `Jsonify` — тип данных после `JSON.stringify` и `JSON.parse`.

## Минимальный пример

```ts
import type { Except, SetOptional, SetRequired } from "type-fest";

interface User {
  id: number;
  name: string;
  email?: string;
}

type NewUser = SetOptional<User, "id">;
type ContactUser = SetRequired<User, "email">;
type PublicUser = Except<User, "email">;

const n: NewUser = { name: "Ann" };
const c: ContactUser = { id: 1, name: "Ann", email: "a@example.com" };
const p: PublicUser = { id: 1, name: "Ann" };
console.log(n, c, p);

// @ts-expect-error email is required in ContactUser
const bad: ContactUser = { id: 1, name: "Ann" };
// @ts-expect-error email does not exist in PublicUser
const bad2: PublicUser = { id: 1, name: "Ann", email: "x" };
console.log(bad, bad2);
```

```text
{ name: 'Ann' } { id: 1, name: 'Ann', email: 'a@example.com' } { id: 1, name: 'Ann' }
{ id: 1, name: 'Ann' } { id: 1, name: 'Ann', email: 'x' }
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Нужно изменить один-два поля типа | `SetOptional`, `SetRequired`, `Except` |
| Типы вложенных конфигураций | `PartialDeep`, `ReadonlyDeep` |
| Простое `Partial`, `Pick`, `Omit` | встроенные типы |
| Исключить зависимость | написать нужный тип самому |

- ❌ Не подключайте библиотеку ради одного типа из трёх строк: напишите его сами.
- ❌ Не стройте публичный API на сложных типах: их проверка дорога (см. [модуль 20](../../modules/20-compiler-performance/overview.ru.md)).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | точечные изменения объектов, `RequireAtLeastOne`, как проверять типы |
| [2. Продвинутая теория](advanced.ru.md) | глубокие типы, `LiteralUnion`, `Tagged`, регистр, `Paths` и `Get`, `Jsonify` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript type-fest level 5` |
| 6. Тесты | пока не создан — `/learn typescript type-fest level 6` |

## Связанные материалы

- [10 · Условные типы](../../modules/10-conditional-types/overview.ru.md)
- [18 · Программирование на уровне типов](../../modules/18-type-level-programming/overview.ru.md)
- [21 · TypeScript в продакшене](../../modules/21-typescript-in-production/overview.ru.md)
- [ts-pattern](../ts-pattern/overview.ru.md) — сопоставление с образцом
