---
title: "Базовые типы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 02-basic-types
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,types,primitives,tuple,any,unknown,never,enum,literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Базовые типы

🌐 **Русский** · [English](overview.en.md)

> Базовые типы TypeScript: примитивы, массивы, кортежи, `any`/`unknown`/`never`, литеральные типы и перечисления `enum`.

## Коротко

Система типов TypeScript описывает значения JavaScript. Базовый набор: примитивы (`string`, `number`, `boolean`, `bigint`, `symbol`, `null`, `undefined`), массивы и кортежи, объектные типы, литеральные типы вроде `"up"` или `1`, а также три особых типа: `any` (проверка выключена), `unknown` (безопасная замена `any`) и `never` (значений нет). Типы существуют только при компиляции и стираются из выполняемого кода. Предыдущий модуль — [01 · Окружение и инструменты](../01-environment/overview.ru.md); основы значений в JS — [02 · Типы и значения](../../../javascript/modules/02-types-and-values/overview.ru.md).

## Ключевые идеи

- Аннотация `: тип` пишется после имени; без неё компилятор выводит тип сам.
- `string`, `number`, `boolean` — типы-примитивы, а не обёртки `String`/`Number`/`Boolean`.
- `number[]` и `Array<number>` — один и тот же тип; `readonly number[]` запрещает изменение.
- Кортеж `[number, string]` фиксирует длину и тип каждой позиции.
- `any` отключает проверку, `unknown` требует сужения перед использованием, `never` — «значений нет».
- Литеральные типы (`"up"`, `1`) сужают `string` и `number` до конкретных значений.
- `enum` создаёт настоящий объект во время выполнения; объединение литералов этого не делает.
- Утверждение `as` не проверяется во время выполнения.

## Минимальный пример

```ts
const title: string = "TypeScript";
const year: number = 2012;
const big: bigint = 9007199254740993n;
const ok: boolean = true;
const id: symbol = Symbol("id");
let maybe: string | undefined;                 // before assignment it is undefined
const inferred = 42;                           // no annotation: the compiler infers the type

console.log(typeof title, typeof year, typeof big, typeof ok, typeof id, maybe, inferred);
```

```text
string number bigint boolean symbol undefined 42
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Значение неизвестной формы (ввод, JSON) | `unknown` и сужение |
| Конечный набор вариантов | объединение литералов |
| Пара или тройка значений фиксированного вида | кортеж |
| Невозможная ветка, исчерпывающая проверка | `never` |
| Отказ от проверки | `any` — только как временная мера |

- ❌ Не используйте `any` там, где подходит `unknown`.
- ❌ Не пишите `String`, `Number`, `Object` вместо `string`, `number`, `object`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | примитивы, массивы, кортежи, `any`/`unknown`/`never`, литеральные типы, `enum` |
| [2. Продвинутая теория](advanced.ru.md) | расширение литералов, кортежи, `as const`, `enum` или объединение, `null`, исчерпывающая проверка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 02-basic-types level 5` |
| 6. Тесты | пока не создан — `/learn typescript 02-basic-types level 6` |

## Связанные материалы

- [01 · Окружение и инструменты](../01-environment/overview.ru.md)
- [02 · Типы и значения (JavaScript)](../../../javascript/modules/02-types-and-values/overview.ru.md)
- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- Аналог: [Python: аннотации типов](../../../python/modules/09-type-hints/overview.ru.md)
- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
