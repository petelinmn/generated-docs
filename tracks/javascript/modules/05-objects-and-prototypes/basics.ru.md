---
title: "Объекты и прототипы: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 05-objects-and-prototypes
part: 1
tags: [objects, literals, property-access, destructuring, spread, object-keys, prototype, object-create]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Объекты и прототипы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Типы и значения](../02-types-and-values/overview.ru.md), [04 · Функции](../04-functions/overview.ru.md) · **Время:** ~2,5 ч

Все примеры выполнены на Node.js 24.15 в файле ES-модуля (строгий режим).

## О чём этот модуль

Почти всё в JavaScript, что не примитив, — объект: товар, заказ, настройки, ответ сервера. Модуль объясняет, как создавать объекты литералами, копировать их, разбирать по частям и как работает цепочка прототипов, из которой берутся унаследованные свойства. Из [модуля 02](../02-types-and-values/basics.ru.md) известно, что объекты передаются по ссылке, а из [модуля 04](../04-functions/basics.ru.md) — что метод получает `this` от вызова; здесь оба факта применяются к описанию товара.

К концу модуля читатель умеет:

- создавать объекты литералами и читать свойства с `?.` и `??`;
- отличать поверхностное копирование (`{...obj}`) от глубокого (`structuredClone`);
- разбирать объекты и массивы деструктуризацией;
- объяснить цепочку прототипов, собственные и унаследованные свойства.

## Зачем это нужно

Почти всё в JavaScript, кроме примитивов, — объект: массивы, функции, даты, настройки, ответы сервера. Умение создавать, читать, копировать и разбирать объекты нужно в каждой программе.

## Литералы

```js
const key = 'dyn';
const o = {
  a: 1,
  'b-c': 2,
  [key + '1']: 3,
  f() { return 1 },
  get g() { return 'getter' },
  set s(v) { this._s = v },
};
o.s = 9;
console.log(o['b-c'], o.g, Object.keys(o));
const x = 1, y = 2;
console.log({ x, y });
```

```text
2 getter [ 'a', 'b-c', 'dyn1', 'f', 'g', 's', '_s' ]
{ x: 1, y: 2 }
```

- Ключи, которые не являются допустимым именем (`'b-c'`), записывают в кавычках и читают через `o['b-c']`.
- `[key + '1']` — **вычисляемый ключ**: выражение в скобках даёт имя свойства (`dyn1`).
- `{ x, y }` — сокращённая запись для `{ x: x, y: y }`; `f() {}` — сокращённая запись метода.
- `get`/`set` задают свойства-аксессоры. Присваивание `o.s = 9` вызвало сеттер, который создал поле `_s`; `g` и `s` в `console.log(o)` печатаются как `[Getter]` и `[Setter]`.

## Доступ, проверка и удаление

```js
const o = { a: 1 };
console.log('a' in o, 'toString' in o, Object.hasOwn(o, 'toString'), o.nope, delete o.a, 'a' in o);
```

```text
true true false undefined true false
```

- Чтение несуществующего свойства возвращает `undefined` (не ошибку).
- `'toString' in o` — `true`: оператор `in` смотрит и цепочку прототипов; `Object.hasOwn(o, k)` проверяет только собственные свойства.
- `delete o.a` удаляет свойство и возвращает `true`.
- Чтение свойства у `undefined` или `null` — ошибка; безопасно: `o?.a?.b` ([модуль 02](../02-types-and-values/basics.ru.md#--и-)).

## Ключи и их порядок

```js
console.log(Object.keys({ b: 1, 2: 1, a: 1, 1: 1, [Symbol('s')]: 1 }));
const o = {}; o[1] = 'a'; o['1'] = 'b'; o[{}] = 'c'; o[[1, 2]] = 'd';
console.log(Object.keys(o), o[1]);
```

```text
[ '1', '2', 'b', 'a' ]
[ '1', '[object Object]', '1,2' ] b
```

- Ключи всегда строки (или символы): `o[1]` и `o['1']` — одно свойство; объект как ключ превращается в `'[object Object]'`, массив — в `'1,2'`.
- Порядок перечисления: сначала ключи-«индексы» (`'1'`, `'2'`) по возрастанию, затем остальные строки в порядке добавления; символы не попадают в `Object.keys`.

## Перечисление и преобразования

```js
console.log(Object.entries({ a: 1, b: 2 }), Object.fromEntries([['a', 1], ['b', 2]]));
console.log(Object.values({ a: 1, b: 2 }), Object.keys('ab'), Object.entries([7, 8]));
console.log(Object.groupBy([1, 2, 3, 4], n => (n % 2 ? 'odd' : 'even')));
```

```text
[ [ 'a', 1 ], [ 'b', 2 ] ] { a: 1, b: 2 }
[ 1, 2 ] [ '0', '1' ] [ [ '0', 7 ], [ '1', 8 ] ]
[Object: null prototype] { odd: [ 1, 3 ], even: [ 2, 4 ] }
```

- `Object.keys`, `Object.values`, `Object.entries` возвращают массивы собственных перечисляемых свойств; `Object.fromEntries` собирает объект из пар (обратная операция к `entries`).
- Для строк и массивов ключи — индексы (`'0'`, `'1'`).
- `Object.groupBy` группирует элементы по ключу; результат — объект без прототипа (`[Object: null prototype]`).

## Копирование: поверхностное

```js
const orig = { n: { v: 1 }, k: 1 };
const sp = { ...orig, k: 2 };
sp.n.v = 99;
console.log(orig.n.v, orig.k, sp.k);
console.log(Object.assign({}, { a: 1 }, { a: 2, b: 3 }), { ...null, ...undefined, ...'ab', ...[9] });
```

```text
99 1 2
{ a: 2, b: 3 } { '0': 9, '1': 'b' }
```

- `{ ...orig }` и `Object.assign({}, orig)` копируют собственные перечисляемые свойства **одним уровнем**: вложенный объект `n` остался общим (`orig.n.v` стал `99`).
- Поздние источники перезаписывают ранние (`a: 2`).
- `...null` и `...undefined` игнорируются; строка и массив разворачиваются в индексы.

Глубокие копии — в [продвинутой теории](advanced.ru.md#глубокое-копирование).

## Деструктуризация

```js
const { a: aa, b: { c: cc = 5 } = {}, ...restObj } = { a: 1, d: 4, e: 5 };
console.log(aa, cc, restObj);
const [p0, , p2 = 'dflt', ...pr] = [1, 2, undefined, 4, 5];
console.log(p0, p2, pr);
function fn({ x = 1, y } = {}) { return [x, y]; }
console.log(fn(), fn({ y: 2 }));
let sa = 1, sb = 2; [sa, sb] = [sb, sa];
console.log(sa, sb);
try { const { z } = null; } catch (e) { console.log(e.name + ': ' + e.message); }
```

```text
1 5 { d: 4, e: 5 }
1 dflt [ 4, 5 ]
[ 1, undefined ] [ 1, 2 ]
2 1
TypeError: Cannot destructure property 'z' of 'null' as it is null.
```

- `{ a: aa }` читает поле `a` в переменную `aa`; вложенный шаблон `b: { c: cc = 5 } = {}` достаёт `c` и подставляет умолчания, если значения нет.
- `...restObj` собирает остальные поля в новый объект; `...pr` — остаток массива.
- Пропуск элемента — запятая (`[p0, , p2]`); значение по умолчанию срабатывает на `undefined`.
- Параметр можно деструктурировать прямо в сигнатуре; `= {}` делает аргумент необязательным.
- Обмен переменных: `[sa, sb] = [sb, sa]`.
- Деструктуризация `null`/`undefined` — `TypeError`.

## Прототипы: основы

У каждого объекта есть внутренняя ссылка на прототип. Свойство ищется у объекта, затем у прототипа, затем у прототипа прототипа — до `null`:

```js
const proto = { hello() { return 'hi ' + this.name } };
const child = Object.create(proto);
child.name = 'c';
console.log(child.hello(), Object.getPrototypeOf(child) === proto, proto.isPrototypeOf(child));
console.log(Object.keys(child), child.hasOwnProperty('hello'));
const fi = Object.create({ inherited: 1 }); fi.own = 2;
const keys = []; for (const k in fi) keys.push(k);
console.log(keys, Object.keys(fi));
```

```text
hi c true true
[ 'name' ] false
[ 'own', 'inherited' ] [ 'own' ]
```

- `Object.create(proto)` создаёт объект с заданным прототипом; `hello` найден у прототипа, но не является собственным свойством `child`.
- `for...in` перечисляет и унаследованные перечисляемые свойства, `Object.keys` — только собственные. Чаще нужен `Object.keys`/`entries`.
- Запись всегда создаёт собственное свойство, не изменяя прототип:

```js
const base = { v: 1 }; const der = Object.create(base);
der.v = 2; console.log(base.v, der.v);
delete der.v; console.log(der.v);
```

```text
1 2
1
```

После `delete der.v` собственное свойство исчезло, и снова виден прототипный `v`. Подробности и подводные камни — в [продвинутой теории](advanced.ru.md#ловушки-прототипов).

## Аналогия: карточка товара и справочник

Объект — карточка товара: набор полей «имя — значение». Если нужного поля на карточке нет, поиск не заканчивается, а переходит к карточке «по ссылке», которая указана сверху (прототип), и дальше по цепочке, пока не найдётся поле или цепочка не закончится. Копия карточки, сделанная ксероксом (`{...obj}`), копирует только верхний слой: вложенные папки остаются теми же самыми, на которые ссылаются обе карточки.

```mermaid
flowchart LR
    M["mug: name, price"] -->|"[[Prototype]]"| P["proto: vat, describe"]
    P -->|"[[Prototype]]"| O["Object.prototype"]
    O -->|"[[Prototype]]"| N["null"]
```

## Сценарий: карточка товара: копирование, разбор и наследование

Файл `product.js` работает с описанием товара: копирует его двумя способами, проверяет порядок ключей, разбирает деструктуризацией, создаёт объект с прототипом и сравнивает собственные и унаследованные свойства, затем показывает дескрипторы и то, что теряет `JSON.stringify`:

```js
// Objects: literals, copying, destructuring, prototypes.
const base = { sku: 'A-1', name: 'Mug', price: 1200, tags: ['kitchen'], stock: { eu: 5 } };

// spread makes a SHALLOW copy: nested objects are shared
const copy = { ...base, price: 1000 };
copy.tags.push('sale');
copy.stock.eu = 0;
console.log(base.price, copy.price, base.tags, base.stock);

// structuredClone copies deeply
const deep = structuredClone(base);
deep.tags.push('deep');
console.log(base.tags, deep.tags);

// key order: integer-like keys first (ascending), then strings in insertion order
const byId = { b: 1, 10: 'x', a: 2, 2: 'y' };
console.log(Object.keys(byId));

// destructuring: rename, defaults, rest
const { sku: id, discount = 0, ...rest } = base;
console.log(id, discount, Object.keys(rest));
const [first, , third = 'none'] = ['x', 'y'];
console.log(first, third);

// own vs inherited properties
const proto = { vat: 0.2, describe() { return `${this.name} (${this.price})`; } };
const mug = Object.create(proto, {});
mug.name = 'Mug'; mug.price = 1200;
console.log(mug.describe(), mug.vat, Object.hasOwn(mug, 'vat'), 'vat' in mug, Object.keys(mug));
for (const k in mug) console.log('for...in sees:', k);
console.log(Object.getPrototypeOf(mug) === proto, Object.getPrototypeOf(proto) === Object.prototype);

// property descriptors and freezing
const locked = Object.defineProperty({ price: 1 }, 'id', { value: 7, enumerable: false });
console.log(Object.keys(locked), locked.id, JSON.stringify(locked), Object.getOwnPropertyDescriptor(locked, 'id').writable);

// JSON drops undefined, functions and Dates become strings
console.log(JSON.stringify({ a: undefined, f() {}, d: new Date(0), n: null, nan: NaN }));

// optional chaining on missing nested data
const order = { customer: { address: null } };
console.log(order.customer.address?.city ?? 'unknown city', order.shipping?.method ?? 'pickup');
```

```text
1200 1000 [ 'kitchen', 'sale' ] { eu: 0 }
[ 'kitchen', 'sale' ] [ 'kitchen', 'sale', 'deep' ]
[ '2', '10', 'b', 'a' ]
A-1 0 [ 'name', 'price', 'tags', 'stock' ]
x none
Mug (1200) 0.2 false true [ 'name', 'price' ]
for...in sees: name
for...in sees: price
for...in sees: vat
for...in sees: describe
true true
[ 'price' ] 7 {"price":1} false
{"d":"1970-01-01T00:00:00.000Z","n":null,"nan":null}
unknown city pickup
```

### Разбор

- `{ ...base, price: 1000 }` создаёт новый объект с новой ценой, и `base.price` остаётся `1200`. Но `tags` и `stock` в копии указывают на те же массив и объект: после `copy.tags.push('sale')` и `copy.stock.eu = 0` изменился оригинал (`[ 'kitchen', 'sale' ]`, `{ eu: 0 }`). Spread копирует только верхний уровень.
- `structuredClone` копирует глубоко: после `deep.tags.push('deep')` оригинал не изменился. Он не умеет копировать функции (бросает ошибку) и теряет прототипы: для данных годится, для объектов с методами нет.
- Порядок ключей: целочисленные ключи идут первыми по возрастанию (`'2'`, `'10'`), затем строковые в порядке добавления (`'b'`, `'a'`). Полагаться на порядок для нечисловых ключей можно, для числовых — нет.
- Деструктуризация `{ sku: id, discount = 0, ...rest }` переименовывает `sku` в `id`, задаёт значение по умолчанию для отсутствующего `discount` и собирает остальные поля в `rest` (без `sku`). Для массива `[first, , third = 'none']` пропуск запятой пропускает элемент, а `third` получает значение по умолчанию, потому что третьего элемента нет.
- `mug` не содержит `vat` и `describe`, но `mug.vat` равно `0.2`, а `mug.describe()` работает: поиск идёт по цепочке прототипов. `Object.hasOwn(mug, 'vat')` ложно (свойство не собственное), оператор `in` истинен (он ищет и в цепочке), `Object.keys` показывает только собственные перечисляемые свойства, а `for...in` обходит и унаследованные, поэтому он выводит `vat` и `describe`. Для обхода собственных свойств берут `Object.keys`/`Object.entries`.
- Свойство `id` с `enumerable: false` не попадает ни в `Object.keys`, ни в `JSON.stringify`, хотя читается (`7`). Дескриптор показывает `writable: false` (по умолчанию для `defineProperty` флаги ложны). `JSON.stringify` отбрасывает `undefined` и функции, превращает `Date` в строку ISO, а `NaN` в `null`: обратного преобразования без потерь нет.
- `order.customer.address?.city` не падает на `null`, а `??` подставляет значение по умолчанию; `order.shipping?.method` безопасен, даже когда `shipping` не существует.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| поверхностная копия | `{ ...obj }`, `Object.assign` | быстро, один уровень |
| глубокая копия данных | `structuredClone` | вложенные массивы и объекты |
| проверить собственное свойство | `Object.hasOwn(o, k)` | `in` смотрит и прототипы |
| обойти свойства | `Object.entries(o)` | только собственные |
| «словарь» с произвольными ключами | `Map` ([модуль 07](../07-arrays-and-collections/basics.ru.md)) | порядок и любые ключи |
| общие методы для многих объектов | класс или прототип | один экземпляр метода |
| сериализация | `JSON.stringify` | зная, что теряется |

Сравнение: в Python объект — словарь атрибутов, а копирование делают `copy.copy` и `copy.deepcopy` ([Python: структуры данных](../../../python/modules/02-types-and-data-structures/basics.ru.md)); в C# для неизменяемых «карточек» есть записи (`record`) с оператором `with`, который делает такую же поверхностную копию. Прототипное наследование JavaScript отличается от классового: объект наследует от другого объекта, а не от класса, хотя синтаксис `class` ([модуль 06](../06-classes/basics.ru.md)) скрывает это.

## Попробуйте сами

1. Что выведет `Object.entries({ b: 1, 1: 2 })`?
2. Замените в `copy` значение `stock` на `{ ...base.stock }`. Изменится ли `base.stock.eu`?
3. Что вернёт `mug.hasOwnProperty('describe')` и что `JSON.stringify(mug)`?

<details>
<summary>Ответы</summary>

1. `[ [ '1', 2 ], [ 'b', 1 ] ]`: целочисленный ключ идёт первым, значения сохраняются.
2. Нет: теперь `stock` в копии — отдельный объект. Но `tags` по-прежнему общий, пока его тоже не скопировать (`[...base.tags]`).
3. `false`: `describe` лежит в прототипе. `JSON.stringify(mug)` вернёт `{"name":"Mug","price":1200}` — только собственные перечисляемые свойства.

</details>

## Ошибки новичка

- ❌ `{ ...o }` как глубокая копия → ✅ `structuredClone(o)`.
- ❌ `'x' in o` как проверка собственного поля → ✅ `Object.hasOwn(o, 'x')`.
- ❌ Читать вложенное поле у `undefined` → ✅ `o?.a?.b`.
- ❌ Использовать объект как ключ объекта → ✅ `Map`.
- ❌ Деструктурировать значение, которое может быть `null`, без значения по умолчанию → ✅ `= {}`.
- ❌ Ждать порядка добавления для числовых ключей → ✅ числовые ключи идут по возрастанию.

## Итоги

- Объект — набор свойств; поиск имени идёт по собственным свойствам и вверх по цепочке прототипов.
- Spread и `Object.assign` копируют один уровень; для вложенных данных нужен `structuredClone` или явное копирование.
- Деструктуризация переименовывает, задаёт значения по умолчанию и собирает остаток через `...rest`.
- Собственные свойства проверяют `Object.hasOwn`, перебирают `Object.entries`; `for...in` захватывает и унаследованные.
- `JSON.stringify` теряет `undefined`, функции и прототипы.

**Дальше:** в сценарии метод `describe` лежал в прототипе, и `Object.create` пришлось вызывать вручную. Как тот же механизм оформляет синтаксис `class` с конструкторами, приватными полями и наследованием, объясняет [модуль 06](../06-classes/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — дескрипторы, `freeze`, глубокое копирование, ловушки прототипов
- Ранее: [04 · Функции](../04-functions/overview.ru.md) (конструкторы и `new`)
- Классы поверх прототипов: [модуль 06 дорожной карты](../06-classes/overview.ru.md) [трека](../../overview.ru.md)

## Источники

- [MDN: Working with objects](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Working_with_objects)
- [MDN: Inheritance and the prototype chain](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Inheritance_and_the_prototype_chain)
- [MDN: Destructuring](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Destructuring)
- [MDN: Spread syntax](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/Spread_syntax)
- [MDN: Object](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Object)
