---
title: "Сборка и монорепозитории: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Сборка и монорепозитории: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, npm 11, Node.js 24.15, esbuild 0.28.2.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `tsc -p .` | проверка и сборка по `tsconfig.json` | пишет файлы, если нет `noEmit` |
| `tsc --noEmit` | только проверка | основа проверки в CI |
| `tsc -b` | режим сборки проектов | собирает по `references`, пропускает актуальные |
| `--listEmittedFiles` | показать записанные файлы | |
| `composite` | проект для `references` | включает `declaration` и хранение `.tsbuildinfo` |
| `references` | зависимости между проектами | указывают на папку или `tsconfig.json` |
| `files: []` | корневой «решающий» `tsconfig` | только список ссылок |
| `outDir`, `rootDir` | куда и откуда писать | `rootDir` обязателен в TypeScript 7 при исходниках не в корне |
| `emitDeclarationOnly` | только `.d.ts` | в паре со сборщиком |
| `workspaces` | пакеты репозитория (npm) | `npm install` создаёт ссылки |
| `exports` с `types` | точки входа и типы пакета | см. [модуль 15](../15-declaration-files/overview.ru.md) |
| esbuild `--bundle --format=esm --outfile` | сборка в один файл | не проверяет типы |

> ⚠️ Проверить: перечень дополнительных флагов режима сборки (`--clean`, `--force`, `--watch`, `--verbose`) и точный состав того, что включает `composite`, — по документации, не проверено запуском.

## Внутреннее устройство

В режиме `-b` компилятор строит граф проектов по `references`, обходит его от зависимостей к зависимым и для каждого проекта решает, актуален ли результат, сравнивая входные файлы с выходными и данными из `.tsbuildinfo`. Зависимый проект читает типы ссылаемого из его `.d.ts` в `outDir`, а не из исходников, поэтому ссылаемый проект сначала должен быть собран. Сборщик (esbuild) разбирает каждый файл отдельно, удаляя типы без их анализа; так он быстр, но не знает о типовых ошибках. Рабочие области npm создают в `node_modules` ссылки на пакеты репозитория, поэтому `import "@demo/core"` разрешается как обычный пакет.

## Подвохи

- **Сборщик собирает код с типовыми ошибками** (см. базовую теорию): ни esbuild, ни аналогичные инструменты не заменяют `tsc --noEmit`.
- **В `.d.ts` и в JavaScript — разные расширения.** Импорт пишут с `.js` (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)), хотя исходник — `.ts`.
- **Остановка на первой ошибке зависимости:** `tsc -b` не собирает зависимые проекты, пока ошибка не исправлена (см. продвинутую теорию).
- **Забытый `composite`** у ссылаемого проекта — ошибка TS6306.
- **Без `rootDir`** структура `dist` не определена, и в TypeScript 7 компилятор требует его явно.
- **Связанные пакеты видны только после `npm install`:** без ссылок в `node_modules` импорт по имени не разрешится.

## Компромиссы и альтернативы

- **`tsc` или сборщик:** `tsc` проверяет и собирает, но не склеивает в бандл; сборщик быстр, но требует отдельной проверки типов.
- **Project references или единый `tsconfig`:** ссылки ускоряют повторную сборку и задают границы, но усложняют конфигурацию; небольшим проектам хватает одного `tsconfig`.
- **npm workspaces или другие менеджеры (pnpm, Yarn):** принцип тот же — связывание пакетов; различаются команды и политика установки.
- **Инструменты для монорепозиториев (Nx, Turborepo):** добавляют кэширование и запуск задач по графу; для небольших репозиториев не нужны.

## Вопросы с собеседований

<details><summary>1. Чем проверка типов отличается от сборки?</summary>

Проверка находит типовые ошибки (`tsc`); сборка превращает код в JavaScript. Сборщики (esbuild) собирают код без проверки типов.

→ [основы](basics.ru.md#проверка-типов-и-сборка--разные-задачи)

</details>

<details><summary>2. Зачем `tsc --noEmit` рядом со сборщиком?</summary>

Сборщик не проверяет типы; `tsc --noEmit` проверяет их, не создавая файлов.

→ [основы](basics.ru.md#проверка-типов-и-сборка--разные-задачи)

</details>

<details><summary>3. Для чего `outDir` и `rootDir`?</summary>

`outDir` — куда писать результат, `rootDir` — корень исходников для структуры вывода; в TypeScript 7 без явного `rootDir` возникает ошибка TS5011.

→ [основы](basics.ru.md#tsc-проверка-и-сборка)

</details>

<details><summary>4. Что делает `tsc -b`?</summary>

Собирает проекты по `references` в порядке зависимостей, пропуская актуальные.

→ [продвинутая теория](advanced.ru.md#монорепозиторий-workspaces-и-project-references)

</details>

<details><summary>5. Что требуется от проекта, на который указывает `references`?</summary>

`"composite": true` (иначе TS6306).

→ [продвинутая теория](advanced.ru.md#composite-обязателен-для-ссылаемых-проектов)

</details>

<details><summary>6. Что произойдёт при ошибке в зависимом проекте?</summary>

`tsc -b` сообщит об ошибке и не будет собирать проекты, которые от него зависят.

→ [продвинутая теория](advanced.ru.md#ошибка-в-зависимости)

</details>

<details><summary>7. Что такое npm workspaces?</summary>

Поле `workspaces` в корневом `package.json`: `npm install` связывает пакеты репозитория ссылками в `node_modules`, и они импортируются по имени.

→ [продвинутая теория](advanced.ru.md#монорепозиторий-workspaces-и-project-references)

</details>

<details><summary>8. Как приложение получает типы пакета из монорепозитория?</summary>

Из `.d.ts` в `dist` пакета по условию `types` в `exports`; поэтому пакет нужно собрать раньше приложения.

→ [продвинутая теория](advanced.ru.md#монорепозиторий-workspaces-и-project-references)

</details>

<details><summary>9. Почему сборщик не заменяет `tsc`?</summary>

Он разбирает каждый файл отдельно и стирает типы, не анализируя их: ошибки не обнаруживаются.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Когда project references не нужны?</summary>

Для маленького проекта с одним `tsconfig`: они усложняют конфигурацию без заметной выгоды.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>11. Что делает `files: []` в корневом `tsconfig.json`?</summary>

Делает корневой файл «решающим»: он только перечисляет проекты в `references` и сам ничего не компилирует.

→ [экспертная теория](expert.ru.md#справочник)

</details>

<details><summary>12. Зачем `emitDeclarationOnly`?</summary>

Когда код собирает сборщик, `tsc` создаёт только `.d.ts`.

→ [продвинутая теория](advanced.ru.md#разделение-ролей)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)
- [Монорепозиторий](../../recipes/monorepo-setup/overview.ru.md)

## Источники

- [TypeScript Handbook: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [TSConfig: composite](https://www.typescriptlang.org/tsconfig/#composite)
- [esbuild: API](https://esbuild.github.io/api/)
- [npm: workspaces](https://docs.npmjs.com/cli/using-npm/workspaces)
