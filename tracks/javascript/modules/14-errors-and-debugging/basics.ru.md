---
title: "Ошибки и отладка: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 14-errors-and-debugging
part: 2
tags: [error, try-catch, finally, throw, stack-trace, error-types]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Ошибки и отладка: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Функции](../04-functions/overview.ru.md), [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md) · **Время:** ~2 ч

Все примеры запускались на Node.js 24.15; файлы лежат рядом с `package.json` (`{"type": "module"}`).

## О чём этот модуль

Ошибки неизбежны: данные приходят некорректными, сервисы падают, код содержит дефекты. Задача — чтобы ошибка была понятной, содержала причину и не пропадала. Модуль объясняет объект `Error`, встроенные типы ошибок, `try/catch/finally`, цепочку причин (`cause`), чтение стека вызовов и ошибки в асинхронном коде. Ошибки в промисах из [модуля 12](../12-promises-and-async-await/basics.ru.md) становятся отклонениями, а очередь задач из [модуля 13](../13-event-loop-and-concurrency/basics.ru.md) объясняет, почему `try/catch` не ловит ошибку в колбэке таймера.

К концу модуля читатель умеет:

- создавать собственные классы ошибок с кодом и причиной (`cause`);
- отличать `TypeError`, `ReferenceError`, `RangeError`, `SyntaxError` и читать сообщения;
- понимать порядок `try/catch/finally` и ловушку `return` в `finally`;
- перехватывать асинхронные ошибки и знать про `uncaughtException` и `unhandledRejection`.

## Зачем это нужно

Любая программа сталкивается с ошибками: неверный ввод, недоступный файл, баг. Важно уметь их бросать, ловить, читать и не терять контекст.

## Объект Error

```js
const e = new Error('boom', { cause: new TypeError('root') });
console.log(e.name, e.message, e.cause.name, e.cause.message, Object.keys(e), Object.getOwnPropertyNames(e));
console.log(String(e), Object.prototype.toString.call(e), e instanceof Error, typeof e.stack, e.stack.split('\n')[0]);
```

```text
Error boom TypeError root [] [ 'stack', 'message', 'cause' ]
Error: boom [object Error] true string Error: boom
```

- `name` — тип (`'Error'`), `message` — текст, `stack` — строка со стеком вызовов, `cause` — причина (второй аргумент `{ cause }`).
- Свои свойства `message`, `stack`, `cause` **не перечисляются**: `Object.keys(e)` пуст.
- `String(e)` — `Error: boom` (`name: message`), первая строка `stack` — то же.

## Встроенные типы ошибок

| Тип | Когда | Пример сообщения (в опыте) |
|---|---|---|
| `TypeError` | неверный тип значения | `Cannot read properties of null (reading 'x')` |
| `ReferenceError` | необъявленная переменная | `undefinedVar is not defined` |
| `RangeError` | значение вне допустимого диапазона | `Invalid array length`, `Maximum call stack size exceeded` |
| `SyntaxError` | неверный синтаксис, `JSON.parse` | `Expected property name or '}' in JSON at position 1 (line 1 column 2)` |
| `URIError` | `decodeURIComponent` и др. | `URI malformed` |
| `EvalError` | устаревший, в современном коде не бросается | — |
| `AggregateError` | несколько ошибок сразу | см. [продвинутый уровень](advanced.ru.md#aggregateerror) |

Все они наследуют от `Error`. Другие примеры из опыта: `1n + 1` — `TypeError: Cannot mix BigInt and other types, use explicit conversions`, `'x'.repeat(-1)` — `RangeError: Invalid count value: -1`. Формулировки сообщений зависят от движка, поэтому в коде сравнивают тип и свои коды, а не текст.

## throw и try/catch/finally

```js
function f1() { try { return 'try' } finally { console.log('finally runs') } }
function f2() { try { throw new Error('lost') } finally { return 'finally wins' } }
console.log(f1(), f2());
try { try { throw new RangeError('r') } catch (x) { if (!(x instanceof TypeError)) throw x } } catch { console.log('rethrown and caught') }
for (const v of [1, 'str', null, { a: 1 }]) { try { throw v } catch (x) { console.log(typeof x, x instanceof Error) } }
```

```text
finally runs
try finally wins
rethrown and caught
number false
string false
object false
object false
```

- `finally` выполняется **всегда**: и после `return`, и после `throw`.
- `return` внутри `finally` перекрывает результат `try` и **проглатывает** брошенную ошибку (`f2` вернул `'finally wins'`, ошибка `lost` потеряна).
- `catch { … }` без параметра — допустимо, когда сама ошибка не нужна.
- Чужую ошибку нужно **пробросить** дальше: `if (!(x instanceof TypeError)) throw x`.
- Бросать можно любое значение (`throw 1`, `throw 'str'`), но у него не будет стека — бросайте `Error`.

## Чтение стека вызовов

```js
function a() { b() } function b() { c() } function c() { console.log(new Error('here').stack) } a();
```

```text
Error: here
    at c (…/a.js:38:70)
    at b (…/a.js:38:37)
    at a (…/a.js:38:16)
    …
```

- Первая строка — `name: message`; ниже — **кадры** (frames) от места создания ошибки к точке входа: `at функция (файл:строка:столбец)`.
- Читать стек нужно сверху вниз: верхний кадр — где ошибку создали, нижние — кто вызывал.
- Номера строк и пути в вашем запуске будут другими.

## Асинхронные ошибки

Ошибка в промисе или `async`-функции ловится `catch` или `try/catch` вокруг `await` ([модуль 12](../12-promises-and-async-await/basics.ru.md#async-и-await)). А вот `try/catch` не поймает ошибку в колбэке, который выполнится позже (в таймере, обработчике события): он выполняется в другом стеке ([модуль 13](../13-event-loop-and-concurrency/expert.ru.md#подвохи)).

## Аналогия: сообщение о неисправности

Ошибка — не просто «сломалось», а заявка в службу поддержки: что случилось (`message`), к какому классу неисправностей относится (`name`, тип), где случилось (`stack`) и из-за чего (`cause`). Если при передаче заявки выше потерять первопричину, диспетчер увидит «не удалось обработать заказ» и не поймёт, виноват ли JSON, сеть или база. Блок `finally` — обязательная уборка рабочего места после смены, что бы ни произошло.

```mermaid
flowchart TB
    J["JSON.parse: SyntaxError"] -->|"caught, wrapped"| O["OrderError BAD_JSON, cause = SyntaxError"]
    O -->|"thrown further"| C["caller: catch (e)"]
    C --> L["log e.message and e.cause"]
```

## Сценарий: разбор заказа с понятной ошибкой

Функция `parseOrder` разбирает JSON и при неудаче бросает собственную ошибку `OrderError`, сохранив исходную как `cause`. Дальше в `errors.js` проверяются встроенные типы ошибок, `finally`, бросок не-ошибки, ошибка в колбэке таймера, асинхронные ошибки, `AggregateError` и необработанное отклонение:

```js
// Errors: custom types, cause, finally, async errors.
class OrderError extends Error {
  constructor(message, { code, cause } = {}) {
    super(message, { cause });
    this.name = 'OrderError';
    this.code = code;
  }
}

function parseOrder(json) {
  try {
    return JSON.parse(json);
  } catch (e) {
    throw new OrderError('cannot parse order', { code: 'BAD_JSON', cause: e });
  }
}

try {
  parseOrder('{"id": 1,');
} catch (e) {
  console.log(e instanceof OrderError, e instanceof Error, e.name, e.code);
  console.log('message:', e.message, '| cause:', e.cause.name, '-', e.cause.message);
  console.log(String(e), '|', Object.keys(e), '|', JSON.stringify(e));
  console.log(e.stack.split('\n')[0], '|', e.stack.split('\n')[1].trim().startsWith('at parseOrder'));
}

// built-in types
for (const f of [() => null.x, () => undefinedName, () => (1).toFixed(101), () => new Array(-1), () => decodeURIComponent('%'), () => JSON.parse('{bad')]) {
  try { f(); } catch (e) { console.log(`${e.constructor.name}: ${e.message}`); }
}

// finally always runs, and a return in finally wins
function f() { try { return 'try'; } finally { console.log('finally runs'); } }
function g() { try { throw new Error('lost'); } finally { return 'finally wins'; } }
console.log(f(), '|', g());

// throwing non-errors loses the stack
try { throw 'just a string'; } catch (e) { console.log(typeof e, e.stack); }

// errors in callbacks are NOT caught by the surrounding try/catch
try { setTimeout(() => { throw new Error('late'); }, 0); } catch { console.log('never printed'); }
process.once('uncaughtException', (e) => console.log('uncaughtException:', e.message));
await new Promise((r) => setTimeout(r, 20));

// async: await makes the promise rejection catchable
async function load() { throw new OrderError('db down', { code: 'DB' }); }
try { await load(); } catch (e) { console.log('caught async:', e.code); }

// AggregateError from Promise.any and manual
const agg = new AggregateError([new Error('a'), new TypeError('b')], 'several failures');
console.log(agg.name, agg.message, agg.errors.map((x) => x.name));

// unhandled rejection handler
process.once('unhandledRejection', (reason) => console.log('unhandledRejection:', reason.message));
Promise.reject(new Error('nobody awaits me'));
await new Promise((r) => setTimeout(r, 20));
console.log('process still alive');
```

```text
true true OrderError BAD_JSON
message: cannot parse order | cause: SyntaxError - Expected double-quoted property name in JSON at position 9 (line 1 column 10)
OrderError: cannot parse order | [ 'name', 'code' ] | {"name":"OrderError","code":"BAD_JSON"}
OrderError: cannot parse order | true
TypeError: Cannot read properties of null (reading 'x')
ReferenceError: undefinedName is not defined
RangeError: toFixed() digits argument must be between 0 and 100
RangeError: Invalid array length
URIError: URI malformed
SyntaxError: Expected property name or '}' in JSON at position 1 (line 1 column 2)
finally runs
try | finally wins
string undefined
uncaughtException: late
caught async: DB
AggregateError several failures [ 'Error', 'TypeError' ]
unhandledRejection: nobody awaits me
process still alive
```

### Разбор

- `OrderError` наследует `Error`, поэтому `instanceof Error` истинно, а по `e.code` вызывающий код различает случаи без разбора текста. `super(message, { cause })` сохраняет первопричину: в `e.cause` лежит исходный `SyntaxError` с позицией ошибки в JSON. Оборачивая ошибку, всегда передают `cause`, иначе первопричина теряется.
- `Object.keys(e)` показывает только свойства, присвоенные вручную (`name`, `code`), а `JSON.stringify(e)` не включает `message` и `stack`: они не перечисляемые. Для логирования используют `console.error(e)` или явно собирают поля, иначе в журнал попадёт `{}`. Первая строка `stack` содержит имя и сообщение, затем идут кадры вызовов (`at parseOrder ...`): по ним находят, где ошибка возникла.
- Шесть частых встроенных типов: `TypeError` (операция над неподходящим значением, например чтение свойства `null`), `ReferenceError` (имя не объявлено), `RangeError` (значение вне допустимого диапазона), `URIError`, `SyntaxError` (некорректный JSON или код). Тип показывает класс проблемы, а текст сообщения — подробности.
- `finally` выполняется всегда (`finally runs` напечатано при `return 'try'`), но `return` внутри `finally` перекрывает исключение: `g()` вернула `finally wins`, а ошибка `lost` пропала молча. Поэтому в `finally` не пишут `return` и `throw`: там только очистка (закрыть файл, снять блокировку).
- Бросать можно что угодно, но `throw 'just a string'` оставляет `e.stack` равным `undefined`: стека нет. Всегда бросают объекты `Error` или их наследников. Ошибка внутри колбэка `setTimeout` не поймана окружающим `try/catch`: к моменту вызова колбэка стек, в котором стоял `try`, уже закончился, и ошибка уходит в `uncaughtException` (в сценарии перехвачена `process.once`; без обработчика процесс завершается).
- С `await` отклонение превращается в обычное исключение: `try { await load() } catch` ловит `OrderError` с кодом `DB`. `AggregateError` объединяет несколько ошибок (`errors`) — так `Promise.any` сообщает, что не удалось ни одно действие. Отклонение, которое никто не обработал, доходит до `unhandledRejection`; в Node.js 15+ без обработчика процесс завершается с кодом 1. Обработчик `process.on('unhandledRejection')` годится для журнала, но не заменяет `catch` на месте.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| различать типы проблем | классы ошибок и поле `code` | без разбора текста |
| сохранить первопричину | `new Error(msg, { cause })` | цепочка в логе |
| гарантированная очистка | `finally` (без `return`) | выполняется всегда |
| асинхронная ошибка | `try { await ... } catch` | как синхронная |
| ошибка в колбэке | промисификация или `.catch` | `try` вокруг вызова не ловит |
| несколько ошибок разом | `AggregateError`, `Promise.allSettled` | все причины |
| логировать | `console.error(e)` или поля вручную | `JSON.stringify(e)` теряет `message` |
| найти дефект | отладчик (`node --inspect`, `debugger`) | пошаговое выполнение |

Сравнение: в C# и Java ошибки — иерархия исключений, и компилятор (Java) или соглашения (C#) определяют, какие нужно ловить; в JavaScript любое значение можно бросить, а типов в сигнатуре нет, поэтому дисциплина держится на соглашениях. Python использует то же `try/except/finally` и цепочку причин (`raise ... from`) ([Python: исключения](../../../python/modules/06-exceptions-and-context-managers/basics.ru.md)). Для ожидаемых «ошибок» (пользователь ввёл неверный e-mail) часто лучше вернуть результат вида `{ ok: false, error }`, чем бросать исключение: исключения оставляют для неожиданного.

## Попробуйте сами

1. Уберите `{ cause }` из вызова `super(...)`. Что покажет `e.cause`?
2. Уберите `return 'finally wins'` из блока `finally` в `g()`. Что сделает вызов `g()`?
3. Что напечатает `try { null.x } catch ({ name, message }) { console.log(name) }`?

<details>
<summary>Ответы</summary>

1. `undefined`: без передачи причины исходный `SyntaxError` теряется, и в логе остаётся только обобщённое сообщение.
2. Ошибка `lost` вылетит из `g()` как исключение: без `return` в `finally` её ничто не перекрывает.
3. `TypeError`: деструктуризация достаёт `name` из объекта ошибки.

</details>

## Ошибки новичков

- ❌ Бросать строки (`throw 'oops'`) → ✅ `throw new Error('oops')`.
- ❌ Пустой `catch {}` → ✅ обработать, залогировать или пробросить.
- ❌ Сравнивать текст сообщения → ✅ тип или собственный код.
- ❌ `return` в `finally` → ✅ только очистка.
- ❌ Ждать, что `try/catch` поймает ошибку из `setTimeout` → ✅ `try/catch` внутри колбэка.
- ❌ Терять исходную ошибку при оборачивании → ✅ `{ cause }`.

## Итоги

- Ошибки бросают объектами `Error` (или наследниками): у них есть `message`, `name`, `stack` и `cause`.
- Оборачивая ошибку, передают первопричину в `cause`; для разбора случаев добавляют поле `code`.
- `finally` выполняется всегда; `return` и `throw` в нём перекрывают результат, поэтому там только очистка.
- Асинхронные ошибки ловят через `await` и `try/catch`; ошибка в колбэке уходит в `uncaughtException`.
- Ожидаемые сбои лучше возвращать результатом, неожиданные — бросать.

**Дальше:** сценарий проверялся запуском вручную. Чтобы проверки выполнялись автоматически при каждом изменении кода, нужны тесты: встроенный `node:test`, утверждения и моки показывает [модуль 15](../15-testing/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — свои классы, `cause`, обработчики верхнего уровня, отладка
- Ранее: [12 · Промисы и async/await](../12-promises-and-async-await/advanced.ru.md#необработанные-отклонения)

## Источники

- [MDN: Error](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Error)
- [MDN: try...catch](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/try...catch)
- [MDN: throw](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/throw)
- [Node.js: Errors](https://nodejs.org/docs/latest-v24.x/api/errors.html)
