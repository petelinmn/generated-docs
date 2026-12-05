---
title: "Файлы деклараций"
lang: ru
track: typescript
kind: module
doc: overview
slug: 15-declaration-files
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,declaration-files,d-ts,definitelytyped,module-augmentation,declaration-merging,ambient-declarations]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Файлы деклараций

🌐 **Русский** · [English](overview.en.md)

> Файлы деклараций TypeScript (`.d.ts`): как описать типы для JavaScript-кода, пакеты `@types`, `declare module`, слияние деклараций и расширение чужих модулей.

## Коротко

Файл `.d.ts` содержит только типы, без кода: он описывает форму JavaScript-модуля, чтобы компилятор мог проверять его использование. Типы бывают в самом пакете (`types` или `exports` в `package.json`), в отдельном пакете `@types/…` из DefinitelyTyped, в собственном файле `.d.ts` проекта или создаются компилятором при `declaration: true`. Если для импорта нет деклараций, `tsc` сообщает TS7016. Чужие типы можно расширять: слиянием интерфейсов и `declare module`. Предыдущий модуль — [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md), следующий — [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md).

## Ключевые идеи

- `.d.ts` описывает код, но не содержит реализации; `declare` помечает «это существует во время выполнения».
- Рядом с `legacy.js` файл `legacy.d.ts` даёт типы для импорта `./legacy.js`.
- Пакет без типов даёт ошибку TS7016; починить можно `declare module "имя";` (всё `any`) или полным описанием.
- `declare var` создаёт глобальное имя, видимое и через `globalThis`; `declare const` — нет.
- Файл `.d.ts` с `import`/`export` становится модулем, и его верхнеуровневые объявления перестают быть глобальными; глобалы тогда объявляют в `declare global { … }`.
- Интерфейсы с одним именем сливаются; так расширяют чужие типы.
- `declaration: true` заставляет `tsc` генерировать `.d.ts` для библиотеки.

## Минимальный пример

`legacy.js`:

```js
export function greet(name) { return "hi " + name; }
export const VERSION = "1.0";
```

`legacy.d.ts`:

```ts
export declare function greet(name: string): string;
export declare const VERSION: string;
```

```ts
import { greet, VERSION } from "./legacy.js";
console.log(greet("Ann"), VERSION);
```

```text
hi Ann 1.0
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Типы для JavaScript-файла рядом с проектом | `.d.ts` рядом с файлом |
| Типы для пакета из npm | `@types/имя`, а если нет — `declare module` |
| Импорт `*.svg`, `*.css` | `declare module "*.svg"` |
| Глобальная переменная от окружения | `declare var` |
| Добавить поле в чужой интерфейс | слияние или `declare module` |
| Опубликовать собственную библиотеку | `declaration: true` |

- ❌ Не пишите `declare module "x";` как постоянное решение: всё станет `any`.
- ❌ Не пишите декларации для собственного TypeScript-кода: компилятор сгенерирует их сам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `.d.ts` рядом с JavaScript, `@types`, пакеты без типов, глобальные объявления, генерация деклараций |
| [2. Продвинутая теория](advanced.ru.md) | маски модулей, расширение модулей и глобальных типов, слияние, перегрузки, `skipLibCheck` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 15-declaration-files level 5` |
| 6. Тесты | пока не создан — `/learn typescript 15-declaration-files level 6` |

## Связанные материалы

- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [14 · Тестирование: vitest](../14-testing-vitest/overview.ru.md)
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- Публикация библиотеки
- [16 · Сборка и монорепозитории](../16-build-and-monorepos/overview.ru.md)
- [Публикация библиотеки](../../recipes/library-publishing/overview.ru.md) — `exports`, типы, ESM и CommonJS
