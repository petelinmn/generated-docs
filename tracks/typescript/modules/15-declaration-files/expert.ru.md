---
title: "Файлы деклараций: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 15-declaration-files
part: 2
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Файлы деклараций: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `declare function`, `declare const`, `declare var`, `declare class` | описание существующего значения | без реализации |
| `declare module "имя" { … }` | типы для модуля | в файле без `import`/`export` объявляет модуль |
| `declare module "имя";` | краткая форма | все импорты — `any` |
| `declare module "*.svg"` | маска | сопоставление по шаблону |
| `declare global { … }` | глобальные типы из модуля | только в файле-модуле |
| `declare namespace` | группа имён | сливается с функцией, классом, перечислением |
| `export =` и `import x = require()` | модули CommonJS | в `.cts`-файлах |
| `interface` с одним именем | слияние | `type` не сливается |
| `types`, `typings` в `package.json` | путь к декларациям | `exports` с условием `types` |
| `@types/имя` | декларации из DefinitelyTyped | подключаются автоматически, если нет `types` |
| `declaration`, `emitDeclarationOnly`, `declarationMap` | генерация `.d.ts` | нужен `rootDir` или общий корень исходников |
| `skipLibCheck` | не проверять `.d.ts` | включён в `tsc --init` |
| `/// <reference types="…" />` | подключение типов | редко нужен в модулях |

> ⚠️ Проверить: порядок, в котором компилятор ищет декларации для пакета (`types`/`exports`, затем `@types`), и поведение `typesVersions` — по документации, не проверено запуском.

## Внутреннее устройство

Для импорта компилятор по правилам `moduleResolution` ищет файл `.ts`, `.tsx`, `.d.ts`, а для пакета — поле `types`/`exports` в его `package.json`, затем пакет `@types/…`. Найденный `.d.ts` читается как набор типов без кода; во время выполнения Node.js загрузит настоящий `.js`, поэтому декларации и реализация обязаны совпадать — компилятор этого не проверяет. Файл без `import`/`export` считается скриптом и вносит объявления в глобальную область; файл с ними — модулем. Для генерации `.d.ts` компилятор выводит типы экспортируемых значений и записывает их; приватные члены класса остаются именами без типов.

## Подвохи

- **`.d.ts` с `import` перестаёт быть глобальным.** Имя из него становится недоступным без явного импорта:

`globals.d.ts`:

```ts
import type { Pair } from "./util.js";
declare var APP_VERSION: string;
export type P = Pair;
```

`util.ts`:

```ts
export type Pair = [number, number];
```

```ts
console.log(APP_VERSION);
```

```text
main.ts(1,13): error TS2304: Cannot find name 'APP_VERSION'.
```

- **`declare const` не попадает в `globalThis`**, `declare var` попадает (см. базовую теорию).
- **Для генерации деклараций нужен `rootDir`.** В TypeScript 7 при его отсутствии компилятор сообщает об ошибке:

```console
$ npx tsc -p .
tsconfig.json(1,67): error TS5011: The common source directory of 'tsconfig.json' is './src'. The 'rootDir' setting must be explicitly set to this or another path to adjust your output's file layout.
```

- **Ambient `const enum` при `verbatimModuleSyntax`** недоступен:

```ts
declare const enum Dir { Up, Down }
console.log(Dir.Up);
```

```text
snippet.ts(2,13): error TS2748: Cannot access ambient const enums when 'verbatimModuleSyntax' is enabled.
```

- **Декларации не проверяются на соответствие JavaScript.** Если `.d.ts` обещает функцию, которой нет, ошибка возникнет только во время выполнения.
- **`skipLibCheck` скрывает ошибки** деклараций, включая чужие.
- **Расширение модуля требует существующего модуля** с тем же путём; опечатка в пути создаёт новый модуль.

## Компромиссы и альтернативы

- **Собственные декларации или `@types`:** пакет `@types` поддерживается сообществом и может отставать от версии библиотеки; собственные декларации точны, но требуют поддержки.
- **`.d.ts` или JSDoc в JavaScript:** TypeScript может проверять `.js` по комментариям JSDoc (`allowJs`, `checkJs`) — подходит для постепенной миграции (см. модуль 21).
- **Генерация или ручные декларации для своей библиотеки:** генерация надёжнее; вручную пишут только для чужого JavaScript.

## Вопросы с собеседований

<details><summary>1. Что такое файл `.d.ts`?</summary>

Файл, содержащий только типы без реализации: он описывает форму JavaScript-кода для компилятора.

→ [основы](basics.ru.md#файл-dts-рядом-с-javascript)

</details>

<details><summary>2. Что означает ошибка TS7016?</summary>

Для импортируемого модуля нет деклараций типов: нужен `@types/…`, собственный `.d.ts` или `declare module`.

→ [основы](basics.ru.md#пакет-без-типов)

</details>

<details><summary>3. Что такое `@types`?</summary>

Пакеты с декларациями из проекта DefinitelyTyped для JavaScript-библиотек без собственных типов.

→ [основы](basics.ru.md#пакеты-types)

</details>

<details><summary>4. Чем `declare var` отличается от `declare const` для глобальных имён?</summary>

`var` попадает в `globalThis`, `const` — нет.

→ [основы](basics.ru.md#глобальные-объявления)

</details>

<details><summary>5. Как описать импорт `*.svg`?</summary>

`declare module "*.svg" { const url: string; export default url; }`.

→ [продвинутая теория](advanced.ru.md#маски-модулей)

</details>

<details><summary>6. Что такое расширение модуля (module augmentation)?</summary>

Блок `declare module "путь"` в файле-модуле: интерфейсы сливаются с существующими, добавляя свойства.

→ [продвинутая теория](advanced.ru.md#расширение-модуля)

</details>

<details><summary>7. Зачем `declare global`?</summary>

Расширять глобальные типы (например, `Array`) из файла-модуля.

→ [продвинутая теория](advanced.ru.md#расширение-глобальных-типов)

</details>

<details><summary>8. Что такое слияние деклараций?</summary>

Объявления с одним именем (интерфейсы, пространства имён и функции) объединяются в одно.

→ [продвинутая теория](advanced.ru.md#слияние-деклараций)

</details>

<details><summary>9. Почему `.d.ts` с `import` не создаёт глобальных имён?</summary>

Он становится модулем: его объявления видимы только при импорте; глобальные объявляют в `declare global`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Что делает `skipLibCheck`?</summary>

Пропускает проверку `.d.ts`-файлов: быстрее, но ошибки в декларациях не видны.

→ [продвинутая теория](advanced.ru.md#skiplibcheck)

</details>

<details><summary>11. Зачем нужен `rootDir` при генерации деклараций?</summary>

Определяет структуру выходных папок; в TypeScript 7 корень по умолчанию — папка с `tsconfig.json`, и если исходники лежат глубже (`src/`), без явного `rootDir` возникает ошибка TS5011.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>12. Проверяет ли компилятор, что `.d.ts` соответствует JavaScript?</summary>

Нет: расхождение проявится только во время выполнения.

→ [экспертная теория](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript Handbook: Declaration Files](https://www.typescriptlang.org/docs/handbook/declaration-files/introduction.html)
- [TypeScript Handbook: Declaration Merging](https://www.typescriptlang.org/docs/handbook/declaration-merging.html)
- [TSConfig: declaration](https://www.typescriptlang.org/tsconfig/#declaration)
- [DefinitelyTyped](https://github.com/DefinitelyTyped/DefinitelyTyped)
