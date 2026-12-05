---
title: "Модули и tsconfig"
lang: ru
track: typescript
kind: module
doc: overview
slug: 08-modules-and-tsconfig
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,modules,esm,commonjs,tsconfig,module-resolution,verbatim-module-syntax,project-references]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Модули и tsconfig

🌐 **Русский** · [English](overview.en.md)

> Модули и конфигурация TypeScript: `import`/`export`, ESM и CommonJS, `module`, `moduleResolution` и ключевые опции `tsconfig.json`.

## Коротко

Каждый файл с `import` или `export` — модуль. Как компилятор находит импортируемые файлы и в какой формат превращает модули, задают `module` и `moduleResolution` в `tsconfig.json`. Для Node.js выбирают `"module": "nodenext"`: форматом файла управляют расширение (`.mts`, `.cts`) и поле `type` в `package.json`, а в относительных путях пишут расширение `.js`. Для кода, который собирает бандлер, подходит `"moduleResolution": "bundler"`. Остальные опции `tsconfig` включают строгие проверки и управляют выходными файлами. Предыдущий модуль — [07 · Классы](../07-classes/overview.ru.md), следующий — [09 · Служебные типы](../09-utility-types/overview.ru.md).

## Ключевые идеи

- `import`/`export` делают файл модулем; без них файл — «скрипт» с глобальной областью видимости (в режиме `moduleDetection: "force"` модулем становится любой файл).
- В `nodenext` в относительных импортах пишут расширение **выходного** файла: `./util.js`, даже если исходник — `util.ts`.
- `import type` и `export type` стираются при компиляции и не создают зависимости во время выполнения.
- Формат модуля в `nodenext` определяют расширение и `"type"` в `package.json`: `.mts` — всегда ESM, `.cts` — всегда CommonJS.
- В TypeScript 7 `strict` включён по умолчанию, а `types` по умолчанию пуст: типы Node.js подключают явно (`"types": ["node"]`).
- `tsc --showConfig` печатает итоговую конфигурацию, `tsc --init` создаёт стартовый `tsconfig.json`.
- Опции `baseUrl` и `moduleResolution: "node10"` в TypeScript 7 удалены.

## Минимальный пример

`util.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
export type Pair = [number, number];
```

```ts
import { add, type Pair } from "./util.js";

const p: Pair = [1, 2];
console.log(add(...p));
```

```text
3
```

## Когда использовать и когда нет

| Ситуация | Настройка |
|---|---|
| Приложение или библиотека для Node.js | `module: nodenext` |
| Код собирает Vite, esbuild, webpack | `module: esnext`, `moduleResolution: bundler` |
| Файл запускает сам Node.js без сборки | `erasableSyntaxOnly`, `rewriteRelativeImportExtensions` |
| Нужны типы и для `tsc`, и для бандлера | `verbatimModuleSyntax` |

- ❌ Не оставляйте `moduleResolution` на значении, не соответствующем среде выполнения: код пройдёт проверку типов, но не запустится.
- ❌ Не копируйте чужой `tsconfig.json` целиком: каждая опция должна быть понятна.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `import`/`export`, расширения в путях, `import type`, `tsconfig.json`, строгие опции |
| [2. Продвинутая теория](advanced.ru.md) | ESM и CommonJS, `module`/`moduleResolution`, `paths`, `extends`, `composite`, `erasableSyntaxOnly` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 08-modules-and-tsconfig level 5` |
| 6. Тесты | пока не создан — `/learn typescript 08-modules-and-tsconfig level 6` |

## Связанные материалы

- [07 · Классы](../07-classes/overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [01 · Окружение TypeScript](../01-environment/overview.ru.md)
- [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [21 · TypeScript в продакшене](../21-typescript-in-production/overview.ru.md) — миграция с JavaScript, строгость, проектирование API
- [tsx (библиотека)](../../libraries/tsx/overview.ru.md) — запуск TypeScript без сборки
