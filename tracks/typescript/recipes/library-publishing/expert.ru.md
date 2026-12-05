---
title: "Публикация библиотеки: экспертная теория"
lang: ru
track: typescript
kind: recipe
doc: expert
slug: library-publishing
part: 3
tags: [library-publishing,npm,package-exports,declaration-files,dual-package,esm,commonjs,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11"
status: draft
updated: 2026-12-04
---

# Публикация библиотеки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовый](basics.ru.md) и [продвинутый уровни](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15, esbuild 0.28.2, npm 11.

## Двойная поставка: ESM и CommonJS

Чтобы пакет работал и через `import`, и через `require`, у каждой точки входа два условия. Вторая сборка делается esbuild; декларации для CommonJS лежат в файле `.d.cts` (здесь — копия `.d.ts`):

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

## Справочник

| Поле или шаг | Назначение | Проверено |
|---|---|---|
| `exports` | публичные точки входа и условия | да |
| условие `types` | путь к `.d.ts` | да |
| условия `import` / `require` | разные файлы для ESM и CommonJS | да |
| `files` | состав пакета | да |
| `npm pack --dry-run` | список файлов без публикации | да |
| самоссылка по имени пакета | проверка потребителем | да |
| `.d.cts` | декларации для CommonJS | да (копия) |
| `main`, `module`, `types` верхнего уровня | запасные поля для старых инструментов | не запускалось |
| `publishConfig`, `provenance`, `npm publish` | публикация | не запускалось |
| `sideEffects` | подсказка сборщикам | не запускалось |

> ⚠️ Проверить: проверка декларационной совместимости инструментом (например, `arethetypeswrong`), поле `sideEffects`, `npm publish` с `provenance` — по документации; здесь не запускалось (публикация наружу не выполнялась).

## Внутреннее устройство

Node.js и TypeScript разрешают `import "mylib"` через `exports`: выбирается первая подходящая запись по условиям (`import`, `require`, `types`, `default`). Для CommonJS-потребителя TypeScript выбирает декларации по расширению: `.d.cts` соответствует `.cjs`.

## Подвохи

- **Копия `.d.ts` как `.d.cts` работает для простых типов:** при сложных зависимостях между модулями нужна полноценная сборка деклараций для CommonJS.
- **Ошибка `ERR_PACKAGE_PATH_NOT_EXPORTED`** для путей вне `exports` — намеренная (проверено).
- **Двойная поставка риска «двух копий» пакета:** состояние модуля, загруженного и как ESM, и как CommonJS, не общее.
- **`npm publish` необратим:** снять версию с публикации можно лишь ограниченно, поэтому сначала `--dry-run`.

## Компромиссы и альтернативы

- **Только ESM:** проще; CommonJS-потребители используют динамический `import()` (или `require` ESM в новых версиях Node.js).
- **Сборщик (`tsup`, `unbuild`) или `tsc` + esbuild:** сборщики объединяют шаги, но добавляют зависимость.
- **Монорепозиторий и публикация нескольких пакетов:** см. [рецепт](../monorepo-setup/overview.ru.md).

> ⚠️ Проверить: возможность `require` ESM-модулей в Node.js 24 и сравнение с `tsup`/`unbuild` — по документации; не запускалось.

## Вопросы с собеседований

<details><summary>1. Что потребитель получает при установке пакета?</summary>

Собранный JavaScript, декларации `.d.ts` и `package.json`; исходники — только если они попали в пакет.

→ [основы](basics.ru.md#что-попадёт-в-пакет)

</details>

<details><summary>2. Зачем поле `exports`?</summary>

Определяет публичные точки входа и закрывает остальное; задаёт условия `types`, `import`, `require`.

→ [основы](basics.ru.md#packagejson-и-tsconfigjson)

</details>

<details><summary>3. Как проверить пакет без публикации?</summary>

`npm pack --dry-run` для списка файлов и самоссылка по имени пакета и проверка типов отдельной конфигурацией.

→ [основы](basics.ru.md#что-попадёт-в-пакет)

</details>

<details><summary>4. Что даёт поле `files`?</summary>

Ограничивает содержимое пакета, исключая исходники и тесты.

→ [основы](basics.ru.md#что-попадёт-в-пакет)

</details>

<details><summary>5. Что произойдёт при импорте файла вне `exports`?</summary>

Ошибка `ERR_PACKAGE_PATH_NOT_EXPORTED`.

→ [продвинутый уровень](advanced.ru.md#закрытые-внутренности)

</details>

<details><summary>6. Как проверить типы глазами потребителя?</summary>

Отдельный файл и конфигурация, импортирующие пакет по имени.

→ [продвинутый уровень](advanced.ru.md#проверка-типов-глазами-потребителя)

</details>

<details><summary>7. Почему условие `types` ставят первым?</summary>

Условия проверяются по порядку; `default` совпадает с любым запросом и загораживает последующие.

→ [продвинутый уровень](advanced.ru.md#частые-ошибки)

</details>

<details><summary>8. Как организовать двойную поставку?</summary>

Два условия (`import`, `require`) с отдельными файлами и декларациями (`.d.ts`, `.d.cts`), вторая сборка (например, esbuild).

→ [экспертный уровень](expert.ru.md#двойная-поставка-esm-и-commonjs)

</details>

<details><summary>9. В чём риск двойной поставки?</summary>

Две копии модуля с разным состоянием при загрузке из ESM и CommonJS.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>

<details><summary>10. Почему сначала `--dry-run`?</summary>

Публикация необратима; пробный запуск показывает состав пакета.

→ [экспертный уровень](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)
- [Монорепозиторий](../monorepo-setup/overview.ru.md)

## Источники

- [Node.js: Package exports](https://nodejs.org/api/packages.html#exports)
- [Node.js: Dual CommonJS/ES module packages](https://nodejs.org/api/packages.html#dual-commonjses-module-packages)
- [TypeScript: Modules — Reference](https://www.typescriptlang.org/docs/handbook/modules/reference.html)
