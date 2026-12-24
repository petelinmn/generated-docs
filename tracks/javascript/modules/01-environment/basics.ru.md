---
title: "Окружение и инструменты: базовая теория"
lang: ru
track: javascript
kind: module
doc: basics
slug: 01-environment
part: 1
tags: [nodejs, npm, package-json, repl, process-argv, esm, node-test, env-file]
versions: "Node.js 24.15 LTS, npm 11.12"
status: draft
updated: 2026-11-23
---

# Окружение и инструменты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** терминал и текстовый редактор · **Время:** ~1,5 ч

Все примеры выполнены на Node.js 24.15 и npm 11.12 (Windows, Git Bash). На других системах вывод пути и разделителей может отличаться.

## О чём этот модуль

Любой код нужно где-то выполнять, и первый шаг в JavaScript — настроить окружение: запустить Node.js, оформить проект через `package.json`, подключить модули и тесты. Модуль открывает трек, поэтому от читателя нужны только терминал и текстовый редактор. Дальше сквозным примером служит расчёт заказа интернет-магазина: здесь появляется функция подсчёта суммы с налогом.

К концу модуля читатель умеет:

- запускать код в Node.js тремя способами: выражением, файлом и в REPL;
- описать проект в `package.json` и запускать скрипты через `npm run`;
- различать ES-модули и CommonJS;
- читать аргументы командной строки и переменные из `.env`, писать тест на `node:test`.

## Зачем это нужно

Любой код нужно где-то выполнять. В JavaScript есть два основных «хозяина»: браузер и Node.js. Node.js проще для старта: ему не нужны HTML-страница и сервер, достаточно файла и терминала. Все примеры этого трека запускаются в Node.js.

## Проверка установки

```text
$ node -v
v24.15.0
$ npm -v
11.12.1
```

Node.js ставится установщиком с nodejs.org или менеджером версий (`nvm`, `fnm`); npm приходит вместе с ним. Для обучения берите версию LTS (долгосрочной поддержки).

## Три способа выполнить код

**Выражение из командной строки.** `-p` печатает результат, `-e` только выполняет:

```text
$ node -p "1 + 1"
2
$ node -e "console.log(typeof window, typeof globalThis, typeof process)"
undefined object object
```

Здесь видно главное отличие от браузера: `window` не определён, зато есть `globalThis` и `process`.

**Файл.** Создайте `args.js`:

```js
console.log(process.argv.slice(2));
console.log(typeof require, typeof module);
```

```text
$ node args.js a --flag=1 "b c"
[ 'a', '--flag=1', 'b c' ]
function object
```

`process.argv` — массив аргументов: в позициях 0 и 1 лежат пути к Node.js и к скрипту, поэтому `slice(2)` оставляет только пользовательские. Аргумент в кавычках (`"b c"`) приходит одной строкой.

**REPL (интерактивная консоль).** Команда `node` без аргументов открывает приглашение `>`, где каждое выражение сразу выполняется и печатается:

```text
$ node
> [1, 2, 3].map(n => n * 2)
[ 2, 4, 6 ]
> .exit
```

Вывод `Welcome to Node.js v24.15.0.` появляется при запуске. REPL удобен для быстрых проверок.

## package.json

Файл `package.json` описывает проект. Создадим его командой `npm init -y` (ответы по умолчанию):

```json
{
  "name": "js01",
  "version": "1.0.0",
  "description": "",
  "main": "args.js",
  "scripts": {
    "test": "echo \"Error: no test specified\" && exit 1"
  },
  "keywords": [],
  "author": "",
  "license": "ISC",
  "type": "commonjs"
}
```

Имя берётся из имени папки, `main` — из найденного файла. Главные поля:

- `scripts` — именованные команды, запуск `npm run <имя>`; `npm test` — сокращение для `npm run test`.
- `type` — формат `.js`-файлов: `"commonjs"` (так в этом опыте) или `"module"`.
- `dependencies`/`devDependencies` — зависимости, которые появляются после `npm install <пакет>` (в этом опыте пакеты не ставились).

## ES-модули и CommonJS

Включим современный формат модулей: `npm pkg set type=module` изменяет `package.json`. Теперь `.js` — это модуль ES:

```js
// esm.js
import { argv } from 'node:process';
console.log(typeof require, typeof module);
console.log(import.meta.filename.endsWith('esm.js'), import.meta.dirname === process.cwd());
const r = await Promise.resolve('top-level await works');
console.log(r);
console.log(this);
```

```text
$ node esm.js
undefined undefined
true true
top-level await works
undefined
```

- `require` и `module` в ESM не определены.
- `import.meta.filename` и `import.meta.dirname` дают путь к файлу и его папке.
- `await` работает на верхнем уровне файла без обёртки `async`.
- `this` на верхнем уровне модуля равен `undefined`.

Если в таком проекте написать `const fs = require('node:fs')`, получится ошибка:

```text
ReferenceError: require is not defined in ES module scope, you can use import instead
```

Для старого формата можно переименовать файл в `.cjs`: он всегда читается как CommonJS, и `require` в нём работает. Файл `.mjs` всегда читается как ESM. Подробнее о различиях — в [продвинутой теории](advanced.ru.md#esm-и-commonjs-различия).

## Скрипты и встроенные возможности Node.js

Скрипты в `package.json` и встроенный тестовый раннер:

```js
// tests/a.test.js
import { test } from 'node:test';
import assert from 'node:assert/strict';
test('sum', () => { assert.equal(1 + 1, 2); });
```

```text
$ npm pkg set scripts.test="node --test"
$ npm test
> js01@1.0.0 test
> node --test

✔ sum (0.5892ms)
ℹ tests 1
ℹ pass 1
ℹ fail 0
```

`node --test` сам находит файлы `*.test.js` и в папках `test`/`tests` и запускает их. Другие полезные встроенные возможности:

```text
$ node --run hi          # запустить скрипт hi из package.json без npm
hi from script
$ printf 'GREETING=hi\nN=5\n' > .env
$ node --env-file=.env -p "process.env.GREETING + process.env.N"
hi5
```

`--env-file` загружает переменные окружения из файла. Значения всегда строки: `N=5` приходит как `'5'`. Файл `.env` с секретами нельзя добавлять в Git.

## Аналогия: мастерская и инструкция к ней

Node.js — мастерская с инструментами: сам по себе он ничего не делает, пока ему не дали заказ (файл). `package.json` — листок на двери мастерской: как называется проект, какие команды здесь принято выполнять (`scripts`), какие запасы нужны (зависимости) и в каком формате лежат чертежи (`type`). Переменные окружения похожи на записки на стене: их читают все, но каждая записка — просто текст.

```mermaid
flowchart LR
    F["cli.js"] --> N["node"]
    A["argv: 10 5.5 4.5 --rate 8"] --> N
    E[".env: TAX_RATE=20"] -->|"--env-file"| N
    P["package.json: type=module"] --> N
    N --> O["items, net, rate, total"]
```

## Сценарий: консольный расчёт суммы заказа

Мини-утилита `shop-cli` складывает цены из аргументов и добавляет налог. Ставку можно задать флагом `--rate` или переменной `TAX_RATE` из файла `.env`; сама формула вынесена в модуль `price.js`, чтобы её можно было проверить тестом. Все файлы лежат в одной папке (Node.js 24.14, `npm init -y` создаёт начальный `package.json`, затем в нём заданы `type` и `scripts`). Строки `// имя` разделяют файлы:

```js
// package.json
{
  "name": "shop-cli",
  "version": "1.0.0",
  "type": "module",
  "scripts": { "total": "node cli.js", "test": "node --test" }
}

// price.js
// Pure function: easy to test without running the CLI.
export function withTax(net, ratePercent) {
  return Math.round(net * (1 + ratePercent / 100) * 100) / 100;
}

// cli.js
import { parseArgs } from 'node:util';
import { withTax } from './price.js';

const { values, positionals } = parseArgs({
  allowPositionals: true,
  options: { rate: { type: 'string', short: 'r' } },
});

// Values from .env or flags are always strings.
const rate = Number(values.rate ?? process.env.TAX_RATE ?? 0);
const net = positionals.map(Number).reduce((a, b) => a + b, 0);
console.log(`items: ${positionals.length}, net: ${net}, rate: ${rate}%, total: ${withTax(net, rate)}`);

// tests/price.test.js
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { withTax } from '../price.js';

test('adds tax and rounds to cents', () => {
  assert.equal(withTax(10, 20), 12);
  assert.equal(withTax(19.99, 7.5), 21.49);
});

// .env
TAX_RATE=20
```

```text
$ node cli.js 10 5.5 4.5
items: 3, net: 20, rate: 0%, total: 20
$ node --env-file=.env cli.js 10 5.5 4.5
items: 3, net: 20, rate: 20%, total: 24
$ node --env-file=.env cli.js -r 5 10 5.5 4.5
items: 3, net: 20, rate: 5%, total: 21
$ npm run -s total -- 100 --rate 8
items: 1, net: 100, rate: 8%, total: 108
$ node cli.js --bogus 1
TypeError [ERR_PARSE_ARGS_UNKNOWN_OPTION]: Unknown option '--bogus'. To specify a positional argument starting with a '-', place it at the end of the command after '--', as in '-- "--bogus"
$ node -p "Object.keys(require('./price.js'))"
[ 'withTax' ]
$ npm test
✔ adds tax and rounds to cents (1.3892ms)
ℹ tests 1
ℹ pass 1
ℹ fail 0
```

### Разбор

- `"type": "module"` делает файлы `.js` ES-модулями: работают `import` и `export`, а `require` в файле не определён. Строка `import { withTax } from './price.js'` требует расширения: в ESM оно обязательно.
- Без флага и без `.env` ставка равна 0 и итог 20: `values.rate ?? process.env.TAX_RATE ?? 0` берёт первое определённое значение. С `--env-file=.env` Node.js добавляет `TAX_RATE=20` в `process.env`, итог 24. Флаг `-r 5` приоритетнее переменной (итог 21): порядок в выражении задаёт приоритет.
- И флаги, и значения из `.env` приходят строками, поэтому ставка превращается в число через `Number(...)`. Без этого `"20" / 100` сработало бы случайно, а `"20" + 1` дало бы `"201"`.
- `npm run -s total -- 100 --rate 8` запускает скрипт из `package.json`; всё после `--` передаётся самому скрипту, `-s` убирает служебные строки npm. Неизвестный флаг `--bogus` `parseArgs` отвергает с понятной ошибкой `ERR_PARSE_ARGS_UNKNOWN_OPTION` (процесс завершается кодом 1).
- `require('./price.js')` из CommonJS-кода в Node.js 24 загружает ES-модуль синхронно и возвращает `[ 'withTax' ]`, если в модуле нет `await` верхнего уровня. Это отличается от ошибки `require is not defined`, которая возникает, когда `require` вызывают внутри самого ES-модуля.
- Тест лежит в `tests/` и называется `*.test.js`, поэтому `node --test` находит его сам. Он проверяет и округление до копеек: `19.99` с налогом 7.5% равно `21.49`.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| быстро проверить выражение | `node -p "..."` или REPL | без файла |
| одноразовый скрипт | `node file.js` | нет настроек |
| проект с командами | `package.json` и `npm run` | единая точка входа |
| настройки без правки кода | `--env-file` и `process.env` | значения вне кода |
| проверка функции | `node --test` | встроено, без зависимостей |
| сложный разбор аргументов | `parseArgs` или библиотека | валидация и справка |

Сравнение: Node.js — не единственная среда. Deno и Bun запускают тот же язык и включают тесты и менеджер пакетов в себя, браузер выполняет код без файловой системы и `process`. Для Python аналогичный набор — интерпретатор, `pyproject.toml` и `uv` ([Python](../../../python/overview.ru.md)), для C# — `dotnet` и файл проекта. Главное отличие JavaScript: один язык работает и в браузере, и на сервере, а набор «встроенных» API зависит от среды.

## Попробуйте сами

1. Запустите `node cli.js 10 --rate 20 5` и объясните, какое значение `rate` получится.
2. Уберите `Number(...)` вокруг `values.rate ?? ...` и подставьте `+ 1` к ставке. Что выведется для `--rate 5`?
3. Замените `"type": "module"` на `"commonjs"`. Что произойдёт с `import` в `cli.js`?

<details>
<summary>Ответы</summary>

1. Аргументы `10` и `5` — позиционные, `--rate 20` — флаг: `rate` равна `20`, сумма цен 15, итог 18. `parseArgs` отделяет флаги от позиционных аргументов независимо от порядка.
2. Ставка станет строкой `"5"`, а `"5" + 1` равно `"51"`: плюс со строкой склеивает, а не складывает. Приведение к числу нужно сразу при чтении.
3. Файл `.js` читается как CommonJS, и `import` в нём вызывает `SyntaxError: Cannot use import statement outside a module`. Либо вернуть `type: module`, либо переименовать файл в `.mjs`.

</details>

## Ошибки новичка

- ❌ Писать `require` в проекте с `"type": "module"` → ✅ использовать `import` или файл `.cjs`.
- ❌ Ждать, что `window` или `document` есть в Node.js → ✅ это браузерные объекты.
- ❌ Забывать расширение в импорте (`'./lib'`) → ✅ в ESM нужно `'./lib.js'` (подробнее в [продвинутой теории](advanced.ru.md#импорт-файлов-и-json)).
- ❌ Считать `process.argv[0]` первым аргументом пользователя → ✅ пользовательские начинаются с индекса 2.
- ❌ Коммитить `.env` → ✅ добавлять в `.gitignore`.

## Итоги

- Node.js выполняет код тремя способами: `node -p/-e`, файл, REPL.
- `package.json` описывает проект: `scripts`, `type`, зависимости; `npm run` и `node --run` запускают скрипты.
- В ES-модулях нужны `import`/`export` и расширения в путях, а `require` недоступен; CommonJS можно использовать через `.cjs`.
- Аргументы (`process.argv`, `parseArgs`) и переменные окружения (`--env-file`) приходят строками.
- Встроенный раннер `node --test` проверяет функции без сторонних пакетов.

**Дальше:** в сценарии строка `"5" + 1` дала `"51"`, а `20 / 100` дало число. Что такое типы значений в JavaScript и когда они приводятся друг к другу, объясняет [модуль 02](../02-types-and-values/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — различия ESM и CommonJS, импорт, коды возврата
- Следующий модуль: [02 · Типы и значения](../02-types-and-values/overview.ru.md)
- Сравнение: [Python и uv](../../../python/overview.ru.md) — аналогичный набор инструментов

## Источники

- [Node.js: Command-line API](https://nodejs.org/docs/latest-v24.x/api/cli.html)
- [Node.js: Modules: ECMAScript modules](https://nodejs.org/docs/latest-v24.x/api/esm.html)
- [Node.js: Test runner](https://nodejs.org/docs/latest-v24.x/api/test.html)
- [Node.js: Process (`process.argv`)](https://nodejs.org/docs/latest-v24.x/api/process.html#processargv)
- [npm: package.json](https://docs.npmjs.com/cli/v11/configuring-npm/package-json)
