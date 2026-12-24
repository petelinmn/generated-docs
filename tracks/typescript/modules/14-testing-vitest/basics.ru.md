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
updated: 2026-12-24
---

# Тестирование: vitest: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запущены на vitest 5.1.2 и Node.js 24.15; типы тестовых файлов проверены `tsc --strict` (TypeScript 7.0.2). Время выполнения из вывода убрано.

## О чём этот модуль

Тест — программа, которая вызывает код и сравнивает результат с ожидаемым. Без тестов каждое изменение проверяют вручную, а ошибки находит пользователь. Модуль показывает Vitest: тестовый раннер для TypeScript, который запускает `.ts`-файлы без отдельной сборки. Сквозной пример — расчёт корзины заказа: суммы, скидка, ошибка при неверном количестве и асинхронная загрузка цены. Тестирование в JavaScript с встроенным `node:test` разобрано в [модуле 15](../../../javascript/modules/15-testing/basics.ru.md); здесь используются типы ([модуль 02](../02-basic-types/basics.ru.md)), функции ([модуль 04](../04-functions/basics.ru.md)), асинхронность ([модуль 12](../12-async-types/basics.ru.md)) и ошибки ([модуль 13](../13-errors-and-validation/basics.ru.md)).

К концу модуля читатель умеет:

- написать тест с `describe`, `it`, `expect` и запустить `vitest run`;
- читать вывод падающего теста: ожидаемое, полученное, место в коде;
- проверять исключения и промисы через `toThrow`, `resolves`, `rejects`;
- готовить состояние в `beforeEach` и заменять зависимость функцией `vi.fn`;
- запускать часть тестов и отличать `toBe` от `toEqual`.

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

## Аналогия: контрольная работа с ключом ответов

Тест — контрольная с ключом: условие (вызов функции), правильный ответ (`expect(...).toBe(...)`) и автоматическая проверка. Группа `describe` — раздел работы, `it` — одно задание. `beforeEach` — чистый лист перед каждым заданием, чтобы ответы не зависели друг от друга. Мок `vi.fn` — подставной ассистент: вместо настоящего сервиса отвечает заранее известное и записывает, о чём его спрашивали.

```mermaid
flowchart LR
    C[cart.ts] --> T[cart.test.ts]
    T --> R[vitest run]
    R -->|all expect pass| OK[exit code 0]
    R -->|a mismatch| F[expected vs received + code frame, exit code 1]
```

## Сценарий: тесты корзины заказа

В `cart.ts` три функции: `lineTotal` бросает `RangeError` при количестве меньше единицы, `cartTotal` суммирует строки и применяет скидку, `loadPrice` получает цену через переданную функцию. В `cart.test.ts` для них написаны девять проверок. Тип тестового файла проверяет тот же `tsc`: в `tsconfig` включён `allowImportingTsExtensions`, поэтому путь записан как `./cart.ts` ([модуль 08](../08-modules-and-tsconfig/basics.ru.md)).

```ts
// cart.ts
export interface CartLine {
  sku: string;
  qty: number;
  priceCents: number;
}

export function lineTotal(line: CartLine): number {
  if (line.qty < 1) throw new RangeError("qty must be positive");
  return line.qty * line.priceCents;
}

export function cartTotal(lines: CartLine[], discountPercent = 0): number {
  const sum = lines.reduce((acc, l) => acc + lineTotal(l), 0);
  return Math.round(sum * (100 - discountPercent) / 100);
}

export async function loadPrice(sku: string, fetchPrice: (sku: string) => Promise<number | undefined>): Promise<number> {
  const price = await fetchPrice(sku);
  if (price === undefined) throw new Error(`unknown sku ${sku}`);
  return price;
}

// cart.test.ts
import { beforeEach, describe, expect, it, vi } from "vitest";
import { cartTotal, lineTotal, loadPrice, type CartLine } from "./cart.ts";

describe("cartTotal", () => {
  let lines: CartLine[];

  beforeEach(() => {
    lines = [
      { sku: "M-1", qty: 2, priceCents: 1200 },
      { sku: "T-2", qty: 1, priceCents: 450 },
    ];
  });

  it("sums all lines", () => {
    expect(cartTotal(lines)).toBe(2850);
  });

  it("applies a discount and rounds to cents", () => {
    expect(cartTotal(lines, 10)).toBe(2565);
  });

  it.each([
    [0, 2850],
    [50, 1425],
    [100, 0],
  ])("discount %i percent gives %i", (percent, expected) => {
    expect(cartTotal(lines, percent)).toBe(expected);
  });

  it("does not mutate the cart", () => {
    const before = structuredClone(lines);
    cartTotal(lines, 20);
    expect(lines).toEqual(before);
  });
});

describe("lineTotal", () => {
  it("rejects a non-positive quantity", () => {
    expect(() => lineTotal({ sku: "x", qty: 0, priceCents: 1 })).toThrow(RangeError);
    expect(() => lineTotal({ sku: "x", qty: 0, priceCents: 1 })).toThrow("qty must be positive");
  });
});

describe("loadPrice", () => {
  it("returns the fetched price and calls the fetcher once", async () => {
    const fetchPrice = vi.fn(async (_sku: string) => 1200);
    await expect(loadPrice("M-1", fetchPrice)).resolves.toBe(1200);
    expect(fetchPrice).toHaveBeenCalledTimes(1);
    expect(fetchPrice).toHaveBeenCalledWith("M-1");
  });

  it("rejects for an unknown sku", async () => {
    await expect(loadPrice("zzz", async () => undefined)).rejects.toThrow("unknown sku zzz");
  });
});
```

```text
$ npx tsc -p .            # types of the code and of the tests: no output
$ npx vitest run --reporter=verbose
 RUN  v5.1.2

 ✓ cart.test.ts > cartTotal > sums all lines
 ✓ cart.test.ts > cartTotal > applies a discount and rounds to cents
 ✓ cart.test.ts > cartTotal > discount 0 percent gives 2850
 ✓ cart.test.ts > cartTotal > discount 50 percent gives 1425
 ✓ cart.test.ts > cartTotal > discount 100 percent gives 0
 ✓ cart.test.ts > cartTotal > does not mutate the cart
 ✓ cart.test.ts > lineTotal > rejects a non-positive quantity
 ✓ cart.test.ts > loadPrice > returns the fetched price and calls the fetcher once
 ✓ cart.test.ts > loadPrice > rejects for an unknown sku

 Test Files  1 passed (1)
      Tests  9 passed (9)

# with the expectation changed to toBe(2570):
 FAIL  cart.test.ts > cartTotal > applies a discount and rounds to cents
AssertionError: expected 2565 to be 2570 // Object.is equality

- Expected
+ Received

- 2570
+ 2565

 ❯ cart.test.ts:19:34
     19|     expect(cartTotal(lines, 10)).toBe(2570);
       |                                  ^

 Test Files  1 failed (1)
      Tests  1 failed | 8 passed (9)
```

### Разбор

- `describe("cartTotal", ...)` объединяет тесты в группу, а `beforeEach` заново создаёт `lines` перед каждым тестом: поэтому тест «does not mutate the cart», который проверяет неизменность корзины, не мешает остальным. Если бы массив был общим и один тест его менял, порядок тестов влиял бы на результат — частая причина «плавающих» тестов.
- `it.each([...])("discount %i percent gives %i", ...)` порождает по тесту на каждую строку таблицы — три строки в выводе с подставленными числами. Спецификаторы `%i` подставляют значения по порядку; символ процента напрямую после `%i` лучше не писать (в этой версии `%%` не пропускает значение, и подстановка сдвигается), поэтому слово `percent`.
- `toBe` сравнивает как `Object.is` (одинаковые примитивы или один и тот же объект), `toEqual` — глубоко, по содержимому. Тест неизменности использует `toEqual(before)`, где `before` — копия `structuredClone`. Для чисел с плавающей точкой вместо `toBe(0.3)` берут `toBeCloseTo(0.3)`: `0.1 + 0.2` равно `0.30000000000000004`.
- Исключения проверяются обёрткой в функцию: `expect(() => lineTotal(...)).toThrow(RangeError)`. Без функции исключение вылетело бы раньше, чем `expect` его увидит. Для промисов используется `await expect(promise).resolves...` / `.rejects...`; `await` обязателен — без него Vitest сообщает `Promise returned by expect(actual).resolves.toBe(expected) was not awaited`.
- `vi.fn(async (_sku) => 1200)` создаёт шпиона: он возвращает заданное значение и помнит вызовы, поэтому `toHaveBeenCalledTimes(1)` и `toHaveBeenCalledWith("M-1")` проверяют, как код обращался к зависимости, без сети и базы. Блок «with the expectation changed to toBe(2570)» в выводе показывает, как выглядит падение: ожидаемое и полученное значение, фрагмент кода с указателем и код выхода 1.

## Когда что использовать

| Нужно | Инструмент | Заметка |
|---|---|---|
| сравнить примитив или ссылку | `toBe` | `Object.is` |
| сравнить содержимое объектов | `toEqual`, `toStrictEqual` | глубоко |
| числа с плавающей точкой | `toBeCloseTo` | допуск по умолчанию 2 знака |
| исключение | `expect(() => f()).toThrow(...)` | функция-обёртка обязательна |
| промис | `await expect(p).resolves/rejects` | без `await` тест ненадёжен |
| таблица случаев | `it.each` | один тест на строку |
| чистое состояние | `beforeEach` | тесты независимы |
| подмена зависимости | `vi.fn` | шпион и заглушка |
| часть тестов | `-t "имя"`, `it.only`, `it.skip` | не оставлять `.only` в коммите |

Сравнение: Vitest совместим по API с Jest и использует конфигурацию Vite, поэтому TypeScript, ESM и `import` работают без Babel; Jest требует отдельной настройки трансформации. Встроенный `node:test` ([JavaScript: тестирование](../../../javascript/modules/15-testing/basics.ru.md)) не требует зависимостей, но слабее в моках и в выводе различий. В Python аналог — pytest ([Python: pytest](../../../python/modules/12-testing-pytest/basics.ru.md)), в C# — xUnit. Подробнее о библиотеке — в материале [vitest](../../libraries/vitest/overview.ru.md).

## Попробуйте сами

1. Напишите `expect({ a: 1 }).toBe({ a: 1 })` и `expect({ a: 1 }).toEqual({ a: 1 })`. Какой пройдёт?
2. Проверьте `expect(0.1 + 0.2).toBe(0.3)` и `.toBeCloseTo(0.3)`.
3. Уберите `await` перед `expect(...).resolves.toBe(2)` для промиса `Promise.resolve(1)`. Что сообщит Vitest?

<details>
<summary>Ответы</summary>

1. Пройдёт только `toEqual`. `toBe` падает: `expected { a: 1 } to be { a: 1 } // Object.is equality` и подсказка заменить на `toStrictEqual`: это два разных объекта.
2. `toBe(0.3)` падает: `expected 0.30000000000000004 to be 0.3`; `toBeCloseTo(0.3)` проходит.
3. Тест падает с сообщением `Promise returned by expect(actual).resolves.toBe(expected) was not awaited` (и ошибкой `expected 1 to be 2`): утверждение асинхронное и должно быть дождано.

</details>

## Итоги

- Тест состоит из вызова и `expect`; Vitest запускает `.ts` без сборки командой `vitest run`.
- Падение показывает ожидаемое, полученное и место в коде, процесс завершается с кодом 1.
- Исключения проверяют обёрткой, промисы — через `await expect(...).resolves/rejects`.
- `beforeEach` делает тесты независимыми; `it.each` описывает таблицу случаев; `vi.fn` подменяет зависимость.
- Типы тестов проверяет тот же `tsc`.

**Дальше:** тесты и код лежат в одной папке, а настоящий проект — это сотни файлов и описания типов для библиотек без типов. Как подключать чужой JavaScript к типам — в модуле [«Файлы объявлений»](../15-declaration-files/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [13 · Ошибки и валидация данных](../13-errors-and-validation/overview.ru.md)
- [vitest](../../libraries/vitest/overview.ru.md)

## Источники

- [Vitest: Getting Started](https://vitest.dev/guide/)
- [Vitest: API Reference](https://vitest.dev/api/)
- [Vitest: Command Line Interface](https://vitest.dev/guide/cli.html)
