---
title: "Классы: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 06-classes
part: 1
tags: [classes, constructor, methods, getters-setters, private-fields, static, inheritance, super]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Классы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Функции](../04-functions/overview.ru.md), [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md) · **Время:** ~2,5 ч

Все примеры выполнены на Node.js 24.15 в файле ES-модуля (строгий режим).

## О чём этот модуль

Когда у данных появляется поведение и правила («деньги всегда целые», «баланс нельзя менять снаружи»), их удобно упаковать в класс. Модуль объясняет синтаксис `class`, приватные поля, статические члены, геттеры и наследование. Класс — удобная обёртка над механизмом из [модуля 05](../05-objects-and-prototypes/basics.ru.md): методы класса лежат в прототипе, а `this` определяется вызовом, как в [модуле 04](../04-functions/basics.ru.md).

К концу модуля читатель умеет:

- объявлять классы с конструктором, методами, геттерами и статическими членами;
- скрывать состояние приватными полями `#name`;
- строить наследование через `extends` и `super`;
- объяснить, как класс связан с прототипами, и избегать типичных ловушек.

## Зачем это нужно

Когда нужно много однотипных объектов со своим состоянием и поведением, удобно описать их шаблоном. Класс объединяет конструктор, методы и данные в одном месте и скрывает внутренности.

## Объявление класса

```js
class Point {
  static count = 0;
  #secret = 42;
  x = 0;
  constructor(x, y) { this.x = x; this.y = y; Point.count++; }
  get len() { return Math.hypot(this.x, this.y); }
  set len(v) { throw new Error('read-only'); }
  toString() { return `(${this.x}, ${this.y})`; }
  reveal() { return this.#secret; }
  static origin() { return new Point(0, 0); }
}
const p = new Point(3, 4);
console.log(p.len, `${p}`, p.reveal(), Point.count, Point.origin().x);
console.log(typeof Point, Object.getOwnPropertyNames(Point.prototype), Object.keys(p));
try { p.len = 1; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
5 (3, 4) 42 1 0
function [ 'constructor', 'len', 'toString', 'reveal' ] [ 'x', 'y' ]
Error: read-only
```

Какие элементы здесь есть:

- **`constructor`** вызывается при `new` и задаёт начальное состояние. Если конструктор не нужен, его можно опустить.
- **Метод** (`toString`, `reveal`) лежит на `Point.prototype`, а не в каждом экземпляре.
- **Геттер/сеттер** (`get len`, `set len`) выглядят как свойство, но вызывают функцию. У `len` сеттер выбрасывает ошибку: свойство «только для чтения».
- **Поле экземпляра** (`x = 0;`) создаётся для каждого объекта до тела конструктора; `x` и `y` попадают в `Object.keys(p)`.
- **Приватное поле** `#secret` доступно только внутри тела класса и не видно в `Object.keys`.
- **Статический член** (`static count`, `static origin()`) принадлежит классу: `Point.count`. `Point.count` в выводе равен `1`: аргументы `console.log` вычисляются слева направо, и счётчик прочитан до вызова `Point.origin()` (он создаёт второй экземпляр).

Класс — это функция: `typeof Point` равен `'function'`. Методы класса не перечисляемы, их не видно в `Object.keys(Point.prototype)` (результат — пустой список).

## Класс нельзя вызвать без `new`

```js
try { Point(); } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
TypeError: Class constructor Point cannot be invoked without 'new'
```

Функция-конструктор без `new` молча делала `this` глобальным или падала позже; класс отказывает сразу и явно.

## Класс не всплывает

```js
try { new Later(); } catch (e) { console.log(e.name + ': ' + e.message); }
class Later {}
```

```text
ReferenceError: Cannot access 'Later' before initialization
```

Как и `let`/`const`, класс находится в TDZ до своего объявления ([модуль 03](../03-scopes-and-hoisting/basics.ru.md#временная-мёртвая-зона-tdz)).

## Приватные члены

Имя с `#` видно только внутри тела класса:

```js
const p = new Point(3, 4);
console.log(p['#secret'], Object.getOwnPropertyNames(p), JSON.stringify(p));
```

```text
undefined [ 'x', 'y' ] {"x":3,"y":4}
```

- Обращение `p.#secret` вне класса — **синтаксическая ошибка** (`SyntaxError: Private field '#secret' must be declared in an enclosing class`): программа не запустится вовсе.
- `p['#secret']` — это обычное строковое имя, которого у объекта нет.
- Приватные поля не попадают ни в `getOwnPropertyNames`, ни в `JSON.stringify`.

## Наследование: extends и super

```js
class Animal {
  constructor(name) { this.name = name; }
  speak() { return `${this.name} makes a sound`; }
  static create(n) { return new this(n); }
  get kind() { return 'animal'; }
}
class Dog extends Animal {
  constructor(name) { super(name); this.tricks = []; }
  speak() { return super.speak() + ' (woof)'; }
  get kind() { return 'dog/' + super.kind; }
}
const d = new Dog('Rex');
console.log(d.speak(), d.kind, d instanceof Animal, Object.getPrototypeOf(Dog) === Animal, Dog.create('Fido') instanceof Dog);
```

```text
Rex makes a sound (woof) dog/animal true true true
```

- `class Dog extends Animal` связывает прототипы: `Dog.prototype` наследует `Animal.prototype`, а сам `Dog` — `Animal` (статические члены наследуются: `Dog.create` работает, а `new this(n)` создаёт именно `Dog`).
- `super(name)` вызывает конструктор родителя; `super.speak()` и `super.kind` обращаются к методу и геттеру родителя.
- В конструкторе наследника `this` недоступен, пока не вызван `super(...)`:

```js
class Bad extends Animal { constructor() { this.x = 1; } }
try { new Bad(); } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
ReferenceError: Must call super constructor in derived class before accessing 'this' or returning from derived constructor
```

Та же ошибка, если конструктор наследника пуст и не вызывает `super`.

## Аналогия: чертёж и отлитые детали

Класс — чертёж формы для литья, экземпляры — отлитые детали. Все детали одного чертежа имеют одинаковые операции (методы лежат в одном месте — прототипе), а собственные размеры у каждой свои (поля). Приватное поле — деталь внутри корпуса: снаружи видно только то, что вынесено наружу методами и геттерами. Наследование — чертёж «на основе другого чертежа»: берутся все операции базового и добавляются свои.

```mermaid
classDiagram
    class Money {
      -cents
      +static ZERO
      +static fromEuros(eur)
      +cents
      +plus(other)
      +toString()
    }
    class Discounted {
      +percent
      +toString()
    }
    Money <|-- Discounted
```

## Сценарий: класс денег с проверкой и подкласс со скидкой

Класс `Money` хранит сумму в целых центах, не позволяет создать нецелое значение и не даёт изменить сумму снаружи. Подкласс `Discounted` добавляет процент скидки. Файл `money.js` показывает работу класса и четыре типичные ошибки:

```js
// Classes: private state, static members, getters, inheritance.
class Money {
  #cents; // private field: invisible outside the class body
  static #count = 0;
  static ZERO = new Money(0);

  constructor(cents) {
    if (!Number.isInteger(cents)) throw new TypeError('cents must be an integer');
    this.#cents = cents;
    Money.#count++;
  }
  static fromEuros(eur) { return new Money(Math.round(eur * 100)); }
  static get created() { return Money.#count; }

  get cents() { return this.#cents; }
  plus(other) { return new this.constructor(this.#cents + other.#cents); }
  toString() { return `${(this.#cents / 100).toFixed(2)} EUR`; }
}

const a = Money.fromEuros(19.99);
const b = new Money(500);
console.log(String(a.plus(b)), a.cents, Money.created);
try { new Money(1.5); } catch (e) { console.log(e.name + ':', e.message); }
try { Money(100); } catch (e) { console.log(e.name + ':', e.message); }
try { a.cents = 1; } catch (e) { console.log(e.name + ':', e.message); }
console.log(Object.keys(a), JSON.stringify(a), Object.hasOwn(a, 'cents'));

// inheritance
class Discounted extends Money {
  constructor(cents, percent) {
    super(cents); // must come before using this
    this.percent = percent;
  }
  toString() { return `${super.toString()} (-${this.percent}%)`; }
}
const d = new Discounted(1000, 10);
console.log(String(d), d instanceof Money, d instanceof Discounted, Object.getPrototypeOf(Discounted) === Money);
console.log(String(d.plus(b)), d.plus(b) instanceof Discounted);

// a class is not hoisted
try { new Later(); } catch (e) { console.log(e.name + ':', e.message); }
class Later {}
console.log(typeof Money, Money.name, Money.length, Object.getOwnPropertyNames(Money.prototype));
```

```text
24.99 EUR 1999 4
TypeError: cents must be an integer
TypeError: Class constructor Money cannot be invoked without 'new'
TypeError: Cannot set property cents of [object Object] which has only a getter
[] {} false
10.00 EUR (-10%) true true true
15.00 EUR (-undefined%) true
ReferenceError: Cannot access 'Later' before initialization
function Money 1 [ 'constructor', 'cents', 'plus', 'toString' ]
```

### Разбор

- Конструктор проверяет аргумент: `new Money(1.5)` бросает `TypeError`, и некорректный объект не создаётся. Поле `#cents` приватное: `Object.keys(a)` пуст, `JSON.stringify(a)` даёт `{}`, а `Object.hasOwn(a, 'cents')` ложно — геттер `cents` лежит в прототипе, а не в экземпляре. Прочитать `a.#cents` снаружи класса нельзя даже синтаксически (ошибка на этапе разбора, поэтому в сценарии такой строки нет).
- Статические члены принадлежат классу, а не экземплярам: `Money.fromEuros(19.99)` — фабрика (результат `1999` центов, а не `19.99 * 100` с ошибкой округления), `Money.ZERO` — общая константа, `Money.created` — геттер над приватным статическим счётчиком; после `ZERO`, `a`, `b` и `a.plus(b)` создано `4` экземпляра.
- Две ошибки на вызове: `Money(100)` без `new` даёт `Class constructor Money cannot be invoked without 'new'`, а присваивание `a.cents = 1` для геттера без сеттера в строгом режиме бросает `TypeError` (в нестрогом тихо игнорируется). Оба варианта защищают объект от случайной порчи.
- В `Discounted` конструктор обязан вызвать `super(cents)` до обращения к `this`. `instanceof` истинен для обоих классов, а `Object.getPrototypeOf(Discounted) === Money` показывает, что наследуются и статические члены. `super.toString()` вызывает метод родителя.
- Ловушка: `plus` создаёт результат через `new this.constructor(...)`, то есть для `Discounted` вызывает `new Discounted(1500)` без второго аргумента, и в результате `(-undefined%)`. Метод базового класса не знает про расширенную сигнатуру подкласса. Решения: переопределить `plus` в подклассе, возвращать всегда `Money` или избегать наследования для значений (композиция).
- Класс не всплывает: обращение к `Later` до объявления даёт `ReferenceError: Cannot access 'Later' before initialization` (временная мёртвая зона, как у `let`, [модуль 03](../03-scopes-and-hoisting/basics.ru.md)). В итоговой строке видно, что класс — функция (`typeof` равен `function`), а его методы лежат в прототипе (`Object.getOwnPropertyNames(Money.prototype)`).

## Методы как значения и потеря `this`

Метод класса лежит в прототипе и, как любая функция ([модуль 04](../04-functions/basics.ru.md)), получает `this` от вызова. Если передать `obj.method` как колбэк, контекст теряется, и в теле класса (он всегда в строгом режиме) `this` становится `undefined`. Исправления те же: `bind` в конструкторе, стрелочная функция в поле класса (`handle = () => {...}`, у каждого экземпляра своя копия) или обёртка в месте передачи. Поле со стрелкой удобно для обработчиков, но расходует память на каждый экземпляр, а метод в прототипе существует в одном экземпляре.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| данные с инвариантами (деньги, e-mail) | класс с проверкой в конструкторе | невалидный объект не создаётся |
| скрыть состояние | `#private` | недоступно снаружи, даже для подклассов |
| фабрика или константа | `static` | принадлежит классу |
| вычисляемое значение | `get` | выглядит как свойство |
| общая логика у похожих типов | `extends` | повторное использование |
| просто набор данных | литерал объекта | класс не нужен |
| «наследование ради кода» | композиция | меньше хрупких связей |

Сравнение: в C# и Java приватность проверяет компилятор, а в JavaScript `#cents` защищено самим рантаймом, и обойти его нельзя; соглашение `_name` лишь просит не трогать. В Python приватных полей нет вовсе (`__name` лишь искажает имя) ([Python: классы](../../../python/modules/05-oop/basics.ru.md)). В TypeScript есть модификатор `private`, но он стирается при компиляции, а `#` остаётся настоящим ([TypeScript](../../../typescript/overview.ru.md)).

## Попробуйте сами

1. Добавьте `static compare(a, b)` и отсортируйте массив `Money` через `arr.sort(Money.compare)`. Что нужно вернуть из метода?
2. Уберите `super(cents)` из конструктора `Discounted`. Какая ошибка?
3. Замените `#cents` на обычное поле `_cents`. Что изменится в `Object.keys(a)` и `JSON.stringify(a)`?

<details>
<summary>Ответы</summary>

1. Отрицательное число, ноль или положительное: `a.cents - b.cents`. `sort` вызывает функцию как обычную (`this` не нужен), поэтому статический метод работает.
2. `ReferenceError: Must call super constructor in derived class before accessing 'this' or returning from derived constructor` — без `super` объект не создан.
3. `Object.keys(a)` станет `[ '_cents' ]`, а `JSON.stringify(a)` — `{"_cents":1999}`; поле становится частью публичного вида и сериализации, а изменить его снаружи может любой.

</details>

## Ошибки новичка

- ❌ Вызывать класс без `new` → ✅ `new Point()`.
- ❌ Использовать `this` в конструкторе наследника до `super()` → ✅ `super(...)` первой строкой.
- ❌ Обращаться к `obj.#x` снаружи → ✅ геттер или метод.
- ❌ Ждать, что методы попадут в `Object.keys` → ✅ они неперечисляемы, а поля — перечисляемы.
- ❌ Класть изменяемое состояние в `static`, когда нужно в экземпляр → ✅ поле экземпляра.
- ❌ Строить глубокие цепочки `extends` → ✅ композиция.

## Итоги

- Класс — синтаксис над прототипами: методы лежат в прототипе, поля — в экземпляре.
- Приватные поля `#x` скрыты рантаймом; публичный вид задают геттеры и методы.
- `static` принадлежит классу: фабрики, константы, счётчики.
- В наследнике `super(...)` вызывается до `this`; методы базы могут не знать о расширенной сигнатуре подкласса.
- Классы не всплывают, а вызов без `new` запрещён.

**Дальше:** класс `Money` хранит один элемент, а заказу нужны списки позиций и их обработка. Методы массивов, `Map` и `Set` разбирает [модуль 07](../07-arrays-and-collections/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — приватные методы, порядок полей, встроенные классы, mixins
- Ранее: [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md), [04 · Функции](../04-functions/advanced.ru.md#функции-конструкторы-и-new)

## Источники

- [MDN: Classes](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes)
- [MDN: Private elements](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/Private_elements)
- [MDN: extends](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/extends)
- [MDN: static](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Classes/static)
- [ECMAScript: Class Definitions](https://tc39.es/ecma262/#sec-class-definitions)
