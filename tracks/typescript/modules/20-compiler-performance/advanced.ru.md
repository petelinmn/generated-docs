---
title: "Производительность компилятора: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Производительность компилятора: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Цена сложных типов

Один рекурсивный тип может породить сотни тысяч типов. Для `Count<900>` из [модуля 18](../18-type-level-programming/overview.ru.md):

`src/a.ts`:

```ts
type Count<N extends number, T extends unknown[] = []> = T["length"] extends N ? T : Count<N, [...T, 0]>;
export type Big = Count<900>["length"];
export const x: Big = 900;
```

счётчики после проверки (при `lib: es2023`) такие:

```console
$ npx tsc --extendedDiagnostics
Files:               62
Lines:            11645
Types:           412162
Instantiations:  412674
```

Сравните: без этого типа в проекте 342 типа и 0 инстанцирований (см. базовую теорию). Время растёт вместе с числом инстанцирований, поэтому глубокие рекурсивные типы стоит ограничивать.

## Взрыв объединений

Шаблонный тип с несколькими объединениями строит декартово произведение: четыре позиции по десять вариантов — это 10 000 членов:

`src/a.ts`:

```ts
type L = "a" | "b" | "c" | "d" | "e" | "f" | "g" | "h" | "i" | "j";
export type T4 = `${L}${L}${L}${L}`;
export const x: T4 = "abcd";
```

В счётчиках это видно сразу:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11645
Types:           11474
Instantiations:      0
```

## isolatedDeclarations

Опция `isolatedDeclarations` (вместе с `declaration`) требует, чтобы у всего экспортируемого были явные типы: тогда `.d.ts` можно построить по одному файлу, не вычисляя типов из других. Без аннотаций компилятор сообщает об ошибках:

```ts
export function f(n: number) {
  return n * 2;
}
export const k = [1, 2, 3].map((x) => x);
```

```text
snippet.ts(2,10): error TS9013: Expression type can't be inferred with --isolatedDeclarations.
snippet.ts(4,14): error TS9010: Variable must have an explicit type annotation with --isolatedDeclarations.
```

С аннотациями — всё в порядке:

```ts
export function f(n: number): number {
  return n * 2;
}
export const k: number[] = [1, 2, 3].map((x) => x);
```

Это удобно для больших библиотек: генерацию деклараций можно распараллелить и выполнять сторонними инструментами. Цена — явные типы возвращаемых значений и констант на границе модуля.

## Project references

Деление проекта на части (`composite`, `tsc -b`) ограничивает объём проверки при изменении: пересобираются только затронутые проекты (см. [модуль 16](../16-build-and-monorepos/overview.ru.md)).

## Поиск горячих мест

Флаг `--generateTrace <папка>` записывает трассировку проверки: по ней находят файлы и типы, на которые уходит больше всего времени.

> ⚠️ Проверить: формат файлов трассировки и инструменты для их анализа в TypeScript 7.0.2 — по документации, запуском не проверено.

## Частые ошибки

- **Оптимизация без измерения** — улучшения не видно, а сложность выросла.
- **DOM в проекте для Node.js** — лишние десятки тысяч строк деклараций (сузьте `lib`).
- **Глубокие рекурсивные типы в публичном API** — дорогая проверка у каждого пользователя библиотеки.
- **Неявные типы на границе модуля** при `isolatedDeclarations` — ошибки TS90xx.
- **`skipLibCheck` как лекарство от чужих ошибок** — скрывает и свои.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)

## Источники

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TypeScript 5.5: isolatedDeclarations](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-5.html)
- [TSConfig: isolatedDeclarations](https://www.typescriptlang.org/tsconfig/#isolatedDeclarations)
