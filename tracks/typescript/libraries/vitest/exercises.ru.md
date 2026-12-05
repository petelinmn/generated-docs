---
title: "Упражнения: vitest"
lang: ru
track: typescript
kind: library
doc: exercises
slug: vitest
part: 2
tags: [vitest,testing,test-runner,mocks,typescript]
versions: "vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: vitest

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Запустить и отфильтровать

**Задача:** запустите все тесты, затем только файлы с `calc` в пути.

**Ожидаемый результат:** во втором прогоне один файл.

<details><summary>Подсказка</summary>

`vitest run calc`.

</details>

<details><summary>Решение</summary>

```console
$ npx vitest run calc --reporter=verbose
 RUN  v5.1.2 .

 ✓ calc.test.ts > calc > adds
 ✓ calc.test.ts > calc > divides

 Test Files  1 passed (1)
      Tests  2 passed (2)
```

</details>

## 2. 🟡 Свой матчер

**Задача:** добавьте матчер `toBeEven` с типами.

**Ожидаемый результат:** тест проходит и компилируется без ошибок `tsc`.

<details><summary>Подсказка</summary>

`expect.extend` и `declare module "vitest"`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🔴 Два проекта

**Задача:** разделите тесты на `unit` и `slow` и запустите только `unit`.

**Ожидаемый результат:** в выводе только проект `unit`.

<details><summary>Подсказка</summary>

`test.projects` и `--project unit`.

</details>

<details><summary>Решение</summary>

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

```console
$ npx vitest run --project unit --reporter=verbose
 RUN  v5.1.2 .

 ✓ |unit| unit/a.test.ts > unit test

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

</details>
