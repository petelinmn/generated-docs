---
title: "Модули: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 09-modules
part: 2
tags: [esm, import, export, live-bindings, namespace-object, dynamic-import, top-level-await, re-export]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-11-23
---

# Модули: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Окружение и инструменты](../01-environment/overview.ru.md), [03 · Переменные и области видимости](../03-scopes-and-hoisting/overview.ru.md) · **Время:** ~2,5 ч

Все примеры выполнены на Node.js 24.15; в папке опыта `package.json` содержит `{"type":"module"}`.

## О чём этот модуль

Когда программа вырастает из одного файла, код делят на модули: у каждого своя область видимости и явный список того, что он отдаёт наружу и что берёт у других. Модуль объясняет `export` и `import`, порядок выполнения, реэкспорт, динамический `import()` и `await` верхнего уровня. Файлы с `"type": "module"` и расширения в путях уже использовались в [модуле 01](../01-environment/basics.ru.md); здесь они применяются для разделения расчёта цены на конфигурацию, логику и отчёт.

К концу модуля читатель умеет:

- экспортировать и импортировать именованные значения и значение по умолчанию;
- объяснить, что модуль выполняется один раз, и понять порядок вывода;
- собирать точку входа с реэкспортом и загружать код лениво через `import()`;
- отличать живые привязки от копий и защищённую привязку от изменяемого объекта.

## Зачем это нужно

Без модулей весь код лежит в одной общей области имён, где легко затереть чужую переменную. Модуль даёт собственную область видимости и явные зависимости: сразу видно, что от чего зависит.

## export и import

Файл `counter.js`:

```js
export let count = 0;
export function inc() { count++; }
export const PI = 3.14;
export default function main() { return 'default'; }
console.log('counter.js evaluated');
```

Файл `a.js` использует его и меняет состояние:

```js
import { count, inc } from './counter.js';
console.log('A sees', count); inc(); console.log('A after inc', count);
export const fromA = 1;
```

Файл `main.js`:

```js
import * as ns from './counter.js';
import main, { PI, count as c } from './counter.js';
import './a.js';
console.log(Object.keys(ns), typeof ns.default, main(), PI, c);
console.log(Object.isFrozen(ns), Object.prototype.toString.call(ns), Object.getPrototypeOf(ns));
try { ns.PI = 3 } catch (e) { console.log(e.name + ': ' + e.message) }
try { c = 5 } catch (e) { console.log(e.name + ': ' + e.message) }
```

```text
$ node main.js
counter.js evaluated
A sees 0
A after inc 1
[ 'PI', 'count', 'default', 'inc' ] function default 3.14 1
false [object Module] null
TypeError: Cannot assign to read only property 'PI' of object '[object Module]'
TypeError: Assignment to constant variable.
```

Что здесь видно:

- **Именованный экспорт** (`export const PI`) импортируется в фигурных скобках по имени, с возможным переименованием (`count as c`). **Экспорт по умолчанию** (`export default`) один на модуль и импортируется без скобок под любым именем (`main`).
- **Модуль выполняется один раз:** `counter.js evaluated` напечатано единожды, хотя файл импортируют и `main.js`, и `a.js`.
- **Привязки живые:** `a.js` вызвал `inc()`, и `main.js` увидел `c`, равное `1` (хотя импорт в `a.js` был сделан до этого). Импорт — ссылка на переменную экспортёра.
- **Присвоить импорту нельзя:** `c = 5` — `TypeError: Assignment to constant variable.`; `ns.PI = 3` — тоже ошибка.
- **Пространство имён** `ns` (`import * as ns`) — объект с модульной «меткой» `[object Module]`, без прототипа (`null`); ключи отсортированы по порядку кодов (`'PI'` перед `'count'`), а `default` — обычное имя `default`.
- **Побочный импорт** `import './a.js'` только выполняет модуль, ничего не импортируя.

## Порядок выполнения

Импорты обрабатываются до тела модуля, независимо от места в файле:

```js
// order.js
console.log('1 main body');
import './side.js';
console.log('2 after import statement');
```

```text
$ node order.js
side evaluated first
1 main body
2 after import statement
```

Зависимость `side.js` выполнилась **первой**, хотя `import` написан ниже первой строки. Поэтому модуль может безопасно использовать импортированное в любом месте.

## Реэкспорт

```js
// reexport.js
export * from './counter.js';
export { default as main2, PI as pi } from './counter.js';
export * as ns from './counter.js';
```

```text
$ node re.js        # import * as r from './reexport.js'; console.log(Object.keys(r))
counter.js evaluated
[ 'PI', 'count', 'inc', 'main2', 'ns', 'pi' ]
```

- `export * from` переэкспортирует все **именованные** экспорты — но **не `default`** (его нет в списке).
- `export { default as main2 }` переэкспортирует `default` под другим именем; `export * as ns` — всё пространство имён одним объектом.
- Реэкспорт удобен для «файлов-входов» (`index.js`), которые собирают API пакета.

## Динамический import()

`import()` — выражение, возвращающее промис пространства имён; адрес может вычисляться во время работы:

```js
// dyn.js
const m = await import('./counter.js');
console.log(Object.keys(m), m.default.name);
const again = await import('./counter.js');
console.log(m === again);
const name = './side.js'; await import(name);
try { await import('./nope.js') } catch (e) { console.log(e.code) }
console.log(import.meta.url.startsWith('file:'), typeof import.meta.resolve, import.meta.resolve('./counter.js').endsWith('counter.js'));
```

```text
$ node dyn.js
counter.js evaluated
[ 'PI', 'count', 'default', 'inc' ] main
true
side evaluated first
ERR_MODULE_NOT_FOUND
true function true
```

- Повторный `import()` возвращает **тот же** объект (`m === again` — `true`): модуль в кэше.
- Адрес может быть переменной; несуществующий файл — отклонённый промис с кодом `ERR_MODULE_NOT_FOUND`.
- Применение: ленивая загрузка тяжёлых библиотек и условные зависимости.
- `import.meta.url` — адрес текущего файла, `import.meta.resolve(...)` — адрес указанного модуля.

## await на верхнем уровне

В ESM `await` можно писать прямо в модуле. Импортирующие модули ждут его завершения:

```js
// slow.js
console.log('slow start'); await new Promise(r => setTimeout(r, 50)); console.log('slow done'); export const v = 1;
// tla.js
import './slow.js'; console.log('after slow');
```

```text
$ node tla.js
slow start
slow done
after slow
```

`after slow` напечатано только после того, как `slow.js` дождался таймера. Из-за этого `await` на верхнем уровне замедляет старт всех зависящих от модуля файлов: используйте его осторожно.

## Аналогия: отделы фирмы и витрина

Модуль — отдел фирмы: внутри свои бумаги, наружу выставлено только то, что помечено `export` (витрина). Другие отделы берут товар с витрины через `import`, но не лазят в чужие шкафы. Отдел «открывается» один раз при первом обращении, а затем все получают один и тот же отдел, а не копию. Витрина показывает живой товар: если отдел обновил остаток, покупатели видят новое значение, но менять витрину из зала нельзя.

```mermaid
flowchart TB
    M["main.js"] --> I["lib/index.js (barrel)"]
    I --> P["lib/pricing.js"]
    I --> C["lib/config.js"]
    P --> C
    M -.->|"await import()"| R["lib/report.js (lazy)"]
```

## Сценарий: расчёт цены из нескольких файлов

Конфигурация, расчёт и отчёт разнесены по файлам: `config.js` хранит настройки и счётчик заказов, `pricing.js` считает цену и увеличивает счётчик, `index.js` реэкспортирует нужное, `report.js` загружается только по требованию, а `main.js` собирает всё вместе. Строки `// имя` разделяют файлы, все лежат рядом, а `package.json` содержит `"type": "module"`:

```js
// lib/config.js
// Evaluated once; every importer shares the same exports.
console.log('config.js evaluated');
export const settings = { currency: 'EUR', taxRate: 0.2 };
export let ordersCreated = 0;
export function countOrder() { ordersCreated++; }
export default 'shop-config';

// lib/pricing.js
import { settings, countOrder } from './config.js';
console.log('pricing.js evaluated');
export function gross(netCents) {
  countOrder();
  return Math.round(netCents * (1 + settings.taxRate));
}

// lib/index.js
// A "barrel": one entry point that re-exports parts of the module
export { gross } from './pricing.js';
export { settings, ordersCreated } from './config.js';
export { default as appName } from './config.js';

// lib/report.js
console.log('report.js evaluated (loaded lazily)');
export const render = (rows) => rows.map((r) => `${r.sku}: ${r.total}`).join('; ');

// main.js
import { gross, ordersCreated, settings, appName } from './lib/index.js';
import * as config from './lib/config.js';
import './lib/pricing.js'; // already evaluated: nothing is printed

console.log('start', ordersCreated, appName);
console.log(gross(1000), gross(250));
console.log('live binding:', ordersCreated, config.ordersCreated);
try { config.ordersCreated = 0; } catch (e) { console.log(e.name + ':', e.message); }
settings.taxRate = 0.1; // the exported OBJECT is mutable, only the binding is read-only
console.log(gross(1000), Object.keys(config), typeof config.default);

if (process.argv.includes('--report')) {
  const { render } = await import('./lib/report.js'); // loaded on demand
  console.log(render([{ sku: 'A-1', total: gross(1000) }]));
}
console.log(import.meta.filename.endsWith('main.js'), typeof require, typeof module);
try { await import('./lib/missing.js'); } catch (e) { console.log(e.code); }
```

```text
$ node main.js
config.js evaluated
pricing.js evaluated
start 0 shop-config
1200 300
live binding: 2 2
TypeError: Cannot assign to read only property 'ordersCreated' of object '[object Module]'
1100 [ 'countOrder', 'default', 'ordersCreated', 'settings' ] string
true undefined undefined
ERR_MODULE_NOT_FOUND
$ node main.js --report   # lines that differ
report.js evaluated (loaded lazily)
A-1: 1100
```

### Разбор

- Строки `config.js evaluated` и `pricing.js evaluated` напечатаны по одному разу, хотя `config.js` импортируют три файла (`pricing.js`, `index.js`, `main.js`), а `pricing.js` — два. Модуль выполняется один раз, при первом обращении, а затем все получают тот же объект. Поэтому повторный `import './lib/pricing.js'` в `main.js` ничего не печатает. Порядок выполнения идёт от зависимостей к зависимым: `config.js` раньше `pricing.js`.
- Привязки живые: `ordersCreated` в `main.js` сначала равно `0`, после двух вызовов `gross` — `2`, причём и через именованный импорт, и через пространство имён `config.ordersCreated`. Импорт — это «окно» в переменную модуля, а не копия значения. Изменить привязку из импортирующего файла нельзя: `config.ordersCreated = 0` даёт `TypeError ... read only property`.
- Защищена привязка, а не объект: `settings.taxRate = 0.1` разрешено, поэтому следующий `gross(1000)` даёт `1100` вместо `1200`. Общий изменяемый объект в модуле — это глобальное состояние: любой импортёр может его испортить, поэтому настройки лучше отдавать через функции или замораживать (`Object.freeze`).
- `index.js` — «бочка» (barrel): одна точка входа для `main.js`, которая реэкспортирует `gross` из `pricing.js` и значения из `config.js`; `export { default as appName }` переименовывает значение по умолчанию. `Object.keys(config)` показывает именованные экспорты в алфавитном порядке плюс `default`, а `typeof config.default` — `string`.
- Динамический `import()` возвращает промис и загружает файл по условию: строка `report.js evaluated (loaded lazily)` появляется только при запуске с `--report`. `await` на верхнем уровне модуля работает без обёртки `async`. Это удобно для необязательных тяжёлых частей, но все модули, которые импортируют файл с таким `await`, ждут его завершения.
- В ES-модуле нет `require` и `module` (`undefined undefined`), зато есть `import.meta.filename`. Попытка загрузить несуществующий файл даёт ошибку с кодом `ERR_MODULE_NOT_FOUND`, которую можно перехватить обычным `try/catch`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| вынести общую логику | именованные `export` | явный интерфейс |
| один главный экспорт | `export default` | удобно для классов и компонентов |
| одна точка входа в пакет | файл-бочка с реэкспортом | короткие пути для потребителей |
| тяжёлая необязательная часть | `await import()` | загрузка по требованию |
| общее состояние | функции и замороженные объекты | не отдавать изменяемый объект |
| смешанный проект | `.cjs` и `.mjs` | формат задаёт расширение |
| старый CommonJS-код | `require` в `.cjs` или `import` CJS | ([продвинутая теория](advanced.ru.md)) |

Сравнение: в CommonJS `require` — обычный вызов функции, он выполняется синхронно в момент вызова и возвращает копию `module.exports`; в ES-модулях импорты статические, их граф известен до выполнения (это позволяет бандлерам убирать неиспользуемый код), а привязки живые. В Python модуль тоже выполняется один раз при первом `import` ([Python: модули](../../../python/modules/04-modules-and-packages/basics.ru.md)), но привязок «окном» там нет: `from x import y` копирует ссылку. В C# аналог — сборки и `using`.

## Попробуйте сами

1. Что произойдёт, если убрать расширение в `import './lib/pricing'`?
2. Добавьте в `config.js` строку `export const startedAt = Date.now()` и импортируйте её из двух файлов. Одинаково ли значение?
3. Замените в `main.js` `import * as config` на `const config = await import('./lib/config.js')`. Что изменится в выводе?

<details>
<summary>Ответы</summary>

1. Node.js для ES-модулей не подставляет расширение и бросит `ERR_MODULE_NOT_FOUND` (с подсказкой «Did you mean to import ...pricing.js?»).
2. Да: модуль выполняется один раз, `Date.now()` вызван один раз, оба файла получат одно значение.
3. Вывод не изменится: `config.js` уже загружен статическими импортами (`index.js`, `pricing.js`), и `import()` вернёт тот же экземпляр модуля, а не выполнит файл заново.

</details>

## Ошибки новичка

- ❌ Импортировать без расширения (`'./counter'`) → ✅ `'./counter.js'`.
- ❌ Присваивать импортированному имени → ✅ вызвать функцию экспортёра, которая меняет значение.
- ❌ Ожидать, что `export *` перенесёт `default` → ✅ `export { default } from …`.
- ❌ Ждать копию значения вместо живой ссылки → ✅ помнить, что `count` обновляется.
- ❌ Ставить `import` внутри `if` или функции → ✅ динамический `import()`.
- ❌ Много `await` на верхнем уровне → ✅ выносить ленивую загрузку в функции.

## Итоги

- Модуль — файл со своей областью видимости; наружу выходит только то, что помечено `export`.
- Модуль выполняется один раз; импорты — живые привязки, которые из импортёра менять нельзя, хотя изменяемый объект можно.
- Файл-«бочка» собирает публичный интерфейс через реэкспорт.
- `import()` загружает код по требованию, `await` верхнего уровня разрешён в модулях.
- В ESM нет `require`, а пути пишутся с расширением.

**Дальше:** в сценарии `gross` и `render` — функции, которые обращаются к состоянию модуля. Как функции «запоминают» своё окружение и как из этого строится функциональный стиль, объясняет [модуль 10](../10-closures-and-functional/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — циклы, CommonJS, `exports`
- Ранее: [01 · Окружение и инструменты](../01-environment/advanced.ru.md#esm-и-commonjs-различия)

## Источники

- [MDN: JavaScript modules](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Modules)
- [MDN: import](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/import)
- [MDN: export](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Statements/export)
- [MDN: Dynamic import()](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Operators/import)
- [Node.js: ECMAScript modules](https://nodejs.org/docs/latest-v24.x/api/esm.html)
