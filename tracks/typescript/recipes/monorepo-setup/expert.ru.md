---
title: "Монорепозиторий: экспертная теория"
lang: ru
track: typescript
kind: recipe
doc: expert
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Монорепозиторий: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15, npm 11.

## Справочник

| Элемент | Назначение | Проверено |
|---|---|---|
| `workspaces` | связь пакетов в npm | да |
| `extends` | общие настройки | да |
| `composite` | проект пригоден для ссылок | да |
| `references` | порядок сборки и границы | да |
| `tsc -b` | сборка по графу | да |
| `tsc -b --clean` | очистка | да |
| `tsc -b --watch`, `--force`, `--verbose` | режимы сборки | не запускалось |
| `npm run -w <пакет>` | скрипт одного пакета | не запускалось |
| кэширование задач (Nx, Turborepo) | ускорение больших репозиториев | не запускалось |

> ⚠️ Проверить: `tsc -b --watch/--force/--verbose`, запуск скриптов отдельных пакетов (`npm run -w`), единая версия зависимостей (hoisting) и оркестраторы (Nx, Turborepo) — по документации; здесь не запускались.

## Внутреннее устройство

`tsc -b` строит граф проектов по `references`, проверяет актуальность каждого (по временам изменения и сведениям в файлах `.tsbuildinfo`) и собирает только устаревшие. Зависимые проекты читают не исходники, а `.d.ts` собранного проекта.

> ⚠️ Проверить: точные правила актуальности проекта и повторного использования результата при неизменных декларациях в TypeScript 7 — по документации; подтверждено только поведение, показанное в примерах.

## Подвохи

- **Правка тела функции** без изменения публичных типов не пересобирает зависимых: проверено выше, `app` остался прежним.
- **Результат сборки (`dist`, `.tsbuildinfo`) не коммитят:** добавьте в `.gitignore`.
- **Связь по workspaces работает после `npm install`:** без неё `@demo/core` не найдётся.
- **Циклические ссылки запрещены:** граф проектов должен быть ациклическим.
- **`composite` требует `declaration` и явного состава файлов (`include`).**

## Компромиссы и альтернативы

- **Project references или один проект:** ссылки ускоряют повторные сборки, но усложняют конфигурацию.
- **npm workspaces, pnpm или Yarn:** различаются способами установки и хранения зависимостей.
- **Оркестраторы (Nx, Turborepo):** кэш и параллельность для больших репозиториев, но новая зависимость.

> ⚠️ Проверить: сравнение npm, pnpm и Yarn workspaces, а также Nx и Turborepo — по документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Что связывает пакеты монорепозитория между собой?</summary>

npm workspaces: при `npm install` пакеты рабочего пространства линкуются, и один пакет импортирует другой по имени.

→ [основы](basics.ru.md#сборка-и-запуск)

</details>

<details><summary>2. Зачем корневой `tsconfig.json` только со ссылками?</summary>

Он задаёт граф проектов для `tsc -b`, не содержа собственных файлов (`"files": []`).

→ [основы](basics.ru.md#корневые-файлы)

</details>

<details><summary>3. Зачем `tsconfig.base.json`?</summary>

Общие настройки в одном месте; пакеты наследуют их через `extends`.

→ [основы](basics.ru.md#корневые-файлы)

</details>

<details><summary>4. Что делает `composite`?</summary>

Делает проект пригодным для ссылок: требует декларации и явный состав файлов.

→ [основы](basics.ru.md#конфигурация-пакета)

</details>

<details><summary>5. Чем `tsc -b` отличается от `tsc -p`?</summary>

`-b` строит граф ссылок и пересобирает только устаревшие проекты; `-p` собирает один проект.

→ [продвинутый уровень](advanced.ru.md#инкрементальная-сборка)

</details>

<details><summary>6. Как очистить результат сборки?</summary>

`tsc -b --clean`.

→ [продвинутый уровень](advanced.ru.md#очистка)

</details>

<details><summary>7. Что будет без `references`?</summary>

Отдельная сборка зависимого пакета не найдёт собранные типы зависимости.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>8. Что читает зависимый проект — исходники или декларации?</summary>

Декларации `.d.ts` собранного проекта.

→ [экспертный уровень](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Разрешены ли циклические ссылки?</summary>

Нет, граф проектов должен быть ациклическим.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда нужны Nx или Turborepo?</summary>

В больших репозиториях: кэш задач и параллельность; для малых хватает workspaces и `tsc -b`.

→ [экспертный уровень](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)
- [Публикация библиотеки](../library-publishing/overview.ru.md)

## Источники

- [TypeScript: Project References](https://www.typescriptlang.org/docs/handbook/project-references.html)
- [npm: Workspaces](https://docs.npmjs.com/cli/v11/using-npm/workspaces)
- [TSConfig: composite](https://www.typescriptlang.org/tsconfig/#composite)
