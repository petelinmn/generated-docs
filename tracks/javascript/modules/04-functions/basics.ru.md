---
title: "Функции: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 04-functions
part: 1
tags: [functions, arrow-functions, parameters, return, this, recursion, callbacks]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и значения](../02-types-and-values/overview.ru.md), [03 · Переменные и области видимости](../03-scopes-and-hoisting/overview.ru.md) · **Время:** ~2,5 ч

Все примеры выполнены на Node.js 24.15 в файле ES-модуля (строгий режим).

## О чём этот модуль

Функция — основной строительный блок JavaScript: из функций собираются расчёты, обработчики, модули. Модуль показывает три формы функций, параметры и значения по умолчанию, возврат значения, поведение `this` и передачу функций как значений. Из [модуля 03](../03-scopes-and-hoisting/basics.ru.md) известно, что функция видит переменные внешних областей; здесь эта возможность используется для расчёта цены заказа.

К концу модуля читатель умеет:

- объявлять функции тремя способами и выбирать подходящий;
- использовать значения по умолчанию, деструктуризацию параметров и `...rest`;
- передавать и возвращать функции;
- предсказать значение `this` и исправить потерю контекста через `bind` или стрелочную функцию.

## Зачем это нужно

Функция — основная единица кода в JavaScript: на ней строятся обработчики событий, обратные вызовы, модули и классы. Особенности вызова и `this` — самый частый источник путаницы.

## Три формы функций

```js
function decl(a, b) { return a + b; }                       // объявление
const expr = function (a, b) { return a + b; };             // функциональное выражение
const named = function fact(n) { return n <= 1 ? 1 : n * fact(n - 1); };
const arrow = (a, b) => a + b;                              // стрелочная функция
console.log(decl.name, expr.name, named.name, arrow.name, decl.length, ((a, b = 1, ...c) => {}).length);
try { fact(3) } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
decl expr fact arrow 2 1
ReferenceError: fact is not defined
```

- **Объявление** всплывает целиком: его можно вызвать до строки с объявлением ([модуль 03](../03-scopes-and-hoisting/basics.ru.md#всплытие-hoisting)).
- **Выражение** и **стрелка** — обычные значения, присвоенные переменной; всплывает только переменная (со значением `undefined`).
- Свойство `name` берётся из имени переменной или из имени выражения (`fact`). Имя функционального выражения видно только внутри него, поэтому снаружи `fact` не определена.
- `length` — число параметров до первого значения по умолчанию или `...rest`.
- Стрелка с одним выражением возвращает его значение без `return`: `(a, b) => a + b`.

## Параметры и аргументы

```js
function decl(a, b) { return a + b; }
console.log(decl(1), decl(1, 2, 3), decl('a', 'b'));
```

```text
NaN 3 ab
```

JavaScript не проверяет число аргументов: лишние игнорируются, недостающие равны `undefined` (поэтому `1 + undefined` — `NaN`).

### Значения по умолчанию

```js
function dflt(a, b = a * 2, c = (() => 'lazy')()) { return [a, b, c]; }
console.log(dflt(1), dflt(1, undefined), dflt(1, null), dflt(1, 5));
let n = 0; const f = (a = ++n) => a;
console.log(f(), f(), f(10), n);
```

```text
[ 1, 2, 'lazy' ] [ 1, 2, 'lazy' ] [ 1, null, 'lazy' ] [ 1, 5, 'lazy' ]
1 2 10 2
```

- Значение по умолчанию подставляется только при `undefined`; `null` остаётся `null`.
- Оно вычисляется **заново при каждом вызове** (`f()` дал `1`, затем `2`) и только если аргумент не передан (`f(10)` не увеличил `n`).
- Значение по умолчанию может использовать предыдущие параметры (`b = a * 2`).

### Остаточные параметры и `arguments`

```js
function rest(first, ...others) { return [first, others, arguments.length]; }
function args() { return [arguments.length, Array.isArray(arguments), typeof arguments, [...arguments]]; }
console.log(rest(1, 2, 3), rest(), args('a', 'b'));
```

```text
[ 1, [ 2, 3 ], 3 ] [ undefined, [], 0 ] [ 2, false, 'object', [ 'a', 'b' ] ]
```

- `...others` собирает остаток в **настоящий массив** (`[2, 3]`); без аргументов — пустой массив.
- `arguments` — объект, похожий на массив: у него есть `length`, но нет методов массива (`Array.isArray` — `false`). В новом коде используйте `...rest`. У стрелочной функции нет собственного `arguments`: внутри обычной функции она видит `arguments` внешней функции (в опыте `outer('outerArg')` вернула `'outerArg'`), а на верхнем уровне модуля `arguments` не определён.

## Возврат значения

Функция без `return` возвращает `undefined`. Будьте осторожны с переносом строки:

```js
function noret() {}
function asi() { return
  42 }
console.log(noret(), asi());
```

```text
undefined undefined
```

После `return` автоматически вставляется `;` (ASI), поэтому `42` — недостижимый код. Начинайте возвращаемое выражение на той же строке: `return 42`, `return (` для многострочных.

## this: основы

В обычной функции `this` определяется **способом вызова**:

```js
const obj = {
  name: 'obj',
  m() { return this?.name; },
  arrow: () => typeof this,
  nested() { return [1].map(() => this.name); },
  nestedFn() { return [1].map(function () { return this; }); },
};
console.log(obj.m(), obj.arrow(), obj.nested(), obj.nestedFn());
const detached = obj.m;
console.log(detached());
function strictThis() { return this; }
console.log(strictThis());
```

```text
obj undefined [ 'obj' ] [ undefined ]
undefined
undefined
```

- **Вызов как метод** `obj.m()` — `this` равен `obj`.
- **Стрелка** берёт `this` из окружающего кода: в `nested` внутри `map` она видит `this` метода (`'obj'`), а на верхнем уровне модуля `this` — `undefined` (поэтому `obj.arrow()` вернул `'undefined'`).
- **Обычная функция внутри `map`** (`nestedFn`) вызывается без объекта: `this` равен `undefined`.
- **Оторванный метод** (`const detached = obj.m; detached()`) потерял объект: `this?.name` вернул `undefined`. Без `?.` была бы ошибка `Cannot read properties of undefined`.
- Обычный вызов `strictThis()` в строгом режиме — `this` равен `undefined` (в нестрогом — глобальный объект).

Явно задать `this` позволяют `call`, `apply` и `bind` — они разобраны в [продвинутой теории](advanced.ru.md#call-apply-и-bind).

## Функции как значения

Функцию можно передавать как аргумент (обратный вызов, callback) и возвращать:

```js
console.log([1, 2, 3].map(n => n * 2), ['1', '2', '3'].map(parseInt), ['1', '2', '3'].map(Number));
const compose = (...fs) => x => fs.reduceRight((v, f) => f(v), x);
console.log(compose(x => x + 1, x => x * 2)(5));
```

```text
[ 2, 4, 6 ] [ 1, NaN, NaN ] [ 1, 2, 3 ]
11
```

- `['1','2','3'].map(parseInt)` даёт `[1, NaN, NaN]`: `map` передаёт в функцию три аргумента (значение, индекс, массив), и `parseInt` принимает индекс как систему счисления. Оборачивайте: `.map(s => parseInt(s, 10))` или используйте `Number`.
- `compose` возвращает новую функцию, которая применяет переданные справа налево: `5 * 2 + 1 = 11`.

## Рекурсия и стек

```js
const depth = (n) => depth(n + 1);
try { depth(0) } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
RangeError: Maximum call stack size exceeded
```

Каждый вызов занимает место в стеке вызовов. Бесконечная или слишком глубокая рекурсия приводит к `RangeError`. Для больших глубин используйте цикл или явный стек.

## Аналогия: рецепт и повар

Функция — рецепт: список ингредиентов (параметры), шаги и готовое блюдо (возврат). Рецепт можно передать другому повару, положить в книгу или вернуть из другого рецепта: функции в JavaScript — обычные значения. `this` — это «чья сейчас кухня»: у метода он определяется тем, кто вызвал рецепт (`cart.describe()` — кухня `cart`), а стрелочная функция не имеет своей кухни и пользуется кухней того места, где написана.

```mermaid
flowchart LR
    A["applyAll(2000, ['tenOff','fixed5'])"] --> R1["rules.tenOff: 2000 to 1800"]
    R1 --> R2["rules.fixed5: 1800 to 1300"]
    R2 --> O["1300"]
```

## Сценарий: расчёт цены с правилами скидок

Файл `pricing.js` считает цену с налогом и скидкой, складывает числа через `...rest`, применяет цепочку правил-функций, создаёт правило «фабрикой» и показывает, что происходит с `this` у метода, оторванного от объекта. Запуск как ES-модуля (`"type": "module"`):

```js
// Functions: parameters, defaults, rest, callbacks, this.
function price(net, { taxRate = 0.2, discount = 0 } = {}) {
  return Math.round(net * (1 - discount) * (1 + taxRate));
}
console.log(price(1000), price(1000, { discount: 0.1 }), price(1000, { taxRate: 0 }));

// rest and spread
const sum = (...nums) => nums.reduce((a, b) => a + b, 0);
console.log(sum(), sum(1, 2, 3), sum(...[10, 20]));

// functions are values: pass a rule to another function
const rules = {
  none: (p) => p,
  tenOff: (p) => p * 0.9,
  fixed5: (p) => Math.max(0, p - 500),
};
function applyAll(p, names) {
  return names.reduce((acc, n) => rules[n](acc), p);
}
console.log(applyAll(2000, ['tenOff', 'fixed5']), applyAll(2000, []));

// a function that returns a function
const makeRule = (percent) => (p) => p * (1 - percent / 100);
console.log(makeRule(25)(2000));

// this: method vs detached function vs arrow
const cart = {
  owner: 'ann',
  items: [100, 200],
  describe() { return `${this.owner}: ${this.items.length} items`; },
  describeArrow: () => typeof this,
  delayed() { return [1].map(() => this.owner); },
};
console.log(cart.describe(), '|', cart.describeArrow(), '|', cart.delayed());
const detached = cart.describe;
try { console.log(detached()); } catch (e) { console.log(e.name + ':', e.message); }
console.log(detached.call({ owner: 'bob', items: [] }), '|', cart.describe.bind({ owner: 'eve', items: [1] })());

// a default parameter is evaluated on every call
let calls = 0;
const stamp = (id, at = ++calls) => `${id}#${at}`;
console.log(stamp('a'), stamp('b'), stamp('c', 99), calls);

// arguments count and no return value
function noReturn(x) { x * 2; }
console.log(noReturn(2), price.length, sum.length, (function (a, b = 1, c) {}).length);

// recursion depth
function depth(n) { return n === 0 ? 0 : 1 + depth(n - 1); }
console.log(depth(1000));
try { depth(1e6); } catch (e) { console.log(e.name + ':', e.message); }
```

```text
1200 1080 1000
0 6 30
1300 2000
1500
ann: 2 items | undefined | [ 'ann' ]
TypeError: Cannot read properties of undefined (reading 'owner')
bob: 0 items | eve: 1 items
a#1 b#2 c#99 2
undefined 1 0 1
1000
RangeError: Maximum call stack size exceeded
```

### Разбор

- Функция `price` принимает один объект с необязательными полями: `{ taxRate = 0.2, discount = 0 } = {}`. Значения по умолчанию подставляются, когда поле отсутствует (или равно `undefined`), а `= {}` позволяет вызвать функцию вообще без второго аргумента: `price(1000)` даёт `1200`. Именованные параметры в объекте читаются лучше, чем три позиционных числа.
- `sum = (...nums) => ...` собирает все аргументы в массив: `sum()` даёт `0`, `sum(...[10, 20])` разворачивает массив обратно в аргументы. `sum.length` равно `0`: свойство `length` не считает rest-параметр, а у `function (a, b = 1, c)` оно равно `1` — подсчёт идёт до первого параметра со значением по умолчанию.
- Правила скидок хранятся в объекте как значения-функции, а `applyAll` свёртывает цепочку: `2000 → 1800 → 1300`. Добавление нового правила — одна строка в `rules`, без изменения `applyAll`. `makeRule(25)` возвращает новую функцию, которая запомнила `25` (замыкание).
- `cart.describe()` вернул `ann: 2 items`: при вызове `объект.метод()` `this` равно объекту слева от точки. Стрелочная функция `describeArrow` не имеет своего `this` и берёт его из окружения (на верхнем уровне модуля это `undefined`), поэтому для методов объекта стрелки не подходят. Внутри `delayed` стрелка внутри `map` наоборот удобна: она сохраняет `this` метода и находит `owner`.
- `const detached = cart.describe; detached()` теряет объект: в строгом режиме (ES-модуль) `this` равно `undefined`, отсюда `Cannot read properties of undefined (reading 'owner')`. Исправления: `detached.call(obj)` и `describe.bind(obj)()` подставляют нужный `this` явно.
- Значение по умолчанию вычисляется при каждом вызове: `at = ++calls` увеличивает счётчик только когда аргумент не передан (`calls` равно `2` после трёх вызовов, один из которых передал `99`). Функция без `return` возвращает `undefined`. `depth(1000)` работает, а `depth(1e6)` исчерпывает стек вызовов и бросает `RangeError: Maximum call stack size exceeded`: у каждого вызова есть предел глубины.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| именованная утилита | `function` объявление | всплывает, имя в стеке |
| короткий колбэк | стрелочная функция | не имеет своего `this` |
| метод объекта | сокращённый синтаксис `m() {}` | `this` указывает на объект |
| много необязательных параметров | один объект с деструктуризацией | читаемый вызов |
| неизвестное число аргументов | `...rest` | настоящий массив |
| фиксировать контекст | `bind`, стрелка | не терять `this` |
| очень глубокая рекурсия | цикл | стек ограничен |

Сравнение: в Python значения по умолчанию вычисляются один раз при определении функции (изменяемое значение по умолчанию — известная ловушка), а в JavaScript — при каждом вызове ([Python: функции](../../../python/modules/03-control-flow-and-functions/basics.ru.md)). В C# методы жёстко привязаны к экземпляру, поэтому потерять `this` нельзя; в JavaScript метод — обычное значение, и привязка определяется вызовом. [Классы](../06-classes/basics.ru.md) и TypeScript (`noImplicitThis`) снижают риск такой ошибки.

## Попробуйте сами

1. Что вернёт `price(1000, { discount: 1 })` и `price(1000, undefined)`?
2. Замените метод `describe() {...}` на стрелочную функцию с тем же телом. Что изменится в `cart.describe()`?
3. Передайте `cart.describe` в `setTimeout(cart.describe, 0)`. Какой будет `this`?

<details>
<summary>Ответы</summary>

1. Первый вызов даёт `0`: скидка 100% обнуляет цену. Второй `1200`: `undefined` вместо второго аргумента запускает значение по умолчанию `{}`.
2. Стрелка возьмёт `this` из окружения модуля (`undefined`), и вызов бросит `TypeError: Cannot read properties of undefined (reading 'owner')`.
3. Таймер вызовет функцию без объекта, поэтому `this` потеряется (в Node.js это объект таймера, у которого нет `owner`). Нужны `cart.describe.bind(cart)` или стрелка `() => cart.describe()`.

</details>

## Ошибки новичка

- ❌ Потерять `this` у метода, переданного как обратный вызов → ✅ стрелка-обёртка или `bind`.
- ❌ `['1','2','3'].map(parseInt)` → ✅ `.map(Number)` или `s => parseInt(s, 10)`.
- ❌ Перенос строки после `return` → ✅ значение на той же строке.
- ❌ Ожидать проверку числа аргументов → ✅ проверять самостоятельно или использовать значения по умолчанию.
- ❌ Использовать `arguments` в новом коде → ✅ `...rest`.
- ❌ Стрелка как метод, которому нужен `this` объекта → ✅ сокращённый метод `m() {}`.

## Итоги

- Функции бывают объявлением, выражением и стрелкой; объявление всплывает целиком.
- Параметры могут иметь значения по умолчанию, деструктурироваться и собираться через `...rest`.
- Функции — значения: их передают, хранят в объектах и возвращают из других функций (замыкания).
- `this` определяется вызовом: `obj.method()`, `call`, `bind`; у стрелки своего `this` нет.
- Функция без `return` возвращает `undefined`; глубина рекурсии ограничена стеком вызовов.

**Дальше:** в сценарии объект `cart` и объект параметров создавались литералами. Что такое объекты, как устроены их свойства и цепочка прототипов, объясняет [модуль 05](../05-objects-and-prototypes/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — `call`/`apply`/`bind`, конструкторы, `new.target`
- Следующий модуль: [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md)
- Ранее: [03 · Переменные и области видимости](../03-scopes-and-hoisting/overview.ru.md) (замыкания)

## Источники

- [MDN: Functions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Functions)
- [MDN: Arrow function expressions](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/Arrow_functions)
- [MDN: Default parameters](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/Default_parameters)
- [MDN: Rest parameters](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Functions/rest_parameters)
- [MDN: this](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/this)
