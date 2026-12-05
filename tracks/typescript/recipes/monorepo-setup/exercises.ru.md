---
title: "Упражнения: монорепозиторий"
lang: ru
track: typescript
kind: recipe
doc: exercises
slug: monorepo-setup
part: 3
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Упражнения: монорепозиторий

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Два пакета

**Задача:** создайте `core` и `app`, свяжите их workspaces и соберите `tsc -b`.

**Ожидаемый результат:** `node packages/app/dist/main.js` печатает 3.

<details><summary>Подсказка</summary>

`workspaces`, `references`, `composite`.

</details>

<details><summary>Решение</summary>

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

</details>

## 2. 🟡 Что пересобрано

**Задача:** измените только приложение и убедитесь, что пересобрано оно одно.

**Ожидаемый результат:** `core: unchanged`, `app: rebuilt`.

<details><summary>Подсказка</summary>

`tsc -b` и сравнение времён.

</details>

<details><summary>Решение</summary>

```console
$ npm install
added 2 packages
$ npx tsc -b   # first build
$ node stamp.mjs save
$ npx tsc -b   # nothing changed
$ node stamp.mjs
core: unchanged
app: unchanged
$ # edit packages/app/src/main.ts
$ npx tsc -b
$ node stamp.mjs
core: unchanged
app: rebuilt
$ # add an export to packages/core/src/index.ts (the public types change)
$ npx tsc -b
$ node stamp.mjs
core: rebuilt
app: rebuilt
```

</details>

## 3. 🔴 Ошибка зависимости

**Задача:** сломайте тип в приложении и прочитайте ошибку сборки.

**Ожидаемый результат:** ошибка TS2322 с путём `packages/app`.

<details><summary>Подсказка</summary>

`tsc -b` показывает путь пакета.

</details>

<details><summary>Решение</summary>

```console
$ npm install
added 2 packages
$ npx tsc -b
packages/app/src/main.ts(3,7): error TS2322: Type 'number' is not assignable to type 'string'.
(exit code 2)
```

</details>
