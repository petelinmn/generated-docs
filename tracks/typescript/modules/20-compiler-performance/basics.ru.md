---
title: "Производительность компилятора: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 20-compiler-performance
part: 3
tags: [typescript,performance,extended-diagnostics,incremental,isolated-declarations,project-references,skip-lib-check]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Производительность компилятора: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на TypeScript 7.0.2 и Node.js 24.15. Время и память из вывода убраны (они меняются от запуска к запуску), оставлены только счётчики. Абсолютные значения зависят от версии TypeScript и состава `lib`.

## Измерение: --extendedDiagnostics

Флаг `--extendedDiagnostics` печатает статистику проверки: число файлов, строк, типов и инстанцирований, а также время и память. Для проекта из одного файла с настройками по умолчанию:

```console
$ npx tsc --extendedDiagnostics
Files:              68
Lines:           57173
Types:             342
Instantiations:      0
```

Почти 57 тысяч строк — это не ваш код, а встроенные декларации `lib`: по умолчанию подключаются в том числе DOM и родственные библиотеки.

## Меньше файлов: lib и types

Ограничьте `lib` тем, что реально нужно (для Node.js — `es2023`), и счётчики падают в разы:

```console
$ npx tsc --extendedDiagnostics
Files:              62
Lines:           11643
Types:             342
Instantiations:      0
```

Подробнее об опциях — в [модуле 08](../08-modules-and-tsconfig/overview.ru.md): в TypeScript 7 `types` по умолчанию пуст, поэтому пакеты `@types` не подключаются сами.

## skipLibCheck

Опция `skipLibCheck` пропускает проверку файлов `.d.ts` (в том числе из `node_modules`): проверка становится быстрее ценой того, что ошибки в декларациях остаются незамеченными (см. [модуль 15](../15-declaration-files/overview.ru.md)). В файле, созданном `tsc --init`, она включена.

## Инкрементальная сборка

Опция `incremental` записывает в файл `.tsbuildinfo` сведения о проверенных файлах, и следующий запуск проверяет только изменившееся. Путь файла задаёт `tsBuildInfoFile`:

```console
$ npx tsc -p .
$ ls .cache
.cache/app.tsbuildinfo
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)

## Источники

- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
- [TSConfig: incremental](https://www.typescriptlang.org/tsconfig/#incremental)
- [TSConfig: skipLibCheck](https://www.typescriptlang.org/tsconfig/#skipLibCheck)
