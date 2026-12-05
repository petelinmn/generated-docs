---
title: "Производительность компилятора"
lang: ru
track: typescript
kind: module
doc: overview
slug: 20-compiler-performance
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Производительность компилятора

🌐 **Русский** · [English](overview.en.md)

> Производительность компилятора TypeScript: как измерить время и объём проверки, что её замедляет (`lib`, сложные типы, взрыв объединений) и как ускорить (`incremental`, project references, `isolatedDeclarations`).

## Коротко

Проверка типов — самая дорогая часть работы с TypeScript. Начинайте с измерения: `tsc --extendedDiagnostics` показывает число файлов, строк, типов и инстанцирований. Типичные причины медленной проверки: лишние файлы (по умолчанию `lib` включает DOM и другие библиотеки), глубокие рекурсивные и обобщённые типы, шаблонные типы с большим декартовым произведением, отсутствие `incremental`. Ускоряют: сужение `lib` и `types`, `skipLibCheck`, инкрементальная сборка и [project references](../16-build-and-monorepos/overview.ru.md), явные аннотации на границах модулей (`isolatedDeclarations`) и упрощение типов. Предыдущий модуль — [19 · Декораторы](../19-decorators/overview.ru.md), следующий — [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md).

## Ключевые идеи

- Измеряйте: `--extendedDiagnostics` (Files, Lines, Types, Instantiations, время).
- Меньше файлов — быстрее: `lib` и `types` ограничивают подключаемые декларации.
- Сложные типы дороги: число инстанцирований растёт и в диагностике, и во времени.
- `incremental` сохраняет `.tsbuildinfo` и проверяет только изменившееся.
- Project references делят код на независимо собираемые части.
- `isolatedDeclarations` требует явных типов у экспорта и позволяет строить `.d.ts` по одному файлу.
- Поиск «горячих» мест: `--generateTrace` и просмотр трассировки.

## Минимальный пример

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

## Когда использовать и когда нет

| Симптом | Действие |
|---|---|
| Проверка медленная на всём проекте | `--extendedDiagnostics`, сузить `lib`/`types` |
| Медленна одна конструкция | упростить тип, ограничить рекурсию |
| Повторные запуски долгие | `incremental` / `tsc -b` |
| Большой монорепозиторий | project references |
| Библиотека с долгой генерацией `.d.ts` | `isolatedDeclarations` |

- ❌ Не оптимизируйте вслепую: сначала измерьте.
- ❌ Не отключайте `strict` ради скорости: выигрыш невелик, потери велики.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `--extendedDiagnostics`, `lib` и `types`, `skipLibCheck`, `incremental` |
| [2. Продвинутая теория](advanced.ru.md) | цена сложных типов, взрыв объединений, `isolatedDeclarations`, project references, трассировка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 20-compiler-performance level 5` |
| 6. Тесты | пока не создан — `/learn typescript 20-compiler-performance level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md)
- [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md) — миграция с JavaScript, строгость, проектирование API
- [Монорепозиторий (рецепт)](../../recipes/monorepo-setup/overview.ru.md) — project references на практике
