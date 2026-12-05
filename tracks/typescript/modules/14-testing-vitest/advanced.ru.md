---
title: "Тестирование: vitest: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 14-testing-vitest
part: 2
tags: [typescript,vitest,testing,mocking,coverage,type-testing,expect-type-of]
versions: "TypeScript 7.0.2, Node.js 24.15, vitest 5.1.2"
status: draft
updated: 2026-12-04
---

# Тестирование: vitest: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: vitest 5.1.2, TypeScript 7.0.2, Node.js 24.15.

## Моки, шпионы и таймеры

`vi.fn()` создаёт функцию-заглушку, которая запоминает вызовы; `vi.spyOn` оборачивает существующий метод; `vi.useFakeTimers()` подменяет таймеры, и время двигают вручную:

`t.test.ts`:

```ts
import { expect, it, vi } from "vitest";

interface Clock { now(): number }
const greeting = (c: Clock) => (c.now() < 12 ? "morning" : "day");

it("uses a mocked clock", () => {
  const now = vi.fn<() => number>().mockReturnValueOnce(9).mockReturnValueOnce(15);
  expect(greeting({ now })).toBe("morning");
  expect(greeting({ now })).toBe("day");
  expect(now).toHaveBeenCalledTimes(2);
});

it("fake timers", () => {
  vi.useFakeTimers();
  const fn = vi.fn();
  setTimeout(fn, 1000);
  vi.advanceTimersByTime(999);
  expect(fn).not.toHaveBeenCalled();
  vi.advanceTimersByTime(1);
  expect(fn).toHaveBeenCalledOnce();
  vi.useRealTimers();
});

it("spy", () => {
  const spy = vi.spyOn(Math, "random").mockReturnValue(0.5);
  expect(Math.random()).toBe(0.5);
  spy.mockRestore();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > uses a mocked clock
 ✓ t.test.ts > fake timers
 ✓ t.test.ts > spy

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

## Подмена модуля

`vi.mock(путь, фабрика)` заменяет модуль целиком. Вызов поднимается наверх файла, поэтому действует и на импорты, записанные выше; `vi.mocked(fn)` возвращает типизированный мок:

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;
```

`use.ts`:

```ts
import { add } from "./calc.js";
export const triple = (x: number): number => add(x, add(x, x));
```

`t.test.ts`:

```ts
import { expect, it, vi } from "vitest";
import { add } from "./calc.js";
import { triple } from "./use.js";

vi.mock("./calc.js", () => ({ add: vi.fn(() => 100) }));

it("uses the mocked module", () => {
  expect(triple(1)).toBe(100);
  expect(vi.mocked(add)).toHaveBeenCalledTimes(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > uses the mocked module

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Сравнение: toEqual и toStrictEqual

`toEqual` игнорирует свойства со значением `undefined`, `toStrictEqual` — нет:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it("toEqual ignores undefined properties", () => {
  expect({ a: 1, b: undefined }).toEqual({ a: 1 });
});

it("toStrictEqual does not", () => {
  expect({ a: 1, b: undefined }).toStrictEqual({ a: 1 });
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > toEqual ignores undefined properties
 × t.test.ts > toStrictEqual does not
   → expected { a: 1, b: undefined } to strictly equal { a: 1 }

 Test Files  1 failed (1)
      Tests  1 failed | 1 passed (2)


⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  t.test.ts > toStrictEqual does not
AssertionError: expected { a: 1, b: undefined } to strictly equal { a: 1 }

- Expected
+ Received

  {
    "a": 1,
+   "b": undefined,
  }

 ❯ t.test.ts:8:34
      6|
      7| it("toStrictEqual does not", () => {
      8|   expect({ a: 1, b: undefined }).toStrictEqual({ a: 1 });
       |                                  ^
      9| });
     10|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Конфигурация и глобалы

Файл `vitest.config.ts` задаёт, какие файлы считать тестами и в какой среде их запускать. При `globals: true` `test` и `expect` доступны без импорта:

`vitest.config.ts`:

```ts
import { defineConfig } from "vitest/config";

export default defineConfig({
  test: { include: ["tests/**/*.test.ts"], environment: "node", globals: true },
});
```

`tests/a.test.ts`:

```ts
test("globals", () => {
  expect(1 + 1).toBe(2);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ tests/a.test.ts > globals

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

Для компилятора глобалы нужно объявить через `types`; иначе `tsc` не найдёт имена:

```ts
test("globals", () => { expect(1).toBe(1); });
```

```text
a.test.ts(1,1): error TS2593: Cannot find name 'test'. Do you need to install type definitions for a test runner? Try `npm i --save-dev @types/jest` or `npm i --save-dev @types/mocha` and then add 'jest' or 'mocha' to the types field in your tsconfig.
a.test.ts(1,25): error TS2304: Cannot find name 'expect'.
```

Подключение типов vitest:

```ts
test("globals", () => { expect(1).toBe(1); });
```

## Пропуск, todo и ожидаемое падение

`it.skip` пропускает тест, `it.todo` отмечает ещё не написанный, `it.fails` ожидает падения и считается успешным, пока тест падает:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it.skip("skipped", () => {});
it.todo("later");
it("runs", () => { expect(1).toBe(1); });
it.fails("known bug", () => { expect(1).toBe(2); });
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ↓ t.test.ts > skipped
 □ t.test.ts > later
 ✓ t.test.ts > runs
 ✓ t.test.ts > known bug

 Test Files  1 passed (1)
      Tests  1 passed | 1 expected fail | 1 skipped | 1 todo (4)
```

## Параллельные тесты

Внутри файла тесты идут по очереди; `it.concurrent` запускает их одновременно, поэтому порядок завершения определяют задержки:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

const sleep = (ms: number) => new Promise((r) => setTimeout(r, ms));
const order: string[] = [];

it.concurrent("slow", async () => { await sleep(30); order.push("slow"); });
it.concurrent("fast", async () => { await sleep(1); order.push("fast"); });
it("order", async () => {
  await sleep(60);
  expect(order).toEqual(["fast", "slow"]);
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > fast
 ✓ t.test.ts > slow
 ✓ t.test.ts > order

 Test Files  1 passed (1)
      Tests  3 passed (3)
```

## Фикстуры

`test.extend` добавляет значения, которые vitest создаёт для каждого теста:

`t.test.ts`:

```ts
import { expect, test as base } from "vitest";

const test = base.extend<{ user: { name: string } }>({
  user: async ({}, use) => {
    await use({ name: "Ann" });
  },
});

test("fixture", ({ user }) => {
  expect(user.name).toBe("Ann");
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > fixture

 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Снимки

`toMatchInlineSnapshot()` без аргумента записывает полученное значение прямо в тестовый файл при первом запуске:

`t.test.ts`:

```ts
import { expect, it } from "vitest";

it("inline snapshot", () => {
  expect({ a: 1, b: [1, 2] }).toMatchInlineSnapshot();
});
```

```console
$ npx vitest run --reporter=verbose
 RUN  v5.1.2 .

 ✓ t.test.ts > inline snapshot

  Snapshots  1 written
 Test Files  1 passed (1)
      Tests  1 passed (1)
```

## Тесты типов

Файлы `*.test-d.ts` проверяются компилятором, а не выполняются. Режим `--typecheck.only` запускает только их и требует `tsconfig.json`:

`tsconfig.json`:

```json
{"compilerOptions":{"target":"es2023","module":"nodenext","strict":true,"noEmit":true,"skipLibCheck":true,"types":[]},"include":["*.ts"]}
```

`t.test-d.ts`:

```ts
import { expectTypeOf, test } from "vitest";

test("types", () => {
  expectTypeOf<number>().toBeNumber();
  expectTypeOf((a: string) => a.length).returns.toEqualTypeOf<number>();
});
```

```console
$ npx vitest run --typecheck.only
 RUN  v5.1.2 .


 Test Files  1 passed (1)
      Tests  1 passed (1)
Type Errors  no errors

Testing types with tsc and vue-tsc is an experimental feature.
Breaking changes might not follow SemVer, please pin Vitest's version when using it.
```

При несоответствии типа тест падает с ошибкой компилятора:

```console
$ npx vitest run --typecheck.only
 RUN  v5.1.2 .

 ❯  TS  t.test-d.ts (1 test | 1 failed)
   × types

 Test Files  1 failed (1)
      Tests  1 failed (1)
Type Errors  no errors

Testing types with tsc and vue-tsc is an experimental feature.
Breaking changes might not follow SemVer, please pin Vitest's version when using it.

⎯⎯⎯⎯⎯⎯⎯ Failed Tests 1 ⎯⎯⎯⎯⎯⎯⎯

 FAIL  t.test-d.ts:3 > types
TypeCheckError: This expression is not callable. Type 'ExpectString<number>' has no call signatures.
 ❯ t.test-d.ts:4:26
      2|
      3| test("types", () => {
      4|   expectTypeOf<number>().toBeString();
       |                          ^
      5| });
      6|

⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯⎯[1/1]⎯
```

## Покрытие

Для покрытия кода нужен отдельный пакет `@vitest/coverage-v8`. Отчёт показывает долю проверенных операторов, ветвей и функций (функция `unused` не вызвана, ветка `b === 0` не пройдена):

`calc.ts`:

```ts
export const add = (a: number, b: number): number => a + b;

export function div(a: number, b: number): number {
  if (b === 0) throw new RangeError("division by zero");
  return a / b;
}
export const unused = (): string => "never called";
```

`calc.test.ts`:

```ts
import { expect, it } from "vitest";
import { add, div } from "./calc.js";

it("adds", () => { expect(add(1, 2)).toBe(3); });
it("divides", () => { expect(div(4, 2)).toBe(2); });
```

```console
$ npx vitest run --coverage.enabled --coverage.provider=v8 --coverage.include=calc.ts --coverage.reporter=text
 RUN  v5.1.2 .
      Coverage enabled with v8


 Test Files  1 passed (1)
      Tests  2 passed (2)

 % Coverage report from v8
----------|---------|----------|---------|---------|-------------------
File      | % Stmts | % Branch | % Funcs | % Lines | Uncovered Line #s 
----------|---------|----------|---------|---------|-------------------
All files |   71.42 |       50 |   66.66 |     100 |                   
 calc.ts  |   71.42 |       50 |   66.66 |     100 | 4                 
----------|---------|----------|---------|---------|-------------------

=============================== Coverage summary ===============================
Statements   : 71.42% ( 5/7 )
Branches     : 50% ( 1/2 )
Functions    : 66.66% ( 2/3 )
Lines        : 100% ( 4/4 )
================================================================================
```

## Частые ошибки

- **Глобалы без `types: ["vitest/globals"]`** — `tsc` не находит `test` и `expect`.
- **Общее состояние между тестами** — тесты зависят от порядка.
- **`vi.useFakeTimers()` без `vi.useRealTimers()`** — другие тесты получают подмену.
- **Расширение в импортах** — `./calc` вместо `./calc.js` при `nodenext` (см. [модуль 08](../08-modules-and-tsconfig/overview.ru.md)).
- **Покрытие без пакета** — команда с `--coverage` требует `@vitest/coverage-v8`.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [vitest](../../libraries/vitest/overview.ru.md)
- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)

## Источники

- [Vitest: Mocking](https://vitest.dev/guide/mocking.html)
- [Vitest: Testing Types](https://vitest.dev/guide/testing-types.html)
- [Vitest: Coverage](https://vitest.dev/guide/coverage.html)
- [Vitest: Configuring](https://vitest.dev/config/)
