---
title: "Упражнения: публикация библиотеки"
lang: ru
track: typescript
kind: recipe
doc: exercises
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Упражнения: публикация библиотеки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Сборка и самоссылка

**Задача:** соберите пакет `mylib` и импортируйте его по имени.

**Ожидаемый результат:** `node check.mjs` печатает 3.

<details><summary>Подсказка</summary>

`exports` с условиями `types` и `default`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc -p .
$ ls dist
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
$ node check.mjs   # imports the package by its own name
3
```

</details>

## 2. 🟡 Что в пакете

**Задача:** выведите список файлов будущего пакета.

**Ожидаемый результат:** в списке `dist/…` и `package.json`, нет `src/`.

<details><summary>Подсказка</summary>

`files` и `npm pack --dry-run`.

</details>

<details><summary>Решение</summary>

```console
$ npx tsc -p .
$ npm pack --dry-run   # list of files in the tarball
dist/index.d.ts
dist/index.js
dist/internal.d.ts
dist/internal.js
package.json
```

</details>

## 3. 🔴 Двойная поставка

**Задача:** добавьте CommonJS-сборку и проверьте `import` и `require`.

**Ожидаемый результат:** оба варианта печатают 3.

<details><summary>Подсказка</summary>

условия `import` и `require`, esbuild и `.d.cts`.

</details>

<details><summary>Решение</summary>

```json
// package.json
{
  "name": "mylib",
  "version": "1.0.0",
  "type": "module",
  "exports": {
    ".": {
      "import": {
        "types": "./dist/index.d.ts",
        "default": "./dist/index.js"
      },
      "require": {
        "types": "./dist/index.d.cts",
        "default": "./dist/index.cjs"
      }
    }
  },
  "files": [
    "dist"
  ]
}
```

```console
$ npx tsc -p .
$ npx esbuild src/index.ts --format=cjs --outfile=dist/index.cjs
$ cp dist/index.d.ts dist/index.d.cts
$ node check.mjs   # ESM
3
$ node check.cjs   # CommonJS
3
```

</details>
