---
title: "Тестирование: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 15-testing
part: 2
tags: [node-test, assert, describe, hooks, async-test, subtests, skip, todo]
versions: "Node.js 24.15 LTS (node:test, node:assert)"
status: draft
updated: 2026-12-24
---

# Тестирование: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Модули](../09-modules/overview.ru.md), [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md), [14 · Ошибки и отладка](../14-errors-and-debugging/overview.ru.md) · **Время:** ~2.5 ч

## О чём этот модуль

Тест — программа, которая проверяет программу: вызывает код с известными входными данными и сравнивает результат с ожидаемым. Автоматические тесты позволяют менять код без страха, потому что поломка видна сразу. Модуль показывает встроенный раннер `node:test`: тесты и наборы, утверждения, хуки, асинхронные тесты, моки и покрытие. Проверяемый код — класс корзины в духе [модуля 06](../06-classes/basics.ru.md), ошибки которого различаются по типу ([модуль 14](../14-errors-and-debugging/basics.ru.md)), а платёжный сервис подставляется заглушкой, чтобы проверка не ходила в сеть ([модуль 12](../12-promises-and-async-await/basics.ru.md)).

К концу модуля читатель умеет:

- написать тесты с `describe`, `it`, `assert` и запустить их через `node --test`;
- проверять исключения и асинхронный код (`assert.throws`, `assert.rejects`);
- заменять зависимости моками и управлять таймерами;
- читать отчёт, код выхода и покрытие.

Все примеры запускались на Node.js 24.15 в папке с `package.json` (`{"type": "module"}`). Тестируемый код лежит в `lib/math.js`:

```js
export const add = (a, b) => a + b;
export function divide(a, b) { if (b === 0) throw new RangeError('division by zero'); return a / b; }
export async function fetchUser(id, client) { const r = await client.get(`/users/${id}`); if (!r.ok) throw new Error('not ok'); return r.json(); }
export function untested(x) { return x > 0 ? 'pos' : 'neg'; }
```

## Зачем это нужно

Тесты фиксируют ожидаемое поведение и ловят регрессии при изменениях. Встроенный раннер Node.js позволяет начать без установки пакетов.

## Первый тест

Файл `test/basic.test.js`:

```js
import { test, describe, it } from 'node:test';
import assert from 'node:assert/strict';
import { add, divide } from '../lib/math.js';

test('add works', () => { assert.equal(add(1, 2), 3); });

describe('divide', () => {
  it('divides', () => { assert.equal(divide(6, 3), 2); });
  it('throws on zero', () => { assert.throws(() => divide(1, 0), { name: 'RangeError', message: 'division by zero' }); });
  it('deep equality', () => { assert.deepEqual({ a: [1, 2] }, { a: [1, 2] }); });
  it.skip('skipped one', () => { assert.fail('never runs'); });
  it.todo('todo one');
});
```

Запуск: `node --test`.

```text
✔ add works (0.616ms)
▶ divide
  ✔ divides (0.1988ms)
  ✔ throws on zero (0.6042ms)
  ✔ deep equality (0.4495ms)
  ﹣ skipped one (0.0885ms) # SKIP
  ✔ todo one (0.0621ms) # TODO
✔ divide (1.7438ms)
```

- `test(name, fn)` объявляет тест. Тест **проходит**, если функция завершилась без исключения, и **падает**, если она бросила ошибку.
- `describe(name, fn)` группирует тесты в набор, `it` — синоним `test` внутри набора.
- `it.skip(…)` пропускает тест (`# SKIP`), `it.todo(…)` помечает планируемый (`# TODO`, не считается падением).
- Времена выполнения будут другими.

## Утверждения (assert)

Модуль `node:assert` бросает `AssertionError`, если условие не выполнено. Импортируйте **строгий** режим — `node:assert/strict`:

| Утверждение | Проверяет |
|---|---|
| `assert.ok(x)` | значение истинно |
| `assert.equal(a, b)` | строгое равенство по `Object.is` (в опыте `assert.strictEqual(NaN, NaN)` проходит) |
| `assert.notEqual(a, b)` | строгое неравенство |
| `assert.deepEqual(a, b)` | глубокое строгое равенство объектов, массивов, `Map`, `Set` |
| `assert.throws(fn, expected)` | `fn` бросает ошибку, подходящую под `expected` (класс, объект, регулярное выражение) |
| `assert.rejects(promise, expected)` | промис отклоняется |
| `assert.match(str, re)` | строка соответствует регулярному выражению |
| `assert.fail(msg)` | безусловное падение |

В обычном `node:assert` без `/strict` `equal` и `deepEqual` сравнивают нестрого (`'1'` равно `1`): ошибки проскальзывают, поэтому используйте строгий режим ([экспертная теория](expert.ru.md#справочник)).

При падении раннер показывает разницу:

```text
✖ fails with diff
  AssertionError [ERR_ASSERTION]: Expected values to be strictly deep-equal:
  + actual - expected

    {
      a: 1,
      b: [
        1,
  +     2
  -     3
      ]
    }
```

## Хуки

Хуки готовят окружение и убирают за собой:

```js
import { describe, it, before, after, beforeEach, afterEach } from 'node:test';
describe('hooks', () => {
  const order = [];
  before(() => order.push('before'));
  after(() => { order.push('after'); console.log('# hooks order:', order.join(',')); });
  beforeEach(() => order.push('beforeEach'));
  afterEach(() => order.push('afterEach'));
  it('first', () => order.push('first'));
  it('second', () => order.push('second'));
});
```

```text
# hooks order: before,beforeEach,first,afterEach,beforeEach,second,afterEach,after
```

`before` и `after` выполняются один раз на набор, `beforeEach` и `afterEach` — вокруг каждого теста.

## Асинхронные тесты и подзадачи

```js
import { test } from 'node:test';
import assert from 'node:assert/strict';
test('async and rejects', async () => {
  await assert.rejects(Promise.reject(new TypeError('bad')), TypeError);
  assert.equal(await Promise.resolve(5), 5);
});
test('subtests', async (t) => {
  await t.test('child 1', () => assert.ok(true));
  await t.test('child 2', () => assert.ok(true));
});
```

```text
✔ async and rejects (0.2662ms)
▶ subtests
  ✔ child 1 (0.1486ms)
  ✔ child 2 (0.0661ms)
✔ subtests (0.5283ms)
```

- Асинхронный тест — функция `async`; раннер дожидается промиса. **Не забывайте `await`** перед `assert.rejects`: иначе тест закончится раньше проверки.
- Подзадачи создают через `t.test(...)` с `await`.

## Код возврата

`node --test` завершается с кодом `0`, если все тесты прошли, и `1`, если хоть один упал (в опыте). Поэтому эту команду ставят в CI и в `npm test`:

```json
{ "scripts": { "test": "node --test" } }
```

## Аналогия: контрольный лист перед вылетом

Тесты — контрольный лист пилота: перед каждым вылетом (изменением кода) проходят одни и те же пункты, и если один не выполнен, самолёт не взлетает (код выхода 1, сборка падает). Мок — тренажёр вместо настоящего самолёта: ведёт себя как нужная часть системы и записывает, что с ним делали. Покрытие показывает, какие пункты листа вообще никогда не проверялись.

```mermaid
flowchart LR
    T["test('sums the lines')"] --> A["arrange: new Cart(prices)"]
    A --> B["act: add('mug').add('tea', 2)"]
    B --> C["assert: total equals 2100"]
    C -->|"passes"| P["exit 0"]
    C -->|"AssertionError"| F["exit 1"]
```

## Сценарий: тесты корзины и оформления заказа

Класс `Cart` считает сумму заказа, функция `checkout` списывает её через платёжный сервис. Тесты проверяют сумму, ошибки на неверном вводе, оформление с подставным сервисом, пустую корзину, сбой платежа и таймеры. Файлы `cart.js` и `test/cart.test.js` (раннер находит `*.test.js` в `test/` сам), `package.json` с `"type": "module"` и скриптом `"test": "node --test"`. Затем намеренно вносится дефект, и запускается проверка покрытия:

```js
// cart.js
export class Cart {
  #lines = [];
  constructor(prices) { this.prices = prices; } // prices: { sku: cents }
  add(sku, qty = 1) {
    if (!(sku in this.prices)) throw new RangeError(`unknown sku: ${sku}`);
    if (!Number.isInteger(qty) || qty < 1) throw new TypeError('qty must be a positive integer');
    this.#lines.push({ sku, qty });
    return this;
  }
  get total() { return this.#lines.reduce((sum, l) => sum + this.prices[l.sku] * l.qty, 0); }
  get size() { return this.#lines.length; }
}

export async function checkout(cart, payments) {
  if (cart.size === 0) throw new Error('empty cart');
  const receipt = await payments.charge(cart.total);
  return { ok: true, receipt, total: cart.total };
}

// test/cart.test.js
import { describe, it, beforeEach, mock } from 'node:test';
import assert from 'node:assert/strict';
import { Cart, checkout } from '../cart.js';

const prices = { mug: 1200, tea: 450 };

describe('Cart', () => {
  let cart;
  beforeEach(() => { cart = new Cart(prices); }); // a fresh cart for every test

  it('sums the lines', () => {
    cart.add('mug').add('tea', 2);
    assert.equal(cart.total, 2100);
  });

  it('rejects an unknown sku', () => {
    assert.throws(() => cart.add('car'), { name: 'RangeError', message: 'unknown sku: car' });
  });

  for (const qty of [0, -1, 1.5, '2']) {
    it(`rejects qty ${JSON.stringify(qty)}`, () => {
      assert.throws(() => cart.add('mug', qty), TypeError);
    });
  }
});

describe('checkout', () => {
  it('charges the total with a mocked payment service', async () => {
    const charge = mock.fn(async (cents) => `receipt-${cents}`);
    const cart = new Cart(prices).add('mug');
    const result = await checkout(cart, { charge });
    assert.deepEqual(result, { ok: true, receipt: 'receipt-1200', total: 1200 });
    assert.equal(charge.mock.callCount(), 1);
    assert.deepEqual(charge.mock.calls[0].arguments, [1200]);
  });

  it('does not call the service for an empty cart', async () => {
    const charge = mock.fn();
    await assert.rejects(checkout(new Cart(prices), { charge }), /empty cart/);
    assert.equal(charge.mock.callCount(), 0);
  });

  it('propagates a payment failure', async () => {
    const charge = async () => { throw new Error('card declined'); };
    await assert.rejects(checkout(new Cart(prices).add('tea'), { charge }), { message: 'card declined' });
  });

  it('uses fake timers', async (t) => {
    t.mock.timers.enable({ apis: ['setTimeout'] });
    let fired = false;
    setTimeout(() => { fired = true; }, 60_000);
    t.mock.timers.tick(60_000);
    assert.equal(fired, true);
  });
});
```

```text
$ npm test    # node --test
▶ Cart
  ✔ sums the lines (5.5063ms)
  ✔ rejects an unknown sku (5.0902ms)
  ✔ rejects qty 0 (1.0222ms)
  ✔ rejects qty -1 (1.1986ms)
  ✔ rejects qty 1.5 (1.0619ms)
  ✔ rejects qty "2" (0.8945ms)
✔ Cart (18.6177ms)
▶ checkout
  ✔ charges the total with a mocked payment service (5.8948ms)
  ✔ does not call the service for an empty cart (0.891ms)
  ✔ propagates a payment failure (0.6599ms)
  ✔ uses fake timers (3.3045ms)
✔ checkout (12.1243ms)
ℹ tests 10
ℹ suites 2
ℹ pass 10
ℹ fail 0

# a defect is introduced: the quantity is ignored in total
$ npm test
  ✖ sums the lines (3.6837ms)
    actual: 1650,
    expected: 2100,
ℹ pass 9
ℹ fail 1
(exit code 1)

$ node --test --experimental-test-coverage
ℹ file      | line % | branch % | funcs % | uncovered lines
ℹ cart.js   | 100.00 |   100.00 |  100.00 |
ℹ all files | 100.00 |   100.00 |  100.00 |
```

### Разбор

- Каждый тест устроен по схеме «подготовить — выполнить — проверить» (arrange, act, assert). `beforeEach` создаёт новую корзину перед каждым тестом, поэтому тесты не влияют друг на друга: общее изменяемое состояние между тестами — главный источник «плавающих» падений.
- `assert.throws(fn, { name, message })` проверяет, что функция бросила ошибку нужного типа и сообщения, а `assert.rejects(promise, …)` — что промис отклонён. Без `await` перед `assert.rejects` тест завершится раньше и «зелёным» пройдёт даже при ошибке. Цикл `for` над четырьмя некорректными значениями создаёт четыре отдельных теста с понятными именами (в том числе `"2"` — строка, а не число).
- Мок `mock.fn(...)` подменяет платёжный сервис: он возвращает `receipt-1200` и записывает вызовы. Тест проверяет не только результат, но и взаимодействие: сервис вызван один раз с аргументом `[1200]`, а для пустой корзины не вызван ни разу. Реальный платёж в тестах не выполняется, поэтому они быстрые и повторяемые.
- `t.mock.timers` подменяют таймеры: `tick(60_000)` «проматывает» минуту мгновенно, и тест не ждёт реальные 60 секунд. Время и случайность — типичные источники нестабильных тестов, и их подменяют.
- После дефекта (в `total` не учитывается количество) тест `sums the lines` упал: раннер показал `actual: 1650` и `expected: 2100`, а процесс завершился кодом `1`. По этому коду CI (система непрерывной интеграции) отличает сбой от успеха. Падающий тест нашёл дефект сразу, а остальные девять прошли.
- Флаг `--experimental-test-coverage` печатает покрытие: здесь 100% строк и ветвей. Покрытие показывает, какой код выполнялся при тестах, но не доказывает, что проверки осмысленны: тест без `assert` тоже даёт покрытие. Метрика полезна для поиска непротестированных веток, а не как цель.

## Что и сколько тестировать

Хороший тест проверяет поведение, а не устройство: «сумма корзины равна 2100», а не «вызван приватный метод». Тогда внутренний рефакторинг не ломает тесты. Начинают с самых важных путей и граничных случаев (пустой ввод, ноль, отрицательные числа), а для каждой найденной ошибки сначала пишут тест, который её воспроизводит, и только потом исправляют. Быстрых модульных тестов должно быть много, медленных интеграционных — меньше.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| запустить все тесты | `node --test` | находит `*.test.js` |
| один тест | `--test-name-pattern="sums"` | быстрая отладка |
| проверить исключение | `assert.throws` | тип и сообщение |
| проверить отклонение промиса | `await assert.rejects` | не забыть `await` |
| подменить зависимость | `mock.fn`, `mock.method` | изоляция |
| управлять временем | `t.mock.timers` | без реального ожидания |
| подготовка и уборка | `beforeEach`, `afterEach` | независимость тестов |
| много однотипных проверок | цикл по данным | отдельные имена тестов |
| покрытие | `--experimental-test-coverage` | непроверенные ветки |

Сравнение: `node:test` встроен и не требует пакетов; популярные альтернативы — Jest (всё в одном, много магии с глобальными функциями) и Vitest (совместим с Jest, быстро работает с TypeScript). В Python для того же служит `pytest` ([Python: pytest](../../../python/modules/12-testing-pytest/basics.ru.md)), в C# — xUnit. Модульные тесты (как здесь) быстры, но не проверяют интеграцию; для HTTP-сервиса добавляют интеграционные тесты ([модуль 21](../21-http-service/overview.ru.md)).

## Попробуйте сами

1. Что изменится, если убрать `await` перед `assert.rejects(...)` в тесте пустой корзины?
2. Как запустить только тесты, в названии которых есть `qty`?
3. Добавьте тест на `cart.add('mug', 3).total` и убедитесь, что он падает на дефектной версии `total`. Какое значение ожидается?

<details>
<summary>Ответы</summary>

1. Тест завершится до отклонения промиса и пройдёт «зелёным» независимо от результата; позже раннер может сообщить об ошибке вне теста. `await` обязателен.
2. `node --test --test-name-pattern="qty"`: фильтр сопоставляет имя теста с регулярным выражением.
3. Ожидается `3600` (3 × 1200); дефектная версия, игнорирующая количество, вернёт `1200`, и тест упадёт.

</details>

## Ошибки новичков

- ❌ Забыть `await` перед асинхронным утверждением → ✅ `await assert.rejects(…)`.
- ❌ Использовать нестрогий `node:assert` → ✅ `node:assert/strict`.
- ❌ Тесты, зависящие друг от друга и от порядка → ✅ независимые тесты и `beforeEach`.
- ❌ Проверять реализацию, а не поведение → ✅ вход и результат.
- ❌ Сравнивать объекты через `equal` → ✅ `deepEqual`.
- ❌ Ходить в сеть и файлы в юнит-тестах → ✅ моки ([продвинутая теория](advanced.ru.md)).

## Итоги

- Тест проходит, если не бросил исключение; `node --test` находит файлы `*.test.js`, а код выхода `1` означает падение.
- Тесты строят по схеме «подготовить — выполнить — проверить» и делают независимыми через `beforeEach`.
- Для исключений и промисов служат `assert.throws` и `await assert.rejects`.
- Моки подменяют зависимости, таймеры и время; проверяют результат и взаимодействие.
- Покрытие находит непроверенный код, но не гарантирует качество проверок.

**Дальше:** до сих пор код работал внутри одного процесса и не выходил за его пределы. Как читать и писать файлы, обрабатывать потоки и запускать другие процессы в Node.js, объясняет [модуль 16](../16-nodejs-files-streams-processes/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — моки, фальшивые таймеры, покрытие, снимки
- Ранее: [14 · Ошибки и отладка](../14-errors-and-debugging/basics.ru.md)

## Источники

- [Node.js: Test runner](https://nodejs.org/docs/latest-v24.x/api/test.html)
- [Node.js: Assert](https://nodejs.org/docs/latest-v24.x/api/assert.html)
- [Node.js: Running tests from the command line](https://nodejs.org/docs/latest-v24.x/api/test.html#running-tests-from-the-command-line)
