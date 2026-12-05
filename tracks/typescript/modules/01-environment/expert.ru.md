---
title: "Окружение и инструменты: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Окружение и инструменты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Проверено на TypeScript 7.0.2, Node.js 24.15.

## Справочник

### Команда tsc

| Вызов | Что делает |
|---|---|
| `tsc` | компилирует проект по `tsconfig.json` в текущей папке |
| `tsc -p <путь>` (`--project`) | проект по файлу или папке с `tsconfig.json` |
| `tsc --init` | создаёт `tsconfig.json` с рекомендуемыми значениями |
| `tsc --noEmit` | проверка без вывода файлов |
| `tsc --watch` (`-w`) | следит за файлами и перепроверяет |
| `tsc --showConfig` | печатает итоговую конфигурацию |
| `tsc --build` (`-b`) | сборка проектов со ссылками, только устаревшие |
| `tsc --ignoreConfig` | игнорировать найденный `tsconfig.json` (нужно для `tsc файл.ts` при его наличии) |
| `tsc --version`, `--help`, `--help --all` | справка |
| `--checkers N`, `--builders N`, `--singleThreaded` | параллелизм в 7.0 (эксперимент: `--checkers`, `--builders`) |

### Значения по умолчанию в 7.0

| Опция | Значение |
|---|---|
| `strict` | `true` |
| `module` | `esnext` (по описанию релиза) |
| `target` | `es2025` по справке `tsc --help` (версия перед `esnext`) |
| `types` | `[]` |
| `noUncheckedSideEffectImports` | `true` |
| `esModuleInterop` | `true` (значение `false` — ошибка) |
| `rootDir` | `./` |
| `libReplacement` | `false` |

### Опции, убранные в 7.0

`target: es5`, `downlevelIteration`, `moduleResolution: node`/`node10`/`classic`, `module: amd`/`umd`/`systemjs`/`none`, `baseUrl`, `esModuleInterop: false`, `allowSyntheticDefaultImports: false`, `alwaysStrict: false`.

### Семейство strict

| Опция | Находит |
|---|---|
| `strictNullChecks` | использование `null`/`undefined` как значения другого типа |
| `noImplicitAny` | параметры и переменные с неявным `any` |
| `strictFunctionTypes` | контравариантность параметров функций |
| `strictBindCallApply` | типы в `bind`/`call`/`apply` |
| `strictPropertyInitialization` | поля класса без инициализации |
| `noImplicitThis` | неявный `this: any` |
| `useUnknownInCatchVariables` | `catch (e)` типизирует `e` как `unknown` |
| `alwaysStrict` | `"use strict"` в выводе |

### Node.js и `.ts`

| Что | Поведение (Node.js 24) |
|---|---|
| Расширения | обязательны в импортах: `./a.ts` |
| `.ts` | формат по `type` в ближайшем `package.json` |
| `.mts` / `.cts` | всегда ESM / CommonJS |
| `.tsx` | не поддерживается |
| `enum`, `namespace` с кодом, свойства-параметры, `import x = require()` | `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`, нужен `--experimental-transform-types` |
| `--no-strip-types` | отключает стирание |
| Декораторы | не преобразуются, ошибка разбора |
| `node_modules` | `.ts` внутри не обрабатываются |
| `paths` из tsconfig | не поддерживаются; используйте `imports` с `#` |
| `tsconfig.json` | рантаймом не читается |

## Внутреннее устройство

Компилятор проходит этапы: сканер и парсер строят синтаксическое дерево, binder связывает имена с символами, checker проверяет типы, emitter пишет `.js`, `.d.ts` и source maps. Начиная с 7.0 всё это — нативная программа на Go; отдельные стадии проверки можно запускать параллельно (`--checkers`).

Стирание типов в Node.js — другая операция: он не строит типов вообще, а заменяет синтаксис аннотаций пробелами. Поэтому `node app.ts` быстр, не видит ошибок и не понимает конструкций, для которых нужна генерация кода.

Из этого вытекает правило: всё, что `tsc` проверяет, и всё, что среда стирает — разные вопросы. Опции `erasableSyntaxOnly` и `verbatimModuleSyntax` согласуют их, делая сопоставимым то, что видит автор, и то, что исполняет рантайм.

## Подвохи

- **Вывод создаётся при ошибках типов.** Тип — не гарантия, что `.js` не появится:

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
out/a.js was emitted despite the error
```

- **Тип не защищает данные.** Типы стёрты, поэтому значение другого типа проходит дальше без жалоб, если ошибка скрыта (`as`, `any`):

```console
$ node app.ts
Ann not a number
```

- **`tsc файл.ts` рядом с `tsconfig.json`** — ошибка в 7.0:

```console
$ tsc a.ts  # a tsconfig.json exists in the folder
error TS5112: tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.
```

- **`.ts` в импорте** без нужной опции не компилируется (TS5097):

```ts
import { double } from "./util.ts";
console.log(double(21));
```

Ошибки компилятора:

```text
snippet.ts(1,24): error TS5097: An import path can only end with a '.ts' extension when 'allowImportingTsExtensions' is enabled.
```

```text
42
```

- **Тип, импортированный как значение,** валит запуск в Node.js:

```console
$ node main.ts
main.ts:1
import { User, version } from "./types.ts";
         ^^^^
SyntaxError: The requested module './types.ts' does not provide an export named 'User'
```

- **Без `types` не видны типы Node.js:**

```text
a.ts(1,30): error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| `tsc` для проверки и сборки | единственный источник истины по типам | отдельный шаг в процессе |
| `node app.ts` | ничего не нужно ставить | только стираемый синтаксис, нет проверок |
| `tsx` | `enum`, удобная разработка | нет проверок типов, лишняя зависимость |
| Сборщики (esbuild, swc, vite) | скорость, бандлинг | тоже не проверяют типы; нужен `tsc --noEmit` рядом |

## Вопросы с собеседований

<details><summary>1. Стирает ли `tsc` типы и меняет ли он поведение программы?</summary>

Типы стираются при выводе JavaScript; поведение определяет JS-код. Типы влияют только на диагностику (и на то, что можно выразить: например, `enum` и `namespace` порождают код).

→ [basics](basics.ru.md)

</details>

<details><summary>2. Проверяет ли Node.js типы при `node app.ts`?</summary>

Нет. Node.js 24 стирает аннотации (type stripping) без проверки; ошибки типов находит только `tsc --noEmit` или редактор.

→ [basics](basics.ru.md)

</details>

<details><summary>3. Что даёт `strict` и что в TypeScript 7.0 изменилось с ним по умолчанию?</summary>

`strict` включает семейство проверок (`strictNullChecks`, `noImplicitAny`, `strictFunctionTypes`, `strictBindCallApply`, `strictPropertyInitialization`, `noImplicitThis`, `useUnknownInCatchVariables`, `alwaysStrict`). В 7.0 `strict` по умолчанию `true`.

→ [basics](basics.ru.md)

</details>

<details><summary>4. Почему `node app.ts` падает на `enum`?</summary>

`enum` порождает код, а type stripping умеет только стирать. Решения: `--experimental-transform-types`, запуск через `tsx`, либо замена `enum` на объект `as const` и включение `erasableSyntaxOnly`.

→ [advanced](advanced.ru.md)

</details>

<details><summary>5. Для чего `erasableSyntaxOnly`?</summary>

Запрещает синтаксис, который нельзя просто стереть: `enum`, `namespace` с кодом, свойства-параметры конструктора, `import x = require()`. Так код гарантированно запускается Node.js без преобразования.

→ [advanced](advanced.ru.md)

</details>

<details><summary>6. Зачем `import type` / `verbatimModuleSyntax`?</summary>

Node.js стирает аннотации, но не знает, какой импорт — тип. Импорт типа без `type` остаётся в коде и падает в рантайме. `verbatimModuleSyntax` заставляет писать `type` явно и сохраняет остальные импорты как есть.

→ [advanced](advanced.ru.md)

</details>

<details><summary>7. Что произойдёт при `tsc a.ts`, если в папке есть `tsconfig.json`?</summary>

В TypeScript 7.0 это ошибка: файлы в командной строке при наличии `tsconfig.json` не допускаются без `--ignoreConfig`.

→ [expert](expert.ru.md)

</details>

<details><summary>8. Выдаёт ли `tsc` JavaScript, если есть ошибки типов?</summary>

Да, по умолчанию выдаёт и завершается с кодом ошибки. Чтобы не выдавать, нужен `noEmitOnError`.

→ [expert](expert.ru.md)

</details>

<details><summary>9. Почему `import { double } from "./util.ts"` не компилируется?</summary>

Расширение `.ts` в импорте разрешает только `allowImportingTsExtensions` (при `noEmit`) или `rewriteRelativeImportExtensions`; иначе TS5097.

→ [expert](expert.ru.md)

</details>

<details><summary>10. Почему без `types` в `tsconfig` не находится `node:fs`?</summary>

В 7.0 `types` по умолчанию `[]`: пакеты `@types/*` не подключаются автоматически. Нужно `"types": ["node"]` (или `["*"]` для прежнего поведения).

→ [expert](expert.ru.md)

</details>

<details><summary>11. Чем `tsc` отличается от `tsx` и от `node file.ts`?</summary>

`tsc` проверяет типы (и может выдавать JS); `node file.ts` и `tsx` только запускают, стирая типы; `tsx` дополнительно преобразует `enum` и поддерживает больше форматов импорта.

→ [advanced](advanced.ru.md)

</details>

<details><summary>12. Что убрано в TypeScript 7.0 из опций?</summary>

Среди прочего: `target: es5`, `downlevelIteration`, `moduleResolution: node10`/`classic`, `baseUrl`, модули `amd`/`umd`/`systemjs`.

→ [expert](expert.ru.md)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)

## Источники

- [Announcing TypeScript 7.0](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/)
- [TSConfig Reference](https://www.typescriptlang.org/tsconfig/)
- [TypeScript: tsc CLI Options](https://www.typescriptlang.org/docs/handbook/compiler-options.html)
- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
