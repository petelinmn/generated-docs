---
title: "Переменные и области видимости: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 03-scopes-and-hoisting
part: 1
tags: [let, const, var, hoisting, tdz, block-scope, closure, shadowing]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Переменные и области видимости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Окружение и инструменты](../01-environment/overview.ru.md), [02 · Типы и значения](../02-types-and-values/overview.ru.md) · **Время:** ~2 ч

Все примеры выполнены на Node.js 24.15 в файле ES-модуля (строгий режим).

## О чём этот модуль

Переменная должна жить ровно там, где она нужна: слишком широкая область даёт случайные пересечения имён, слишком узкая — ошибки «не определено». Модуль объясняет `let`, `const` и `var`, области видимости, всплытие и временную мёртвую зону. Из [модуля 02](../02-types-and-values/basics.ru.md) известно, что значения бывают примитивами и объектами; здесь выясняется, как хранить их в именованных переменных и кто их видит.

К концу модуля читатель умеет:

- выбирать между `const`, `let` и `var`;
- определять, где видна переменная: в блоке, функции или модуле;
- объяснить всплытие и ошибку `Cannot access ... before initialization`;
- предсказать результат функций, созданных в цикле.

## Зачем это нужно

Область видимости определяет, где переменная существует и кто её видит. Непонимание областей даёт «утечки» переменных, неожиданные `undefined` и классические баги с замыканиями в циклах.

## let, const и var

- **`const`** — переменная, которую нельзя переприсвоить; объявляется с обязательным значением.
- **`let`** — переменная, значение которой можно менять.
- **`var`** — старый способ; другая область видимости и всплытие, поэтому в новом коде не используется.

```js
const arr = [1]; arr.push(2);
console.log(arr);
try { const k = 1; k = 2; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
[ 1, 2 ]
TypeError: Assignment to constant variable.
```

`const` запрещает **переприсваивание**: массив `arr` менять можно, а `k = 2` — ошибка. Содержимое объекта не замораживается:

```js
const frozen = Object.freeze({ a: 1, nested: { b: 1 } });
frozen.nested.b = 2;
try { frozen.a = 2 } catch (e) { console.log(e.name + ': ' + e.message) }
console.log(frozen);
```

```text
TypeError: Cannot assign to read only property 'a' of object '#<Object>'
{ a: 1, nested: { b: 2 } }
```

`Object.freeze` защищает только верхний уровень свойств (поверхностная заморозка): вложенный объект остался изменяемым.

## Блочная область

`let` и `const` видны только внутри блока `{ … }`, а `var` из блока «протекает» в функцию:

```js
if (true) { var leaked = 'var leaks'; let kept = 'let stays'; }
console.log(leaked, typeof kept);
for (var i = 0; i < 3; i++) {}
console.log('i after var loop:', i);
```

```text
var leaks undefined
i after var loop: 3
```

`typeof kept` равен `'undefined'`, потому что за пределами блока такого имени нет; `var i` остаётся доступной после цикла.

## Всплытие (hoisting)

Объявления «поднимаются» к началу своей области: движок знает о них до выполнения кода.

```js
console.log(typeof v1, v1); var v1 = 5; console.log(v1);
console.log(hoisted()); function hoisted() { return 'function declarations are hoisted'; }
try { expr() } catch (e) { console.log(e.name + ': ' + e.message) } var expr = function () {};
```

```text
undefined undefined
5
function declarations are hoisted
TypeError: expr is not a function
```

- `var v1` всплыла, но без значения: до строки с присваиванием она равна `undefined`.
- Объявление функции (`function hoisted() {}`) всплывает целиком: её можно вызвать до объявления.
- Функциональное **выражение** (`var expr = function () {}`) всплывает как `var`: до присваивания там `undefined`, вызов даёт `TypeError: expr is not a function`.

## Временная мёртвая зона (TDZ)

`let`, `const` и `class` тоже «всплывают», но до строки объявления находятся в мёртвой зоне:

```js
try { console.log(l1); let l1 = 1; } catch (e) { console.log(e.name + ': ' + e.message) }
try { console.log(typeof c1); const c1 = 1; } catch (e) { console.log(e.name + ': ' + e.message) }
try { new K(); class K {} } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
ReferenceError: Cannot access 'l1' before initialization
ReferenceError: Cannot access 'c1' before initialization
ReferenceError: Cannot access 'K' before initialization
```

Даже `typeof` внутри TDZ вызывает ошибку. Это защита от использования переменной до того, как ей задано значение: лучше явная ошибка, чем тихое `undefined`.

## Замыкание в цикле: var и let

Классическая ловушка: функции, созданные в цикле, запоминают **переменную**, а не её значение на момент создания.

```js
const fv = []; for (var a = 0; a < 3; a++) fv.push(() => a);
const fl = []; for (let b = 0; b < 3; b++) fl.push(() => b);
console.log(fv.map(f => f()), fl.map(f => f()));
const timeouts = [];
for (var j = 0; j < 3; j++) setTimeout(() => timeouts.push(j), 0);
setTimeout(() => console.log('setTimeout var:', timeouts), 5);
```

```text
[ 3, 3, 3 ] [ 0, 1, 2 ]
setTimeout var: [ 3, 3, 3 ]
```

С `var` одна переменная `a` на весь цикл, и к моменту вызова функций она равна `3`. С `let` на каждой итерации создаётся своя копия, поэтому функции видят `0`, `1`, `2`.

## Повторное объявление и затенение

```js
var dup = 1; var dup = 2; console.log(dup);
try { eval('let z = 1; let z = 2;') } catch (e) { console.log(e.name + ': ' + e.message) }
let sh = 'outer'; function f() { let sh = 'inner'; return sh; }
console.log(f(), sh);
```

```text
2
SyntaxError: Identifier 'z' has already been declared
inner outer
```

- `var` допускает повторное объявление, `let` и `const` — нет (`SyntaxError`, ошибка видна ещё до выполнения).
- **Затенение:** внутренняя `sh` скрывает внешнюю, но не меняет её.

## Аналогия: комнаты в доме

Область видимости — это комнаты дома. Переменная, объявленная в комнате, видна в ней и во всех вложенных комнатах, но не в соседних. Поиск имени идёт изнутри наружу: сначала своя комната, потом коридор, потом весь дом. `var` устроена как вещь, оставленная в коридоре функции: блоки-кладовки её не прячут. `let` и `const` остаются в кладовке, где их объявили. Всплытие похоже на список жильцов, который составляют до заселения: имена в нём уже есть, но у `let` и `const` до заселения вход закрыт.

```mermaid
flowchart TB
    M["module scope: tiers, cart, tax"] --> F["function total: const tax = 0.1"]
    M --> B["block if: let scoped"]
    M --> L["for let j: a new j per iteration"]
    F -. "lookup goes outward" .-> M
```

## Сценарий: правила скидок, созданные в цикле

Правила бесплатной доставки создаются в цикле по порогам и вызываются позже, как обработчики событий. Один и тот же цикл написан с `var` и с `let`, затем проверяются `const` с объектом, всплытие, временная мёртвая зона и затенение. Файл `scopes.js` запускается как ES-модуль (строгий режим включён по умолчанию):

```js
// Several "price rules" are created in a loop and used later (as event handlers would be).
const tiers = [100, 200, 300];

const withVar = [];
for (var i = 0; i < tiers.length; i++) {
  withVar.push(() => `rule ${i}: free shipping from ${tiers[i]}`);
}
console.log('var:', withVar.map((f) => f()));

const withLet = [];
for (let j = 0; j < tiers.length; j++) {
  withLet.push(() => `rule ${j}: free shipping from ${tiers[j]}`);
}
console.log('let:', withLet.map((f) => f()));
console.log('var leaks out of the loop:', typeof i, '| let does not:', typeof j);

// const forbids rebinding, not mutation
const cart = { items: [], total: 0 };
cart.items.push({ sku: 'A-1', price: 1999 });
cart.total += 1999;
try { cart = { items: [], total: 0 }; } catch (e) { console.log(e.name + ':', e.message); }
const frozen = Object.freeze({ currency: 'EUR' });
try { frozen.currency = 'USD'; } catch (e) { console.log(e.name + ':', e.message); } // ES modules are strict

// Hoisting and the temporal dead zone
console.log('var before declaration:', typeof later, laterVar);
var laterVar = 1;
function later() { return 'function declarations are hoisted with their body'; }
console.log(later());
try { console.log(price); } catch (e) { console.log(e.name + ':', e.message); }
let price = 10;
try { console.log(fnExpr()); } catch (e) { console.log(e.name + ':', e.message); }
var fnExpr = function () { return 1; };

// Shadowing
const tax = 0.2;
function total(net) {
  const tax = 0.1; // shadows the outer tax inside the function
  return net * (1 + tax);
}
console.log('shadowed:', total(100), '| outer tax:', tax);

if (true) {
  let scoped = 'visible only inside the block';
  var visible = 'var ignores the block';
}
console.log(typeof scoped, '|', visible);
```

```text
var: [
  'rule 3: free shipping from undefined',
  'rule 3: free shipping from undefined',
  'rule 3: free shipping from undefined'
]
let: [
  'rule 0: free shipping from 100',
  'rule 1: free shipping from 200',
  'rule 2: free shipping from 300'
]
var leaks out of the loop: number | let does not: undefined
TypeError: Assignment to constant variable.
TypeError: Cannot assign to read only property 'currency' of object '#<Object>'
var before declaration: function undefined
function declarations are hoisted with their body
ReferenceError: Cannot access 'price' before initialization
TypeError: fnExpr is not a function
shadowed: 110.00000000000001 | outer tax: 0.2
undefined | var ignores the block
```

### Разбор

- Цикл с `var i` создаёт одну переменную на всю функцию (в модуле — на весь файл). К моменту вызова замыкания цикл закончился, `i` равна `3`, поэтому все три правила печатают `rule 3` и `undefined`: `tiers[3]` не существует. С `let j` на каждой итерации создаётся своя копия, и правила показывают `100`, `200`, `300`.
- `typeof i` даёт `number`: `var` виден после цикла, а `typeof j` — `undefined`, потому что `j` существует только внутри цикла. `typeof` не бросает ошибку для необъявленного имени, поэтому им удобно проверять наличие.
- `const` запрещает переприсваивание (`Assignment to constant variable`), но `cart.items.push(...)` и `cart.total += ...` работают: меняется объект, а не привязка. Запретить изменение самого объекта может `Object.freeze`: присваивание в замороженный объект в строгом режиме бросает `TypeError`, а в обычном (не строгом) режиме тихо игнорируется.
- Всплытие: имя `laterVar` известно до строки с объявлением, но равно `undefined`; функция-объявление `later` доступна целиком (`typeof later` — `function`). Функциональное выражение `var fnExpr = function...` всплывает как `var`, поэтому до присваивания вызов даёт `fnExpr is not a function`. Переменная `price` объявлена через `let`: обращение до строки объявления даёт `ReferenceError: Cannot access 'price' before initialization` — это и есть временная мёртвая зона.
- Затенение: `const tax = 0.1` внутри функции скрывает внешнюю `tax = 0.2`, поэтому `total(100)` равно `110.00000000000001` (ошибка плавающей точки из [модуля 02](../02-types-and-values/basics.ru.md)), а внешняя `tax` не меняется. Блок `if` скрывает `let scoped` (`typeof scoped` — `undefined`), но не `var visible`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| значение не переприсваивается | `const` | по умолчанию |
| значение меняется (счётчик, накопитель) | `let` | явный сигнал изменения |
| `var` | не использовать в новом коде | функциональная область и всплытие |
| замыкание в цикле | `let` в заголовке `for` | своя копия на итерацию |
| запретить изменение объекта | `Object.freeze` | `const` этого не делает |
| глобальное состояние | модуль с `export` | вместо глобальных переменных |

Сравнение: в C# и Go область видимости блочная всегда, а в Python — функциональная: цикл `for` не создаёт новой области, и «утечка» переменной цикла там нормальна ([Python: функции](../../../python/modules/03-control-flow-and-functions/basics.ru.md)). Современный JavaScript с `let` и `const` ведёт себя как C#. Линтеры (ESLint: `no-var`, `prefer-const`, `no-shadow`) ловят почти все описанные проблемы автоматически.

## Попробуйте сами

1. Замените в цикле `var i` на `let i`. Что выведет первая строка?
2. Оставьте `var i`, но создавайте правило через функцию `(k) => () => ...`, вызванную с `i`. Что выведется?
3. Что выведет `console.log(typeof undeclared, undeclared)`?

<details>
<summary>Ответы</summary>

1. Правила покажут `100`, `200`, `300`, как в версии с `let`, но строка `typeof i` ниже станет `undefined`: переменная перестала быть видимой после цикла.
2. Каждое правило получит свой параметр `k` с значением `i` на момент вызова обёртки, и результат будет как с `let`: так писали до появления `let`.
3. Сначала `typeof undeclared` вернёт `"undefined"` без ошибки, но второй аргумент `undeclared` бросит `ReferenceError: undeclared is not defined`: `typeof` безопасен, обычное чтение — нет.

</details>

## Ошибки новичка

- ❌ `var` в новом коде → ✅ `const`, а при необходимости `let`.
- ❌ Читать переменную до объявления (`let x`) → ✅ объявлять сверху блока.
- ❌ Считать `const` неизменяемым → ✅ `const` фиксирует привязку, а не содержимое.
- ❌ Замыкания в цикле с `var` → ✅ `let` в заголовке цикла.
- ❌ Вызывать функциональное выражение до присваивания → ✅ объявление функции или порядок кода.
- ❌ Объявлять одну и ту же переменную дважды → ✅ уникальные имена; `let` и `const` защитят ошибкой.

## Итоги

- `const` по умолчанию, `let` для изменяемых значений, `var` в новом коде не нужен.
- `let` и `const` видны только в своём блоке; `var` — во всей функции.
- Всплытие даёт доступ к `var` (значение `undefined`) и к функциям-объявлениям до строки объявления; `let` и `const` до неё недоступны (TDZ).
- `let` в заголовке цикла создаёт новую переменную на каждой итерации — замыкания видят «свою» копию.
- `const` защищает привязку, а не объект; для объекта нужен `Object.freeze`.

**Дальше:** в сценарии правила — функции, которые «помнят» окружение, где созданы. Как устроены функции, параметры и `this`, объясняет [модуль 04](../04-functions/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — цепочка областей, область модуля, функции в блоках
- Ранее: [02 · Типы и значения](../02-types-and-values/overview.ru.md) (`typeof` необъявленной переменной)
- Замыкания подробно: [модуль 10 дорожной карты](../10-closures-and-functional/overview.ru.md) [трека](../../overview.ru.md)

## Источники

- [MDN: let](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/let)
- [MDN: const](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/const)
- [MDN: Hoisting](https://developer.mozilla.org/en-US/docs/Glossary/Hoisting)
- [MDN: Closures](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Closures)
- [ECMAScript: Declarations and the Variable Statement](https://tc39.es/ecma262/#sec-declarations-and-the-variable-statement)
