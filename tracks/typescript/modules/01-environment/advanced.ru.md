---
title: "Окружение и инструменты: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 01-environment
part: 1
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Окружение и инструменты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Проверено на TypeScript 7.0.2, Node.js 24.15.

## Два способа запуска

| Способ | Проверяет типы | `enum` | Когда |
|---|---|---|---|
| `tsc` → `node out/app.js` | да | да | сборка и публикация |
| `node app.ts` | нет | нет (нужен флаг) | скрипты, простые сервисы |
| `tsx app.ts` | нет | да | разработка, `enum`, широкая совместимость |

В любом случае проверку делает отдельный шаг `tsc --noEmit`: в `package.json` его обычно кладут в скрипт `typecheck`.

Node.js 24 пишет в документации, что стирание типов стабильно (stable). Он заменяет аннотации пробелами, поэтому номера строк в стеке остаются верными, а source maps не нужны.

## Что нельзя стереть

`enum` порождает код, поэтому `node` останавливается:

```console
$ node enum.ts
enum.ts:1
enum Color { Red, Green }
^^^^^^^^^^^^^^^^^^^^^^^^^
console.log(Color.Green);

SyntaxError [ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX]: TypeScript enum is not supported in strip-only mode
```

Два выхода. Флаг преобразования:

```console
$ node --experimental-transform-types enum.ts
1
```

или `tsx`:

```console
$ tsx enum.ts
1 Red
```

Лучший вариант — не использовать такой синтаксис и сказать об этом компилятору: опция `erasableSyntaxOnly` запрещает `enum`, свойства-параметры конструктора и `namespace` с кодом:

```text
a.ts(1,6): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
a.ts(2,23): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
a.ts(3,11): error TS1294: This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
```

## Расширения в импортах

Node.js требует писать расширение в относительных импортах, поэтому в `.ts`-файле пишут `./util.ts`. Компилятор по умолчанию так писать не разрешает:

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

Решение для запуска без сборки — `allowImportingTsExtensions` (допустимо вместе с `noEmit`):

```console
$ tsc -p .  # allowImportingTsExtensions: true
(no output, exit code 0)
$ node main.ts
42
```

Если же `.ts` компилируется в `.js`, используйте `rewriteRelativeImportExtensions`: компилятор перепишет `./util.ts` в `./util.js` на выходе.

## Импорт типов

Node.js не знает, что `User` — тип. Обычный импорт остаётся в коде и падает при запуске:

```console
$ node main.ts
main.ts:1
import { User, version } from "./types.ts";
         ^^^^
SyntaxError: The requested module './types.ts' does not provide an export named 'User'
```

Пометьте типы словом `type`:

```console
$ node main.ts
Ann 1
```

Опция `verbatimModuleSyntax` заставляет компилятор требовать эту пометку и не удалять импорты «по догадке»:

```text
main.ts(1,10): error TS1484: 'User' is a type and must be imported using a type-only import when 'verbatimModuleSyntax' is enabled.
```

## Рекомендуемая конфигурация для Node.js

Документация Node.js для запуска `.ts` рекомендует такую базу (TypeScript 5.8 и новее):

```json
{
  "compilerOptions": {
    "noEmit": true,
    "target": "esnext",
    "module": "nodenext",
    "rewriteRelativeImportExtensions": true,
    "erasableSyntaxOnly": true,
    "verbatimModuleSyntax": true
  }
}
```

Node.js сам `tsconfig.json` не читает: файл нужен только для `tsc` и редактора.

## Лучшие практики

- Держите `strict` включённым с первого дня; ужесточать позже дороже.
- Разделяйте проверку и запуск: скрипты `typecheck` (`tsc --noEmit`) и `start`.
- Ставьте `types` явно: список пакетов типов виден в конфигурации.
- Фиксируйте версию `typescript` в `devDependencies`: диагностики меняются между версиями.
- Не коммитьте `out/` и `dist/`: добавьте в `.gitignore`.

## Частые ошибки

- ❌ `tsc a.ts` при существующем `tsconfig.json` → ✅ `tsc -p .`; в 7.0 иначе ошибка:

```console
$ tsc a.ts  # a tsconfig.json exists in the folder
error TS5112: tsconfig.json is present but will not be loaded if files are specified on commandline. Use '--ignoreConfig' to skip this error.
```

- ❌ Считать, что ошибка типов останавливает вывод файлов → ✅ по умолчанию `.js` всё равно создаётся; остановить может `noEmitOnError`:

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
out/a.js was emitted despite the error
```

```console
a.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
nothing emitted
```

- ❌ Не подключить типы Node.js:

```text
a.ts(1,30): error TS2591: Cannot find name 'node:fs'. Do you need to install type definitions for node? Try `npm i --save-dev @types/node` and then add 'node' to the types field in your tsconfig.
```

✅ установите `@types/node` и добавьте `"types": ["node"]`.

## Сравнение с другими треками

- Python: аннотации существуют и в рантайме, но их проверяет внешний инструмент ([mypy/pyright](../../../python/modules/09-type-hints/overview.ru.md)); у TypeScript проверка встроена в компилятор, а в рантайме аннотаций нет.
- C#: проверка типов — часть компиляции в IL; в TypeScript компиляция даёт JS и не гарантирует соответствие данных типам.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [01 · Окружение JavaScript](../../../javascript/modules/01-environment/overview.ru.md)
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)

## Источники

- [Node.js: Running TypeScript natively](https://nodejs.org/docs/latest-v24.x/api/typescript.html)
- [TSConfig: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
- [TSConfig: verbatimModuleSyntax](https://www.typescriptlang.org/tsconfig/#verbatimModuleSyntax)
- [TSConfig: allowImportingTsExtensions](https://www.typescriptlang.org/tsconfig/#allowImportingTsExtensions)
- [TSConfig: noEmitOnError](https://www.typescriptlang.org/tsconfig/#noEmitOnError)
