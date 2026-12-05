---
title: "Упражнения: сборка и монорепозитории"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 16-build-and-monorepos
part: 2
tags: [typescript,build,esbuild,project-references,composite,monorepo,npm-workspaces,tsc]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Упражнения: сборка и монорепозитории

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Сборка esbuild

**Задача:** соберите `src/main.ts` (импортирующий `src/util.ts`) в один файл `dist/main.js` через esbuild и запустите результат.

**Ожидаемый результат:** `42`.

<details><summary>Подсказка</summary>

`--bundle --format=esm --outfile=dist/main.js`.

</details>

<details><summary>Решение</summary>

```console
$ npx esbuild src/main.ts --bundle --format=esm --outfile=dist/main.js
$ node dist/main.js
42
```

</details>

## 2. 🟡 Ошибка в зависимости

**Задача:** создайте два проекта `core` и `app` со ссылкой и убедитесь, что ошибка типа в `core` останавливает сборку `app`.

**Ожидаемый результат:** одна ошибка `TS2322` из `core`.

<details><summary>Подсказка</summary>

`tsc -b` в корне с `references`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc -b
core/src/index.ts(1,14): error TS2322: Type 'string' is not assignable to type 'number'.
(exit code 2)
```

</details>

## 3. 🔴 Забытый composite

**Задача:** уберите `composite` у `core` и посмотрите, какие ошибки выдаёт `tsc -b`.

**Ожидаемый результат:** ошибка TS6306.

<details><summary>Подсказка</summary>

ссылаемый проект обязан быть `composite`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc -b
app/tsconfig.json(1,168): error TS6306: Referenced project 'core' must have setting "composite": true.
(exit code 2)
```

</details>
