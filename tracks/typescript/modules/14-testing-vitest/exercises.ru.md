---
title: "Упражнения: тестирование: vitest"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Упражнения: тестирование: vitest

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Первый тест

**Задача:** напишите функцию `add` и тест, проверяющий `add(1, 2)`.

**Ожидаемый результат:** тест проходит.

<details><summary>Подсказка</summary>

`expect(add(1, 2)).toBe(3)`.

</details>

<details><summary>Решение</summary>

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

```ts
import { expect, it } from "vitest";
import { add } from "./calc.js";

it("adds", () => {
  expect(add(1, 2)).toBe(3);
});
```

</details>

## 2. 🟡 Исключение

**Задача:** проверьте, что `div(1, 0)` бросает `RangeError` с сообщением `division by zero`.

**Ожидаемый результат:** тест проходит.

<details><summary>Подсказка</summary>

оберните вызов в функцию.

</details>

<details><summary>Решение</summary>

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
```

```ts
import { expect, it } from "vitest";
import { div } from "./calc.js";

it("throws", () => {
  expect(() => div(1, 0)).toThrow(RangeError);
  expect(() => div(1, 0)).toThrow("division by zero");
});
```

</details>

## 3. 🔴 Моки и время

**Задача:** проверьте с помощью фальшивых таймеров, что функция, поставленная в `setTimeout(fn, 1000)`, не вызывается через 999 мс и вызывается через 1000 мс.

**Ожидаемый результат:** тест проходит.

<details><summary>Подсказка</summary>

`vi.useFakeTimers()`, `vi.advanceTimersByTime()`.

</details>

<details><summary>Решение</summary>

```ts
import { expect, it, vi } from "vitest";

it("fires after one second", () => {
  vi.useFakeTimers();
  const fn = vi.fn();
  setTimeout(fn, 1000);
  vi.advanceTimersByTime(999);
  expect(fn).not.toHaveBeenCalled();
  vi.advanceTimersByTime(1);
  expect(fn).toHaveBeenCalledOnce();
  vi.useRealTimers();
});
```

</details>
