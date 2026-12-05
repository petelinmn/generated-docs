---
title: "Сборка и монорепозитории"
lang: ru
track: typescript
kind: module
doc: overview
slug: 16-build-and-monorepos
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Сборка и монорепозитории

🌐 **Русский** · [English](overview.en.md)

> Сборка TypeScript-проектов и монорепозитории: `tsc` и сборщики (esbuild, Vite, rolldown), project references (`composite`, `tsc -b`) и npm workspaces.

## Коротко

TypeScript нужно превратить в JavaScript, а ещё — проверить типы. Это две разные задачи: `tsc` умеет обе, а быстрые сборщики (например, esbuild) только стирают типы и собирают файлы, поэтому проверку типов запускают отдельно (`tsc --noEmit`). Для нескольких пакетов в одном репозитории используют **npm workspaces** (пакеты видят друг друга по имени) и **project references** (`composite`, `references`, `tsc -b`): они строят проекты в порядке зависимостей и пропускают неизменившиеся. Предыдущий модуль — [15 · Файлы деклараций](../15-declaration-files/overview.ru.md), следующий — [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md).

## Ключевые идеи

- `tsc` проверяет типы и пишет `.js` и `.d.ts`; `tsc --noEmit` только проверяет.
- Сборщики (esbuild, Vite, rolldown) быстро собирают в бандл, но типы не проверяют.
- Для библиотеки `.d.ts` генерирует `tsc` (`declaration`, `emitDeclarationOnly`), а код — сборщик.
- `composite: true` и `references` превращают пакеты в проекты со связями; `tsc -b` собирает их в нужном порядке.
- Ссылаемый проект обязан иметь `composite: true`; ошибка в нём останавливает сборку зависимых.
- npm workspaces связывают пакеты репозитория ссылками в `node_modules`.
- В TypeScript 7 для сборки нужен явный `rootDir`.

## Минимальный пример

`src/main.ts`:

```ts
import { twice } from "./util.js";
const s: string = twice(21);
console.log(s);
```

```console
$ npx tsc --noEmit
src/main.ts(2,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 1)
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ node dist/main.js
42
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Небольшой проект на Node.js | `tsc` (`outDir`) |
| Веб-приложение или бандл одним файлом | сборщик + `tsc --noEmit` |
| Библиотека | сборщик или `tsc`, плюс `.d.ts` от `tsc` |
| Несколько пакетов в репозитории | npm workspaces + project references |
| Быстрая проверка изменений | `tsc -b` (пропускает неизменившееся) |

- ❌ Не полагайтесь на сборщик как на проверку типов: он собирает и код с ошибками.
- ❌ Не заводите project references для двух файлов: это лишняя конфигурация.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `tsc` и сборщики, `outDir`/`rootDir`, проверка типов отдельно от сборки |
| [2. Продвинутая теория](advanced.ru.md) | workspaces, project references, `tsc -b`, `composite`, разделение ролей |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 16-build-and-monorepos level 5` |
| 6. Тесты | пока не создан — `/learn typescript 16-build-and-monorepos level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [Производительность компилятора](../20-compiler-performance/overview.ru.md) — замеры, incremental, isolatedDeclarations
- [Публикация библиотеки](../../recipes/library-publishing/overview.ru.md) — `exports`, типы, ESM и CommonJS
- [Монорепозиторий (рецепт)](../../recipes/monorepo-setup/overview.ru.md) — workspaces, ссылки между проектами, `tsc -b`
