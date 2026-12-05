---
title: "Тестирование: vitest"
lang: ru
track: typescript
kind: module
doc: overview
slug: 14-testing-vitest
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Тестирование: vitest

🌐 **Русский** · [English](overview.en.md)

> Тестирование TypeScript-кода с vitest: тесты и проверки, асинхронный код, моки, типовые тесты `expectTypeOf`, конфигурация и покрытие.

## Коротко

vitest — тестовый фреймворк на основе Vite: запускает `.ts`-файлы без отдельной сборки, поддерживает ESM, моки, таймеры, снимки и тесты типов. Тест — это вызов `it("описание", () => { ... })` с проверками `expect(значение).toBe(ожидаемое)`; `vitest run` выполняет все файлы `*.test.ts` один раз и завершается с кодом 1 при падении. Типы тестовых файлов проверяет `tsc`, а vitest — только выполняет код. Предыдущий модуль — [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md), следующий — [15 · Файлы деклараций](../15-declaration-files/overview.ru.md).

## Ключевые идеи

- Файлы `*.test.ts` (и `*.spec.ts`) находятся автоматически; `vitest run` — один прогон, `vitest` — режим наблюдения.
- Структура: `describe` группирует, `it`/`test` — отдельный тест, `beforeEach`/`afterEach` — подготовка и очистка.
- Проверки: `expect(x).toBe(y)` (идентичность), `toEqual` (структура), `toThrow`, `resolves`/`rejects`.
- Моки: `vi.fn()`, `vi.spyOn`, `vi.mock`, подмена времени `vi.useFakeTimers()`.
- Тесты типов: файлы `*.test-d.ts` и `expectTypeOf` с флагом `--typecheck`.
- Покрытие требует отдельного пакета `@vitest/coverage-v8`.
- Глобалы `test`, `expect` доступны при `globals: true`, а для типов нужен `types: ["vitest/globals"]`.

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

  it("throws on zero", () => {
    expect(() => div(1, 0)).toThrow("division by zero");
    expect(() => div(1, 0)).toThrow(RangeError);
  });

  it.each([[1, 1, 2], [2, 3, 5]])("add(%i, %i) = %i", (a, b, r) => {
    expect(add(a, b)).toBe(r);
  });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > throws on zero
 ✓ calc.test.ts > calc > add(1, 1) = 2
 ✓ calc.test.ts > calc > add(2, 3) = 5

 Test Files  1 passed (1)
      Tests  4 passed (4)
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Модульные тесты ESM/TypeScript-проекта | vitest |
| Проверка выведенных типов | `expectTypeOf` и `--typecheck` |
| Подмена зависимости | `vi.fn`, `vi.mock` |
| Тест, зависящий от времени | `vi.useFakeTimers()` |
| Встроенный раннер Node.js без зависимостей | `node:test` (см. [JavaScript](../../../javascript/overview.ru.md)) |

- ❌ Не тестируйте реализацию моков: проверяйте поведение.
- ❌ Не оставляйте тесты, зависящие от порядка: каждый должен быть независимым.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `describe`/`it`/`expect`, асинхронные тесты, хуки, фильтры запуска |
| [2. Продвинутая теория](advanced.ru.md) | моки и таймеры, `vi.mock`, конфигурация, фикстуры, снимки, тесты типов, покрытие |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 14-testing-vitest level 5` |
| 6. Тесты | пока не создан — `/learn typescript 14-testing-vitest level 6` |

## Связанные материалы

- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- vitest
- [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md)
- [15 · Файлы деклараций](../15-declaration-files/overview.ru.md)
- [vitest (библиотека)](../../libraries/vitest/overview.ru.md) — справка по запуску, конфигурации и проектам
