---
title: "vitest: продвинутая теория"
lang: ru
track: typescript
kind: library
doc: advanced
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# vitest: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Свои матчеры

`expect.extend` регистрирует матчер; чтобы `tsc` знал о нём, интерфейс `Matchers` дополняют в файле `.d.ts`:

`vitest.d.ts`:

```ts
import "vitest";

declare module "vitest" {
  interface Matchers<T = any> {
    toBeEven(): T;
  }
}
```

`even.test.ts`:

```ts
import { expect, it } from "vitest";

expect.extend({
  toBeEven(received: number) {
    return {
      pass: received % 2 === 0,
      message: () => `expected ${received} to be even`,
    };
  },
});

it("custom matcher", () => {
  expect(4).toBeEven();
  expect(3).not.toBeEven();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ even.test.ts > custom matcher

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

Без объявления тип матчера неизвестен и `tsc` сообщает об ошибке:

```ts
import { expect, it } from "vitest";

expect.extend({
  toBeEven(received: number) {
    return { pass: received % 2 === 0, message: () => `expected ${received} to be even` };
  },
});

it("custom matcher", () => {
  expect(4).toBeEven();
});
```

```text
even.test.ts(10,13): error TS2339: Property 'toBeEven' does not exist on type 'Assertion<void, number>'.
```

## Переменные окружения

`vi.stubEnv` подменяет переменную окружения, `vi.unstubAllEnvs` возвращает исходное состояние (здесь — в `afterEach`):

`env.test.ts`:

```ts
import { afterEach, expect, it, vi } from "vitest";

afterEach(() => {
  vi.unstubAllEnvs();
});

it("stubs an env var", () => {
  vi.stubEnv("MODE_X", "test");
  expect(process.env.MODE_X).toBe("test");
});

it("restores it", () => {
  expect(process.env.MODE_X).toBeUndefined();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ env.test.ts > stubs an env var
 ✓ env.test.ts > restores it

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Таблица параметров

`it.each` принимает и таблицу в виде шаблонной строки; `$имя` подставляется в название:

`each.test.ts`:

```ts
import { expect, it } from "vitest";

it.each`
  a    | b    | sum
  ${1} | ${2} | ${3}
  ${2} | ${5} | ${7}
`("$a + $b = $sum", ({ a, b, sum }: { a: number; b: number; sum: number }) => {
  expect(a + b).toBe(sum);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ each.test.ts > 1 + 2 = 3
 ✓ each.test.ts > 2 + 5 = 7

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

## Проекты

Поле `projects` делит запуск на именованные наборы со своей конфигурацией (например, быстрые и медленные тесты, разные окружения):

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: {
    projects: [
      { test: { name: "unit", include: ["unit/**/*.test.ts"] } },
      { test: { name: "slow", include: ["slow/**/*.test.ts"] } },
    ],
  },
});
```

`unit/a.test.ts`:

```ts
import { expect, it } from "vitest";

it("unit test", () => {
  expect(1).toBe(1);
});
```

`slow/b.test.ts`:

```ts
import { expect, it } from "vitest";

it("slow test", () => {
  expect(2).toBe(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ |slow| slow/b.test.ts > slow test
 ✓ |unit| unit/a.test.ts > unit test

 Test Files  2 passed (2)
      Tests  2 passed (2)
```

Опция `--project` запускает один набор:

```console
$ npx vitest run --project unit --reporter=verbose
 RUN  v5.1.2 .

 ✓ |unit| unit/a.test.ts > unit test

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Частые ошибки

- **Ожидание проверки типов:** vitest стирает типы; ошибки типов находит `tsc`.
- **Забытый `afterEach` для моков и окружения:** состояние утекает между тестами.
- **Матчер без объявления типа:** тест запускается, но `tsc` сообщает об ошибке.
- **Слишком широкий `include`:** запускаются файлы, не являющиеся тестами.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [14 · Тестирование: vitest](../../modules/14-testing-vitest/overview.ru.md)

## Источники

- [Vitest: Extending Matchers](https://vitest.dev/guide/extending-matchers.html)
- [Vitest: vi.stubEnv](https://vitest.dev/api/vi.html#vi-stubenv)
- [Vitest: Test Projects](https://vitest.dev/guide/projects.html)
