---
title: "Итераторы и генераторы: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 11-iterators-and-generators
part: 2
tags: [iterator, iterable, for-of, spread, generator, yield, lazy-evaluation]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Итераторы и генераторы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md), [10 · Замыкания и функциональный стиль](../10-closures-and-functional/overview.ru.md) · **Время:** ~2.5 ч

Все примеры запускались на Node.js 24.15; файлы лежат рядом с `package.json` (`{"type": "module"}`).

## О чём этот модуль

Цикл `for...of`, расширение `[...x]`, деструктуризация массивов и `Map` работают с одним общим протоколом — итерацией. Модуль объясняет этот протокол, генераторы (`function*`), ленивые последовательности и вспомогательные методы итераторов на примере постраничного чтения заказов. Массивы, `Map` и `Set` из [модуля 07](../07-arrays-and-collections/basics.ru.md) — готовые итерируемые объекты, а функции из [модуля 10](../10-closures-and-functional/basics.ru.md) строят цепочки; генератор объединяет оба подхода и сохраняет своё состояние между обращениями.

К концу модуля читатель умеет:

- объяснить протокол `Symbol.iterator`, `next()` и `done`;
- писать генераторы и делегировать другим через `yield*`;
- читать данные лениво и останавливаться, когда результат найден;
- делать свой класс итерируемым и использовать `take`, `map`, `filter` итераторов.

## Зачем это нужно

Перебор значений встречается везде: массивы, строки, `Map`, `Set`, результаты запросов. Протокол итерации даёт единый способ перебирать любые источники и позволяет описывать свои. Генераторы дают ленивые последовательности, в том числе бесконечные.

## Протокол итерации

Итератор — объект с методом `next()`, возвращающим `{ value, done }`. Итерируемый объект — тот, у кого есть метод `[Symbol.iterator]()`, возвращающий итератор:

```js
const it = [10, 20][Symbol.iterator]();
console.log(it.next(), it.next(), it.next(), typeof it[Symbol.iterator], it[Symbol.iterator]() === it);
console.log(Object.prototype.toString.call(it), Object.prototype.toString.call(function* () {}()));
```

```text
{ value: 10, done: false } { value: 20, done: false } { value: undefined, done: true } function true
[object Array Iterator] [object Generator]
```

- Пока значения есть, `done` — `false`; после конца — `{ value: undefined, done: true }`.
- У встроенных итераторов есть и свой `[Symbol.iterator]`, возвращающий самого себя (`true`): итератор сам итерируем.

## Что принимает итерируемые объекты

```js
console.log([...'a😀b'], [...new Map([[1, 'x']])], [...new Set([1, 1, 2])], Object.entries({ a: 1 }));
console.log([...[1, 2].entries()], [...[1, 2].keys()]);
```

```text
[ 'a', '😀', 'b' ] [ [ 1, 'x' ] ] [ 1, 2 ] [ [ 'a', 1 ] ]
[ [ 0, 1 ], [ 1, 2 ] ] [ 0, 1 ]
```

- Строка итерируется по **символам Unicode** (code points), а не по кодовым единицам: `😀` — один элемент ([модуль 08](../08-strings-numbers-dates-regex/overview.ru.md)).
- `Map` отдаёт пары `[ключ, значение]`, `Set` — значения без повторов.
- Потребители итерируемых: `for...of`, spread (`...`), деструктуризация, `Array.from`, `new Map(...)`, `new Set(...)`, `Promise.all` и др.
- Обычный объект не итерируем: `Object.entries(obj)` превращает его в итерируемый массив пар.

```js
try { for (const x of {}) ; } catch (e) { console.log(e.name + ': ' + e.message) }
try { [...123] } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
TypeError: {} is not iterable
TypeError: 123 is not iterable
```

## Свой итерируемый объект

```js
class Range {
  constructor(a, b) { this.a = a; this.b = b }
  [Symbol.iterator]() {
    let i = this.a, b = this.b;
    return { next: () => i < b ? { value: i++, done: false } : { value: undefined, done: true } };
  }
}
console.log([...new Range(0, 3)], Array.from(new Range(1, 4)), Math.max(...new Range(0, 5)));
const [p, q] = new Range(5, 10); console.log(p, q);
for (const v of new Range(0, 2)) console.log('v', v);
```

```text
[ 0, 1, 2 ] [ 1, 2, 3 ] 4
5 6
v 0
v 1
```

Состояние (`i`) лежит в замыкании: каждый вызов `[Symbol.iterator]()` создаёт независимый перебор.

## Генераторы

Функция со звёздочкой `function*` — генератор. Вызов не выполняет тело, а возвращает объект-генератор; `yield` приостанавливает выполнение и отдаёт значение:

```js
function* gen() { console.log('start'); const x = yield 1; console.log('got', x); const y = yield x * 2; return y; }
const g = gen();
console.log(g.next('ignored')); console.log(g.next(5)); console.log(g.next('end')); console.log(g.next());
```

```text
start
{ value: 1, done: false }
got 5
{ value: 10, done: false }
{ value: 'end', done: true }
{ value: undefined, done: true }
```

- Тело начинает выполняться только при первом `next()`; аргумент первого `next` отбрасывается.
- `next(5)` возвращает `5` как результат выражения `yield 1`.
- `return` задаёт последнее значение с `done: true`; после этого — `{ value: undefined, done: true }`.
- Генератор можно пройти **один раз**: повторный `[...once]` даёт пустой массив.

Тот же `Range` короче через генератор:

```js
class Countdown { constructor(n) { this.n = n } *[Symbol.iterator]() { for (let i = this.n; i > 0; i--) yield i; } }
console.log([...new Countdown(3)]);
```

```text
[ 3, 2, 1 ]
```

## Ленивость и бесконечные последовательности

Генератор вычисляет следующее значение только по запросу, поэтому может быть бесконечным:

```js
function* nat() { let n = 0; while (true) yield n++; }
function* take(n, it) { let i = 0; for (const v of it) { if (i++ >= n) return; yield v; } }
console.log([...take(5, nat())]);
function* r() { yield 1; return 99; } console.log([...r()]);
```

```text
[ 0, 1, 2, 3, 4 ]
[ 1 ]
```

- `take` останавливает бесконечный перебор: `for...of` не доходит до конца.
- `for...of` и spread **игнорируют** значение `return` (`99` в результат не попало).

## Аналогия: раздача карточек по одной

Обычный массив — стопка карточек на столе: все уже перед глазами и занимают место. Итератор — раздатчик, который выдаёт по одной карточке по запросу и помнит, где остановился. Генератор — раздатчик, которого «приостанавливает» оператор `yield`: он замирает на выдаче и продолжает с того же места, когда у него просят следующую. Если читателю хватило трёх карточек, остальные не достаются из ящика вовсе.

```mermaid
sequenceDiagram
    participant C as consumer (find)
    participant O as orders()
    participant P as pages()
    C->>O: next()
    O->>P: next()
    P-->>O: page 1 (yield)
    O-->>C: order 1
    Note over C,P: ... until the order is found
    C->>O: return()
    O->>P: return() runs finally
```

## Сценарий: постраничное чтение заказов

Генератор `pages(size)` читает «базу» из семи заказов страницами и печатает сообщение при каждом чтении страницы, а `orders` разворачивает страницы в поток заказов. Так видно, сколько данных реально прочитано. Далее: цепочка методов итераторов, одноразовость генератора, ручной протокол, свой итерируемый класс и бесконечный генератор. Файл `pages.js`:

```js
// Iterators and generators: reading a paginated source lazily.
const database = Array.from({ length: 7 }, (_, i) => ({ id: i + 1, total: (i + 1) * 100 }));
let pagesRead = 0;

function* pages(size) {
  try {
    for (let from = 0; from < database.length; from += size) {
      pagesRead++;
      console.log(`  (read page ${pagesRead})`);
      yield database.slice(from, from + size);
    }
  } finally {
    console.log('  (cleanup: connection closed)');
  }
}

function* orders(size) {
  for (const page of pages(size)) yield* page;
}

// lazy: only as many pages are read as needed
console.log('first big order:', orders(3).find((o) => o.total >= 400));
console.log('pages read:', pagesRead);

// iterator helpers chain lazily as well
pagesRead = 0;
const top = orders(3).filter((o) => o.id % 2 === 1).map((o) => o.total).take(2).toArray();
console.log('odd ids, first two totals:', top, '| pages read:', pagesRead);

// a generator is single-use
pagesRead = 0;
const gen = orders(10);
console.log([...gen].length, [...gen].length);

// manual protocol
const it = [10, 20][Symbol.iterator]();
console.log(it.next(), it.next(), it.next());

// your own iterable
class DateRange {
  constructor(from, days) { this.from = from; this.days = days; }
  *[Symbol.iterator]() {
    for (let d = 0; d < this.days; d++) yield new Date(this.from + d * 86400000).toISOString().slice(0, 10);
  }
}
console.log([...new DateRange(Date.UTC(2024, 11, 30), 4)], Math.max(...[3, 9, 4]), Array.from(new DateRange(0, 2)));

// infinite sequence + a two-way generator
function* ids(start = 1) { let n = start; while (true) { const reset = yield n++; if (reset) n = start; } }
const g = ids(100);
console.log(g.next().value, g.next().value, g.next(true).value, g.next().value);

// for...of over a Map, a string and an object (not iterable)
for (const [k, v] of new Map([['a', 1]])) console.log(k, v);
console.log([...'héé'].length);
try { for (const x of { a: 1 }) { } } catch (e) { console.log(e.name + ':', e.message); }
```

```text
  (read page 1)
  (read page 2)
  (cleanup: connection closed)
first big order: { id: 4, total: 400 }
pages read: 2
  (read page 1)
  (cleanup: connection closed)
odd ids, first two totals: [ 100, 300 ] | pages read: 1
  (read page 1)
  (cleanup: connection closed)
7 0
{ value: 10, done: false } { value: 20, done: false } { value: undefined, done: true }
[ '2024-12-30', '2024-12-31', '2025-01-01', '2025-01-02' ] 9 [ '1970-01-01', '1970-01-02' ]
100 101 100 101
a 1
3
TypeError: {(intermediate value)} is not iterable
```

### Разбор

- `orders(3).find(...)` нашёл заказ №4 после чтения двух страниц: третья не прочитана вовсе, а `finally` в `pages` сработал сразу после находки (`cleanup: connection closed`). Когда потребитель прекращает перебор раньше конца (`find`, `take`, `break`), он вызывает у генератора `return()`, и блоки `finally` выполняются. Поэтому генераторы подходят для ресурсов, которые нужно закрыть.
- Методы `filter`, `map`, `take`, `toArray` на итераторе (Node.js 22+) выстраиваются в ленивую цепочку: чтобы получить два нечётных заказа, прочитана одна страница (`pages read: 1`). Тот же код через массивы `.filter().map().slice(0, 2)` сначала прочитал бы всё.
- Генератор одноразовый: `[...gen].length` даёт `7`, а второй раз — `0`, потому что итератор уже исчерпан. Итерируемый объект (массив, `Map`, наш `DateRange`) создаёт новый итератор при каждом `for...of`; итератор (результат вызова генератора) нужно создавать заново.
- Ручной протокол: `[10, 20][Symbol.iterator]()` возвращает итератор, `next()` отдаёт `{ value, done }`, а после конца — `{ value: undefined, done: true }`. Любой объект с методом `[Symbol.iterator]()`, возвращающим такой итератор, итерируем. Класс `DateRange` реализует его генератором `*[Symbol.iterator]()`, после чего работают `...`, `Array.from` и `for...of`.
- Генератор `ids` бесконечен, но безопасен: значения вычисляются по запросу. `yield` возвращает значение наружу, а аргумент `next(true)` приходит внутрь как результат выражения `yield`: второй `next(true)` сбросил счётчик к `100`. Бесконечный генератор нельзя разворачивать через `[...]`, его ограничивают `take`, `break` или `return`.
- Строки итерируются по символам Unicode (`[...'héé'].length` равно `3`), а обычный объект не итерируем: `for (const x of { a: 1 })` даёт `TypeError ... is not iterable`. Для объектов берут `Object.entries(obj)`.

## Итераторы в повседневном коде

Протокол итерации стоит за большинством привычных конструкций: `for...of` по массиву, `new Set(iterable)`, `Promise.all(iterable)`, `Object.fromEntries(iterable)`, `Array.from`. Поэтому любой генератор можно передать в эти функции без преобразований. Метод `entries()` у массива и `Map` возвращает итератор пар, а `keys()` и `values()` — итераторы ключей и значений: для них нет смысла делать массив, если нужен только перебор. На практике генераторы чаще всего нужны в трёх местах: чтение больших или постраничных источников, бесконечные счётчики и идентификаторы, обход деревьев через `yield*` (рекурсивный генератор отдаёт узлы по одному, а не собирает весь список).

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| данные небольшие, нужен весь список | массив | просто |
| источник большой или постраничный | генератор | читает по мере надобности |
| остановиться на первом подходящем | `find`, `take`, `break` над итератором | остальное не читается |
| свой класс работает в `for...of` | `*[Symbol.iterator]()` | протокол |
| бесконечная последовательность | генератор с `take` | значения по запросу |
| асинхронные страницы | `async function*` и `for await` | ([модуль 12](../12-promises-and-async-await/basics.ru.md)) |
| цепочка `map`/`filter` над итератором | методы итератора (Node.js 22+) | без промежуточных массивов |

Сравнение: генераторы JavaScript похожи на генераторы Python (`yield`, `yield from` ↔ `yield*`) ([Python: итераторы и генераторы](../../../python/modules/07-iterators-and-generators/basics.ru.md)) и на `IEnumerable` с `yield return` в C#. Отличие JavaScript — двусторонний `next(value)` и вызов `return()` при раннем выходе. Для асинхронных потоков данных есть `async function*`, а для потоков в Node.js ([модуль 16](../16-nodejs-files-streams-processes/overview.ru.md)) — `Readable` с тем же протоколом `for await`.

## Попробуйте сами

1. Что выведет `const it = orders(3); it.next(); it.return(); console.log(it.next())`? Напечатается ли `cleanup`?
2. Что произойдёт, если в `ids` убрать `while (true)` и написать `return n`?
3. Как сделать итерируемым объект `{ a: 1, b: 2 }` в `for...of`?

<details>
<summary>Ответы</summary>

1. `{ value: undefined, done: true }`; да, `cleanup` напечатается при `return()`, потому что генератор был приостановлен внутри `try`.
2. Генератор отдаст одно значение через `return` (оно попадёт в `{ value, done: true }`, но `for...of` и `[...]` значение `return` не показывают), поэтому последовательность станет пустой при переборе.
3. Перебирать `Object.entries(obj)` или добавить объекту метод `*[Symbol.iterator]() { yield* Object.entries(this); }`.

</details>

## Ошибки новичков

- ❌ Перебирать обычный объект через `for...of` → ✅ `Object.entries(obj)`.
- ❌ Ждать, что `[...nat()]` для бесконечного генератора завершится → ✅ ограничить `take` или `break`.
- ❌ Использовать генератор повторно → ✅ создать новый вызовом функции.
- ❌ Ждать `yield` из `return` в `for...of` → ✅ использовать `yield`.
- ❌ Вызывать `new` для генератора → ✅ обычный вызов (`new gen()` — `TypeError`).

## Итоги

- Итерируемый объект имеет `[Symbol.iterator]()`, итератор — `next()` с `{ value, done }`.
- `for...of`, `...`, `Array.from`, деструктуризация и `Map`/`Set` используют один протокол.
- Генератор приостанавливается на `yield`, хранит состояние и вычисляет значения лениво; `yield*` делегирует.
- Ранний выход вызывает `return()` и блоки `finally`; генератор одноразовый.
- Методы итераторов (`map`, `filter`, `take`, `toArray`) дают ленивые цепочки.

**Дальше:** в сценарии страницы читались синхронно, а настоящая база или сеть отвечают с задержкой. Как ждать результата, не блокируя программу, объясняет [модуль 12](../12-promises-and-async-await/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — двусторонний `yield`, `yield*`, хелперы, асинхронные итераторы
- Ранее: [07 · Массивы и коллекции](../07-arrays-and-collections/basics.ru.md#итерация)

## Источники

- [MDN: Iteration protocols](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Iteration_protocols)
- [MDN: function*](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/function*)
- [MDN: yield](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/yield)
- [MDN: for...of](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/for...of)
