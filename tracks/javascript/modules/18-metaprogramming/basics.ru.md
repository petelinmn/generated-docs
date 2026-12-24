---
title: "Метапрограммирование: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 18-metaprogramming
part: 3
tags: [symbol, property-descriptor, proxy, reflect, tagged-template, string-raw]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Метапрограммирование: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md), [06 · Классы](../06-classes/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Метапрограммирование — это код, который меняет или перехватывает поведение другого кода: проверяет запись свойств, скрывает поля, подменяет преобразование в строку, разбирает шаблоны. Модуль показывает символы, дескрипторы свойств, `Proxy`, `Reflect` и шаблонные теги на примере строки заказа с проверкой полей. Основа — объекты и прототипы из [модуля 05](../05-objects-and-prototypes/basics.ru.md) и классы из [модуля 06](../06-classes/basics.ru.md): здесь внутренние операции этих объектов (чтение, запись, `instanceof`) становятся настраиваемыми.

К концу модуля читатель умеет:

- создавать символы и использовать известные символы (`Symbol.toPrimitive`, `Symbol.toStringTag`);
- задавать свойства через дескрипторы: только для чтения, скрытые, геттеры;
- писать `Proxy` с ловушками `get`, `set`, `has`, `ownKeys` и вызывать `Reflect`;
- писать шаблонный тег, отделяющий данные от текста.

Все примеры запускались на Node.js 24.15 в файле ES-модуля (код модуля выполняется в строгом режиме).

## Зачем это нужно

Это инструменты, на которых построены фреймворки: реактивность (Vue), валидация, ORM-сущности, шаблонизаторы. Понимание помогает читать их код и не «ломать» их неожиданным поведением.

## Символы

`Symbol` — примитив, значение которого **уникально**:

```js
const s1 = Symbol('desc'), s2 = Symbol('desc');
console.log(s1 === s2, s1.toString(), s1.description, typeof s1, Symbol.for('k') === Symbol.for('k'), Symbol.keyFor(Symbol.for('k')), Symbol.keyFor(s1));
const o = { [s1]: 1, regular: 2 };
console.log(Object.keys(o), JSON.stringify(o), Object.getOwnPropertySymbols(o).length, Reflect.ownKeys(o).length, s1 in o);
try { s1 + '' } catch (e) { console.log(e.name + ': ' + e.message) } console.log(String(s1), `${s1.description}`);
```

```text
false Symbol(desc) desc symbol true k undefined
[ 'regular' ] {"regular":2} 1 2 true
TypeError: Cannot convert a Symbol value to a string
Symbol(desc) desc
```

- Два `Symbol('desc')` **различны**: описание — только подпись для отладки.
- `Symbol.for(ключ)` берёт символ из глобального реестра (одинаков в разных местах), `Symbol.keyFor` возвращает ключ; у обычного символа — `undefined`.
- Символ как ключ свойства **не попадает** в `Object.keys`, `for...in` и `JSON.stringify`, но виден через `Object.getOwnPropertySymbols` и `Reflect.ownKeys`.
- Неявное преобразование в строку запрещено (`TypeError`): нужен `String(s)` или `s.description`.
- Символы удобны для «скрытых» ключей и для расширения объектов без конфликтов имён.

## Дескрипторы свойств

У каждого свойства есть дескриптор: `value`, `writable`, `enumerable`, `configurable` или пара `get`/`set`:

```js
const d = {};
Object.defineProperty(d, 'hidden', { value: 1, enumerable: false });
console.log(Object.keys(d), d.hidden, Object.getOwnPropertyDescriptor(d, 'hidden'));
const withGetter = { get now() { return 'computed' } };
console.log(Object.getOwnPropertyDescriptor(withGetter, 'now').get.name, Object.entries(Object.getOwnPropertyDescriptors(withGetter)).length);
```

```text
[] 1 { value: 1, writable: false, enumerable: false, configurable: false }
get now 1
```

- `defineProperty` по умолчанию создаёт свойство **неизменяемым, неперечисляемым и неконфигурируемым** (все флаги `false`): оно скрыто от `Object.keys`, но читается.
- Геттер и сеттер хранятся в дескрипторе (`get`, `set`); `Object.getOwnPropertyDescriptors` отдаёт дескрипторы всех свойств (см. [модуль 05](../05-objects-and-prototypes/overview.ru.md)).

## Proxy: перехват операций

`Proxy` оборачивает **цель** (target) и **обработчик** (handler) с ловушками (traps):

```js
const target = { a: 1, b: 2 };
const log = [];
const p = new Proxy(target, {
  get(t, k, r) { log.push('get ' + String(k)); return Reflect.get(t, k, r); },
  set(t, k, v, r) { log.push('set ' + k); return Reflect.set(t, k, v, r); },
  has(t, k) { log.push('has ' + k); return k in t; },
  deleteProperty(t, k) { log.push('delete ' + k); return Reflect.deleteProperty(t, k); },
  ownKeys(t) { log.push('ownKeys'); return Reflect.ownKeys(t); },
});
p.a; p.c = 3; 'a' in p; delete p.b; Object.keys(p); JSON.stringify(p); for (const k in p) { }
console.log(log);
```

```text
[
  'get a',   'set c',
  'has a',   'delete b',
  'ownKeys', 'get toJSON',
  'ownKeys', 'get a',
  'get c',   'ownKeys'
]
```

Каждая операция вызвала свою ловушку: `p.a` — `get`, `p.c = 3` — `set`, `'a' in p` — `has`, `delete` — `deleteProperty`, `Object.keys` — `ownKeys`. `JSON.stringify` последовательно запросил `toJSON`, ключи, значения `a` и `c`, а `for...in` — `ownKeys`.

**Проверка значений при записи:**

```js
const validated = new Proxy({}, { set(t, k, v) { if (k === 'age' && !Number.isInteger(v)) throw new TypeError('age must be an integer'); t[k] = v; return true; } });
validated.age = 5; try { validated.age = 'x' } catch (e) { console.log(e.message) } console.log(validated.age);
```

```text
age must be an integer
5
```

Ловушка `set` **должна вернуть `true`**, если запись разрешена. Если вернуть `false`, в строгом режиме будет `TypeError: 'set' on proxy: trap returned falsish for property 'x'` (в опыте; в ES-модулях код всегда строгий); в нестрогом запись молча игнорируется (в опыте в CommonJS `'y' in ro` — `false`).

## Reflect

`Reflect` — набор функций с теми же именами, что и ловушки; они выполняют **обычную** операцию:

```js
console.log(Reflect.ownKeys({ b: 1, [Symbol('s')]: 2, 1: 0 }), Reflect.has({ a: 1 }, 'a'), Reflect.getPrototypeOf([]) === Array.prototype, Reflect.defineProperty({}, 'x', { value: 1 }), Reflect.construct(Date, [0]).getTime(), Reflect.apply(Math.max, null, [1, 3, 2]));
console.log(Reflect.set(Object.freeze({ a: 1 }), 'a', 2), Reflect.deleteProperty(Object.freeze({ a: 1 }), 'a'));
```

```text
[ '1', 'b', Symbol(s) ] true true true 0 3
false false
```

- `Reflect.ownKeys` возвращает **все** собственные ключи: сначала целочисленные (`'1'`), затем строки, затем символы.
- В отличие от операторов, `Reflect.set` и `Reflect.deleteProperty` **возвращают `false`** вместо исключения, если операция не удалась (замороженный объект).
- В ловушках используйте `Reflect.*` для действия по умолчанию: так сохраняется правильный `receiver` и поведение геттеров.

## Теговые шаблонные строки

Функция перед шаблонной строкой получает **части** и **значения** отдельно:

```js
function tag(strings, ...vals) { return { strings: [...strings], raw: strings.raw, vals, isArr: Array.isArray(strings), frozen: Object.isFrozen(strings) }; }
console.log(tag`a${1}b${2}c\n`);
const html = (s, ...v) => s.reduce((acc, str, i) => acc + str + (i < v.length ? String(v[i]).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]) : ''), '');
console.log(html`<p>${'<script>alert(1)</script>'}</p>`);
console.log(String.raw`C:\new\table${1}`);
```

```text
{
  strings: [ 'a', 'b', 'c\n' ],
  raw: [ 'a', 'b', 'c\\n' ],
  vals: [ 1, 2 ],
  isArr: true,
  frozen: true
}
<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>
C:\new\table1
```

- `strings` — массив неизменяемых строковых частей, `strings.raw` — те же части **без обработки escape-последовательностей** (`'c\\n'`), `vals` — подставленные значения.
- Тег-функция может вернуть **что угодно**, не только строку: так делают шаблонизаторы, запросы к БД с параметрами, локализацию.
- `html` выше экранирует подставленные значения: `<script>` превратился в текст. Так теговые шаблоны защищают от инъекций.
- `String.raw` — встроенный тег: `\n` остаётся двумя символами (удобно для путей и регулярных выражений).

## Аналогия: вахтёр на входе

Обычный объект — комната без двери: заходи и бери что хочешь. `Proxy` — вахтёр у двери: каждое чтение, запись и вопрос «есть ли у вас…» проходят через него, и он решает — пропустить, отклонить или ответить иначе. `Reflect` — это «стандартный порядок» работы вахтёра: когда нечего менять, он пропускает, как делала бы сама комната. Символ — уникальный ключ-карточка, которую нельзя случайно воспроизвести. Дескриптор — табличка на мебели: «не двигать», «не показывать».

```mermaid
flowchart LR
    C["line.qty = '3'"] --> P["Proxy: set trap"]
    P -->|"typeof is not number"| E["TypeError"]
    C2["line.qty = 2"] --> P
    P -->|"ok"| R["Reflect.set(target, key, value)"]
    R --> T["target object"]
```

## Сценарий: строка заказа с проверкой полей

В `meta.js` объект строки заказа оборачивается в `Proxy`, который проверяет типы при записи, отказывает на неизвестных полях и скрывает поля с подчёркиванием. Затем показаны наблюдаемый объект, символы и `Symbol.toPrimitive`, дескрипторы, шаблонный тег `sql` и `Reflect`:

```js
// Metaprogramming: Proxy validation, symbols, descriptors and tagged templates.

// 1. Proxy: validate writes, give defaults, hide private keys
const schema = { qty: 'number', sku: 'string' };
function validated(target) {
  return new Proxy(target, {
    set(obj, key, value, receiver) {
      if (!(key in schema)) throw new TypeError(`unknown field: ${String(key)}`);
      if (typeof value !== schema[key]) throw new TypeError(`${key} must be ${schema[key]}, got ${typeof value}`);
      return Reflect.set(obj, key, value, receiver);
    },
    get(obj, key, receiver) {
      return key in obj ? Reflect.get(obj, key, receiver) : undefined;
    },
    has(obj, key) { return !String(key).startsWith('_') && key in obj; },
    ownKeys(obj) { return Reflect.ownKeys(obj).filter((k) => !String(k).startsWith('_')); },
  });
}
const line = validated({ _internalId: 7 });
line.qty = 2; line.sku = 'A-1';
console.log(line.qty, line.sku, line.missing, '_internalId' in line, Object.keys(line));
for (const bad of [() => { line.qty = '3'; }, () => { line.color = 'red'; }]) {
  try { bad(); } catch (e) { console.log(e.message); }
}

// 2. an observable object: log every change
const log = [];
const watched = new Proxy({ total: 0 }, { set(o, k, v) { log.push(`${k}: ${o[k]} -> ${v}`); o[k] = v; return true; } });
watched.total += 100; watched.total += 50;
console.log(log);

// 3. symbols: unique keys and well-known hooks
const id = Symbol('id');
console.log(Symbol('id') === Symbol('id'), typeof id, id.description, Symbol.for('app') === Symbol.for('app'));
class Money {
  constructor(c) { this.c = c; this[id] = 'secret'; }
  [Symbol.toPrimitive](hint) { return hint === 'string' ? `${this.c / 100} EUR` : this.c; }
  get [Symbol.toStringTag]() { return 'Money'; }
  static [Symbol.hasInstance](x) { return typeof x?.c === 'number'; }
}
const m = new Money(1250);
console.log(`${m}`, m + 1, m * 2, String(Object.prototype.toString.call(m)), Object.keys(m), JSON.stringify(m), ({ c: 1 }) instanceof Money);

// 4. descriptors
const product = {};
Object.defineProperty(product, 'sku', { value: 'A-1', enumerable: true });          // read-only
Object.defineProperty(product, 'price', { get() { return 1200; }, enumerable: true });
try { product.sku = 'B-2'; } catch (e) { console.log(e.name + ':', e.message); }
console.log(Object.getOwnPropertyDescriptor(product, 'sku'), Object.getOwnPropertyDescriptor(product, 'price').set);
const sealed = Object.seal({ a: 1 }); sealed.a = 2;
try { sealed.b = 3; } catch (e) { console.log(e.message); }
console.log(Object.isSealed(sealed), Object.isFrozen(sealed));

// 5. tagged templates: safe SQL-like queries
function sql(strings, ...values) {
  return { text: strings.reduce((acc, s, i) => acc + '$' + i + s), values };
}
const userInput = "x'; DROP TABLE orders; --";
console.log(sql`SELECT * FROM orders WHERE sku = ${userInput} AND qty > ${5}`);

// 6. Reflect
console.log(Reflect.has({ a: 1 }, 'a'), Reflect.ownKeys({ b: 1, [id]: 2 }), Reflect.getPrototypeOf([]) === Array.prototype, Reflect.defineProperty(Object.freeze({}), 'x', { value: 1 }));
```

```text
2 A-1 undefined false [ 'qty', 'sku' ]
qty must be number, got string
unknown field: color
[ 'total: 0 -> 100', 'total: 100 -> 150' ]
false symbol id true
12.5 EUR 1251 2500 [object Money] [ 'c' ] {"c":1250} true
TypeError: Cannot assign to read only property 'sku' of object '#<Object>'
{
  value: 'A-1',
  writable: false,
  enumerable: true,
  configurable: false
} undefined
Cannot add property b, object is not extensible
true false
{
  text: 'SELECT * FROM orders WHERE sku = $1 AND qty > $2',
  values: [ "x'; DROP TABLE orders; --", 5 ]
}
true [ 'b', Symbol(id) ] true false
```

### Разбор

- Ловушка `set` вызывается при каждой записи: для `line.qty = '3'` тип не совпал со схемой, и запись отклонена с понятным сообщением; для неизвестного поля `color` тоже ошибка. Допустимое значение передаётся дальше через `Reflect.set(obj, key, value, receiver)`: так сохраняется стандартное поведение (геттеры, прототипы). Ловушка должна вернуть истину при успехе; в строгом режиме `false` превращается в `TypeError`.
- Ловушки `has` и `ownKeys` скрывают поле `_internalId`: оператор `in` и `Object.keys` его не видят (`false`, `[ 'qty', 'sku' ]`). `get` возвращает `undefined` для отсутствующего поля. Это обёртка для проверки, значений по умолчанию, журналирования и ленивой загрузки; на Proxy построены реактивность во фреймворках и защитные оболочки. Цена — накладные расходы на каждую операцию, поэтому в горячем коде Proxy используют осторожно.
- Наблюдаемый объект записывает каждое изменение (`total: 0 -> 100`, `total: 100 -> 150`): ловушка `set` видит старое и новое значение. Так устроены «реактивные» хранилища состояния.
- Два символа `Symbol('id')` не равны, потому что каждый уникален (`description` — только подпись), а `Symbol.for('app')` возвращает один и тот же символ из глобального реестра. Свойство с символьным ключом не попадает в `Object.keys` и `JSON.stringify`, поэтому служит для служебных данных. Известные символы настраивают встроенные операции: `Symbol.toPrimitive` задаёт преобразование (`${m}` даёт `12.5 EUR`, а `m + 1` — `1251`), `Symbol.toStringTag` — результат `Object.prototype.toString` (`[object Money]`), `Symbol.hasInstance` — поведение `instanceof` (даже обычный `{ c: 1 }` проходит как `Money`, что показывает, как легко этим злоупотребить).
- Дескриптор `Object.defineProperty(product, 'sku', { value: 'A-1', enumerable: true })` создаёт свойство только для чтения (по умолчанию `writable: false`, `configurable: false`): присваивание в строгом режиме бросает `TypeError`. Геттер без сеттера (`price`) тоже нельзя присвоить. `Object.seal` запрещает добавлять и удалять свойства, но разрешает менять значения, а `Object.freeze` запрещает и это (`isSealed` истинно, `isFrozen` ложно).
- Шаблонный тег `sql` получает отдельно куски текста и значения: из `` sql`... ${userInput} ...` `` получается запрос с заполнителями `$1`, `$2` и массив значений, а зловредная строка остаётся данными и не становится частью SQL. Этот приём лежит в основе параметризованных запросов и безопасных шаблонов ([модуль 20](../20-security/basics.ru.md)). `Reflect` даёт функциональные версии операций: `Reflect.has`, `Reflect.ownKeys` (видит и символы), а `Reflect.defineProperty` возвращает `false` вместо исключения.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| уникальный служебный ключ | `Symbol()` | не конфликтует и скрыт |
| настроить `+`, шаблонную строку, `instanceof` | известные символы | встроенные хуки |
| свойство только для чтения или скрытое | `defineProperty` | флаги дескриптора |
| проверка, значения по умолчанию, журнал | `Proxy` | единое место |
| стандартное поведение внутри ловушки | `Reflect.*` | меньше ошибок |
| отделить данные от текста | шаблонный тег | защита от инъекций |
| запретить изменения целиком | `Object.freeze` | неизменяемость |
| обычная проверка полей в одном месте | функция или класс | проще, чем Proxy |

Сравнение: в Python похожие хуки — методы `__getattr__`, `__setattr__`, `__str__` и дескрипторы ([Python: модель данных](../../../python/modules/17-data-model-internals/basics.ru.md)); в C# для перехвата нужны динамические прокси и рефлексия, часто через библиотеки. `Proxy` в JavaScript встроен в язык и работает на уровне любого объекта, но делает код неочевидным: прежде чем писать Proxy, стоит проверить, хватит ли обычной функции или класса. [TypeScript](../../../typescript/overview.ru.md) не описывает поведение Proxy в типах, поэтому проверки внутри ловушек остаются на программисте.

## Попробуйте сами

1. Что произойдёт, если в ловушке `set` вернуть `undefined` вместо `Reflect.set(...)`?
2. Как сделать так, чтобы `Object.keys(m)` показывал поле с символьным ключом? Подойдёт ли `Object.getOwnPropertySymbols`?
3. Почему `Object.freeze(arr)` не мешает менять объекты внутри массива?

<details>
<summary>Ответы</summary>

1. В строгом режиме запись вызовет `TypeError: 'set' on proxy: trap returned falsish for property 'qty'`, и значение не сохранится: ловушка должна вернуть истину при успехе.
2. `Object.keys` возвращает только строковые ключи, символы он не покажет никогда. Символы возвращают `Object.getOwnPropertySymbols(m)` или `Reflect.ownKeys(m)`.
3. `freeze` поверхностный: он запрещает менять сам массив (добавлять, заменять элементы), но объекты внутри остаются изменяемыми; для вложенности нужна рекурсивная заморозка.

</details>

## Ошибки новичков

- ❌ Считать два `Symbol('x')` одним значением → ✅ для общего символа `Symbol.for`.
- ❌ Склеивать символ со строкой → ✅ `String(s)` или `s.description`.
- ❌ Ловушка `set` без `return true` → ✅ верните `true` (в строгом режиме иначе `TypeError`).
- ❌ Действие по умолчанию через прямой доступ `t[k]` → ✅ `Reflect.get/set` с `receiver`.
- ❌ Ожидать `Object.keys` символьные ключи → ✅ `Object.getOwnPropertySymbols` или `Reflect.ownKeys`.
- ❌ Подставлять пользовательские данные в шаблон без тега → ✅ тег с экранированием.

## Итоги

- Символ — уникальное значение-ключ; известные символы настраивают встроенные операции.
- Дескрипторы задают `writable`, `enumerable`, `configurable`, геттеры и сеттеры; `seal` и `freeze` ограничивают объект целиком.
- `Proxy` перехватывает операции над объектом; `Reflect` выполняет их стандартным образом.
- Ловушка `set` обязана вернуть истину; Proxy добавляет накладные расходы и неочевидность.
- Шаблонные теги получают текст и значения отдельно — основа безопасных запросов.

**Дальше:** перехваты `Proxy` и лишние копии заметно влияют на скорость и память. Как измерять производительность, находить утечки и ускорять код, объясняет [модуль 19](../19-performance-and-memory/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — известные символы, инварианты, реактивность, слабые ссылки
- Ранее: [05 · Объекты и прототипы](../05-objects-and-prototypes/advanced.ru.md)

## Источники

- [MDN: Symbol](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Symbol)
- [MDN: Object.defineProperty](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Object/defineProperty)
- [MDN: Proxy](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Proxy)
- [MDN: Reflect](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Reflect)
- [MDN: Template literals](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Template_literals#tagged_templates)
