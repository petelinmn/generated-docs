---
title: "Тестирование: vitest: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Тестирование: vitest: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на vitest 5.1.2 и Node.js 24.15; типы тестовых файлов проверены `tsc --strict` (TypeScript 7.0.2). Время выполнения из вывода убрано.

## Первый тест

Тест импортирует проверяемый код с расширением `.js` (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)). Режим `--reporter=verbose` печатает каждый тест отдельной строкой; `it.each` создаёт тест для каждого набора данных:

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

## Падающий тест

При расхождении vitest показывает ожидаемое и полученное значения и место в коде, а процесс завершается с кодом 1:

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
import { expect, it } from "vitest";
import { add } from "./calc.js";

it("adds", () => {
  expect(add(1, 2)).toBe(4);
});
```

```console
$ npx vitest run
 RUN  v5.1.2 .

 ❯ calc.test.ts (1 test | 1 failed)
   × adds

 Test Files  1 failed (1)
      Tests  1 failed (1)


⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  calc.test.ts > adds
AssertionError: expected 3 to be 4 // Object.is equality

- Expected
+ Received

- 4
+ 3

 ❯ calc.test.ts:5:21
      3|
      4| it("adds", () => {
      5|   expect(add(1, 2)).toBe(4);
       |                     ^
      6| });
      7|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Асинхронные тесты

Тест может быть `async`; `resolves` и `rejects` проверяют результат промиса:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

const get = async (ok: boolean) => {
  if (!ok) throw new Error("boom");
  return 1;
};

it("resolves", async () => {
  await expect(get(true)).resolves.toBe(1);
});

it("rejects", async () => {
  await expect(get(false)).rejects.toThrow("boom");
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > resolves
 ✓ t.test.ts > rejects

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Подготовка и очистка

`beforeEach` и `afterEach` выполняются вокруг каждого теста, поэтому тесты не должны зависеть друг от друга через общее состояние:

`t.test.ts`:

```ts
import { afterEach, beforeEach, describe, expect, it } from "vitest";

describe("hooks", () => {
  const log: string[] = [];
  beforeEach(() => { log.push("before"); });
  afterEach(() => { log.push("after"); });

  it("a", () => { expect(log).toEqual(["before"]); });
  it("b", () => { expect(log).toEqual(["before", "after", "before"]); });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > hooks > a
 ✓ t.test.ts > hooks > b

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Ограничение запуска

Флаг `-t` запускает только тесты, имя которых подходит под шаблон; остальные помечаются как пропущенные:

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
import { expect, it } from "vitest";
import { add, div } from "./calc.js";

it("adds", () => { expect(add(1, 2)).toBe(3); });
it("divides", () => { expect(div(4, 2)).toBe(2); });
```

```console
$ npx vitest run --reporter=verbose -t adds
 RUN  v5.1.2 .

 ✓ calc.test.ts > adds
 ↓ calc.test.ts > divides

 Test Files  1 passed (1)
      Tests  1 passed | 1 skipped (2)
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)
- [vitest](../../libraries/vitest/overview.ru.md)

## Источники

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Command Line Interface](https://vitest.dev/guide/cli.html)
