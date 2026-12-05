---
title: "vitest"
lang: ru
track: typescript
kind: library
doc: overview
slug: vitest
part: 2
levels: [1, 2, 3, 4]
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest

🌐 **Русский** · [English](overview.en.md)

> Vitest — тестовый фреймворк для TypeScript и JavaScript на основе Vite: TypeScript без отдельной сборки, совместимый с Jest API (`describe`, `it`, `expect`), режим наблюдения, моки и покрытие.

## Коротко

Vitest запускает тесты на `.ts` без отдельного шага компиляции, использует знакомый по Jest API и настраивается одним файлом `vitest.config.ts`. По умолчанию `vitest` работает в режиме наблюдения, а `vitest run` один раз выполняет тесты (подходит для CI). Файлы и тесты фильтруются аргументами командной строки, а несколько наборов тестов (например, быстрые и медленные) описываются через `projects`. Подробный разбор тестирования на TypeScript — в [модуле 14](../../modules/14-testing-vitest/overview.ru.md); здесь — справка по самой библиотеке.

## Ключевые идеи

- `vitest run` — один прогон; `vitest` — режим наблюдения.
- Файлы тестов находятся по шаблону имён (`*.test.ts`, `*.spec.ts`) или по `include`.
- Фильтры: часть имени файла и `-t` для имени теста.
- `expect.extend` добавляет свои матчеры; типы дополняются через `declare module "vitest"`.
- `setupFiles` выполняются перед каждым файлом тестов.
- `projects` делят запуск на именованные наборы с разной конфигурацией.
- Типы не проверяются при запуске: используйте `tsc --noEmit` или режим типовых тестов.

## Минимальный пример

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

`calc.test.ts`:

```ts
import { describe, expect, it } from "vitest";
import { add, div } from "./calc.js";

describe("calc", () => {
  it("adds", () => {
    expect(add(1, 2)).toBe(3);
  });

  it("divides", () => {
    expect(div(6, 3)).toBe(2);
  });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ other.test.ts > is a second file
 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  2 passed (2)
      Tests  3 passed (3)
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Проект на Vite, TypeScript, ESM | vitest |
| Миграция с Jest | vitest: близкий API |
| Встроенный раннер без зависимостей | `node:test` |
| Тесты в браузере с реальным движком | браузерный режим vitest или Playwright |

- ❌ Не полагайтесь на vitest как на проверку типов: он стирает типы.
- ❌ Не включайте глобальные функции (`globals`) без необходимости: явные импорты прозрачнее.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запуск, фильтры, `include` и `setupFiles` |
| [2. Продвинутая теория](advanced.ru.md) | свои матчеры, окружение, таблицы параметров, `projects` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript vitest level 5` |
| 6. Тесты | пока не создан — `/learn typescript vitest level 6` |

## Связанные материалы

- [14 · Тестирование: vitest](../../modules/14-testing-vitest/overview.ru.md)
- [13 · Ошибки и валидация](../../modules/13-errors-and-validation/overview.ru.md)
- tsx
- [tsx](../tsx/overview.ru.md) — запуск TypeScript без сборки
