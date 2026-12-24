---
title: "Node.js: файлы, потоки, процессы: основы"
lang: ru
track: javascript
kind: module
doc: basics
slug: 16-nodejs-files-streams-processes
part: 2
tags: [fs, fs-promises, path, process, env, exit-code, error-codes]
versions: "Node.js 24.15 LTS"
status: draft
updated: 2026-12-24
---

# Node.js: файлы, потоки, процессы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [09 · Модули](../09-modules/overview.ru.md), [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md), [14 · Ошибки и отладка](../14-errors-and-debugging/overview.ru.md) · **Время:** ~2.5 ч

Все примеры запускались на Node.js 24.15 (Windows) в папке с `package.json` (`{"type": "module"}`). Пути в выводе приведены к `/`.

## О чём этот модуль

Серверным программам постоянно нужны файлы, большие потоки данных и другие процессы: выгрузить заказы, сжать отчёт, запустить внешнюю утилиту. Модуль объясняет модули `fs`, `path`, потоки (streams), `child_process` и корректное завершение процесса. Операции ввода-вывода асинхронны ([модуль 12](../12-promises-and-async-await/basics.ru.md)) и не блокируют цикл событий ([модуль 13](../13-event-loop-and-concurrency/basics.ru.md)); ошибки файловой системы несут код, как в [модуле 14](../14-errors-and-debugging/basics.ru.md); итерация построчно использует `for await` из [модуля 11](../11-iterators-and-generators/basics.ru.md).

К концу модуля читатель умеет:

- читать и писать файлы через `fs/promises` и обрабатывать ошибки по коду (`ENOENT`);
- читать большие файлы потоком и строить `pipeline` с преобразованием и сжатием;
- собирать пути через `path`, не склеивая строки;
- запускать процессы и завершать программу кодом выхода.

## Зачем это нужно

Почти любая программа на Node.js читает и пишет файлы, получает параметры и окружение, завершается с кодом. Это основа консольных утилит и сервисов.

## Три стиля fs

```js
import fs from 'node:fs';
import fsp from 'node:fs/promises';
const text = fs.readFileSync('a.txt', 'utf8');                 // синхронно
fs.readFile('a.txt', 'utf8', (err, data) => { /* колбэк */ });   // колбэки
const text2 = await fsp.readFile('a.txt', 'utf8');              // промисы
```

- **Синхронные** функции блокируют цикл событий ([модуль 13](../13-event-loop-and-concurrency/basics.ru.md#блокировка-цикла)): допустимы в скриптах запуска и CLI, но не в обработчиках сервера.
- **Колбэки** — старый стиль (`(err, data)`), сегодня почти не нужны.
- **`node:fs/promises`** — стиль по умолчанию для нового кода.

## Чтение и запись

```js
import fsp from 'node:fs/promises';
import path from 'node:path';
import os from 'node:os';
const dir = await fsp.mkdtemp(path.join(os.tmpdir(), 'js16-'));
const f = path.join(dir, 'a.txt');
await fsp.writeFile(f, 'line1\nline2\n'); await fsp.appendFile(f, 'line3\n');
console.log(JSON.stringify(await fsp.readFile(f, 'utf8')), (await fsp.readFile(f)).constructor.name, (await fsp.readFile(f)).length);
const st = await fsp.stat(f); console.log(st.isFile(), st.isDirectory(), st.size, st.mtime instanceof Date);
```

```text
"line1\nline2\nline3\n" Buffer 18
true false 18 true
```

- `writeFile` создаёт или **перезаписывает** файл, `appendFile` добавляет в конец.
- `readFile(путь, 'utf8')` возвращает строку; без кодировки — `Buffer` (байты, `length` `18`).
- `stat` даёт метаданные: `isFile()`, `isDirectory()`, `size`, `mtime`.
- `mkdtemp` создаёт временную папку с уникальным именем — удобно для тестов и скриптов.

Другие операции: `rename`, `copyFile`, `rm`, `access`. Запись с флагом `'a'`: `fs.writeFileSync(f, 'b', { flag: 'a' })` дописывает в конец (в опыте `a` + `b` → `ab`).

## Каталоги

```js
await fsp.mkdir(path.join(dir, 'x/y/z'), { recursive: true });
await fsp.writeFile(path.join(dir, 'x/y/b.json'), '{"k":1}');
const fwd = p => p.split(path.sep).join('/');
console.log((await fsp.readdir(dir)).sort(), (await fsp.readdir(dir, { recursive: true })).map(fwd).sort());
console.log((await fsp.readdir(dir, { withFileTypes: true })).map(d => d.name + ':' + (d.isDirectory() ? 'dir' : 'file')).sort());
console.log(JSON.parse(await fsp.readFile(path.join(dir, 'x/y/b.json'), 'utf8')));
```

```text
[ 'a.txt', 'x' ] [ 'a.txt', 'x', 'x/y', 'x/y/b.json', 'x/y/z' ]
[ 'a.txt:file', 'x:dir' ]
{ k: 1 }
```

- `mkdir(…, { recursive: true })` создаёт всю цепочку и не падает, если папка уже есть.
- `readdir` возвращает имена; `{ recursive: true }` — обход вглубь; `{ withFileTypes: true }` — объекты `Dirent` с `isDirectory()`.
- `JSON.parse(await readFile(…, 'utf8'))` — типичный способ прочитать JSON-файл.

Удаление: `await fsp.rm(dir, { recursive: true, force: true })`. Без `force` отсутствующий путь даёт `ENOENT`, а непустая папка без `recursive` — ошибку.

## Пути: модуль path

Пути собирают через `path`, а не строками: разделитель зависит от ОС.

```js
console.log(path.join('a', '..', 'b', 'c.txt'), path.basename('/x/y/file.tar.gz'), path.extname('/x/y/file.tar.gz'), path.dirname('/x/y/file.txt'), path.parse('/x/y/file.txt').name);
console.log(path.posix.join('a', 'b'), path.win32.join('a', 'b'), path.isAbsolute('/a'), path.relative('/a/b', '/a/c/d'));
import { fileURLToPath } from 'node:url';
console.log(path.basename(fileURLToPath(import.meta.url)), path.basename(import.meta.dirname), path.basename(import.meta.filename));
```

```text
b/c.txt file.tar.gz .gz /x/y file
a/b a\b true ../c/d
a.js js16 a.js
```

(На Windows `path.join` выдаёт `b\c.txt`; в выводе приведено к `/`.)

- `join` соединяет и нормализует (`..` сокращается), `resolve` строит абсолютный путь от текущего каталога.
- `basename`, `extname`, `dirname`, `parse` разбирают путь; расширение у `file.tar.gz` — `.gz`.
- `path.posix` и `path.win32` дают поведение конкретной ОС независимо от текущей.
- В ES-модулях нет `__dirname`: используйте `import.meta.dirname` и `import.meta.filename` ([модуль 09](../09-modules/basics.ru.md)); из `import.meta.url` путь получают через `fileURLToPath`.

## Аналогия: водопровод и канистра

`readFile` — набрать воду в канистру целиком: быстро и просто, но канистра должна вместить всё. Поток (stream) — водопровод: вода идёт порциями (chunk), её можно фильтровать и сжимать по пути (`Transform`, `gzip`), а если принимающая сторона не успевает, кран сам притормаживает (backpressure). Дочерний процесс — отдельный цех, которому передают задание и от которого получают результат и код возврата.

```mermaid
flowchart LR
    F["orders.csv"] -->|"createReadStream"| T["Transform: toUpperCase"]
    T --> G["createGzip"]
    G --> W["orders.csv.gz"]
    F -.->|"readline: line by line"| S["sum of qty * price"]
```

## Сценарий: выгрузка заказов: чтение, сжатие, запуск процесса

Скрипт создаёт временную папку, записывает CSV на 100 000 заказов (около 1,3 МБ), считает итог построчным чтением, сжимает файл через `pipeline`, атомарно записывает отчёт, показывает ошибки файловой системы, пути, запуск дочернего процесса и завершение. Файл `files.js`:

```js
// Files, streams and processes: exporting orders.
import { mkdtemp, writeFile, readFile, rename, rm, stat, readdir } from 'node:fs/promises';
import { createReadStream, createWriteStream } from 'node:fs';
import { createInterface } from 'node:readline';
import { pipeline } from 'node:stream/promises';
import { Transform } from 'node:stream';
import { createGzip, gunzipSync } from 'node:zlib';
import { execFile } from 'node:child_process';
import { promisify } from 'node:util';
import { tmpdir } from 'node:os';
import path from 'node:path';

const dir = await mkdtemp(path.join(tmpdir(), 'orders-'));
const csv = path.join(dir, 'orders.csv');

// write a file with 100 000 rows
const rows = Array.from({ length: 100_000 }, (_, i) => `${i + 1},${(i % 5) + 1},${((i % 50) + 1) * 100}`);
await writeFile(csv, ['id,qty,price', ...rows].join('\n') + '\n', 'utf8');
console.log('size:', (await stat(csv)).size, 'bytes');

// read line by line without loading the whole file
let lines = 0, total = 0;
for await (const line of createInterface({ input: createReadStream(csv), crlfDelay: Infinity })) {
  if (lines++ === 0) continue; // header
  const [, qty, price] = line.split(',').map(Number);
  total += qty * price;
}
console.log('rows:', lines - 1, 'total:', total);

// stream pipeline: transform + gzip, with backpressure and error propagation
const upper = new Transform({ transform(chunk, _enc, cb) { cb(null, chunk.toString().toUpperCase()); } });
const gz = path.join(dir, 'orders.csv.gz');
await pipeline(createReadStream(csv), upper, createGzip(), createWriteStream(gz));
const packed = (await stat(gz)).size;
console.log('gzip ratio ok:', packed < (await stat(csv)).size / 3, '| first line:', gunzipSync(await readFile(gz)).toString().split('\n')[0]);

// atomic replace: write a temp file, then rename
const report = path.join(dir, 'report.json');
await writeFile(report + '.tmp', JSON.stringify({ rows: lines - 1, total }));
await rename(report + '.tmp', report);
console.log((await readdir(dir)).sort());

// errors carry a code
try { await readFile(path.join(dir, 'missing.txt')); } catch (e) { console.log(e.code, e.syscall, path.basename(e.path)); }
try { await writeFile(path.join(dir, 'no', 'such', 'dir.txt'), 'x'); } catch (e) { console.log(e.code); }

// paths
console.log(path.posix.join('a', '..', 'b', 'c.txt'), path.extname('x/y.tar.gz'), path.posix.basename('/a/b.txt', '.txt'), path.posix.resolve('/srv', 'shop', '../app'), path.sep);

// child process: run a command and capture the output
const run = promisify(execFile);
const { stdout } = await run(process.execPath, ['-e', 'console.log(process.argv.slice(1).join("+"))', 'a', 'b']);
console.log('child said:', stdout.trim());
try { await run(process.execPath, ['-e', 'process.exit(3)']); } catch (e) { console.log('child exit code:', e.code); }

await rm(dir, { recursive: true });
console.log('cleaned:', !(await stat(dir).catch(() => null)));
process.exitCode = total > 0 ? 0 : 1; // let the process end naturally instead of process.exit()
```

```text
size: 1270908 bytes
rows: 100000 total: 785000000
gzip ratio ok: true | first line: ID,QTY,PRICE
[ 'orders.csv', 'orders.csv.gz', 'report.json' ]
ENOENT open missing.txt
ENOENT
b/c.txt .gz b /srv/app \
child said: a+b
child exit code: 3
cleaned: true
```

### Разбор

- `mkdtemp` создаёт уникальную временную папку, а `writeFile` пишет файл целиком: подходит для небольших данных. `stat` возвращает размер (`1270908` байт). В конце папка удаляется (`rm` с `recursive`), и скрипт проверяет это: `stat(...)` на удалённый путь отклоняется и превращается в `null`.
- Построчное чтение через `readline` и `for await` держит в памяти одну строку, а не 1,3 МБ: так обрабатывают файлы, которые больше памяти. Итог `rows: 100000`, сумма `785000000` посчитана без загрузки всего файла.
- `pipeline(читатель, Transform, gzip, писатель)` соединяет потоки, учитывает обратное давление и, главное, закрывает все потоки и передаёт ошибку любого звена в одно `await`; ручное `a.pipe(b).pipe(c)` ошибки не пробрасывает. Файл `.gz` оказался меньше трети исходного, а первая строка после распаковки — `ID,QTY,PRICE` (преобразование в верхний регистр применилось).
- Отчёт сначала пишется во временный файл, затем `rename` заменяет им настоящий: переименование в пределах одной файловой системы атомарно, поэтому читатель никогда не увидит наполовину записанный `report.json`. В листинге папки остались `orders.csv`, `orders.csv.gz`, `report.json` — временного файла нет.
- Ошибки файловой системы несут код: `ENOENT` (нет файла или каталога) для чтения несуществующего файла, `ENOENT` и для записи в несуществующий каталог (`fs` каталог сам не создаёт; нужен `mkdir(..., { recursive: true })`). По коду, а не по тексту сообщения решают, что делать (`EACCES` — нет прав, `EEXIST` — уже существует).
- `path.join` и `path.resolve` собирают пути, не склеивая строки вручную; в сценарии использован `path.posix`, чтобы вывод не зависел от системы, а обычный `path` использует разделитель системы: последнее значение в строке вывода — `path.sep`, прогон был на Windows (`\`), на Linux будет `/`. Расширение `x/y.tar.gz` — только `.gz`.
- `execFile` запускает другую программу (здесь сам Node.js), передаёт аргументы массивом (без оболочки, поэтому нет внедрения команд), возвращает `stdout`; при ненулевом коде завершения промис отклоняется, а `e.code` равен `3`. `process.exitCode = ...` задаёт код выхода и даёт процессу завершиться естественно; `process.exit()` обрывает его, не дожидаясь записи в потоки.

## Когда что использовать

| Задача | Решение | Почему |
|---|---|---|
| небольшой файл | `readFile`, `writeFile` | просто |
| большой файл, построчная обработка | `readline` + `for await` | постоянная память |
| цепочка преобразований | `pipeline` | ошибки и закрытие потоков |
| файл не должен быть виден частично | запись во временный файл и `rename` | атомарность |
| путь | `path.join`, `path.resolve` | разделители и `..` |
| вызвать внешнюю программу | `execFile` с массивом аргументов | без оболочки |
| завершить с кодом | `process.exitCode` | дописывает потоки |
| вычисления на нескольких ядрах | `worker_threads` | ([модуль 13](../13-event-loop-and-concurrency/basics.ru.md)) |

Сравнение: в Python те же задачи решают `pathlib`, `open` с контекстным менеджером и `subprocess` ([Python: файлы](../../../python/modules/11-files-and-io/basics.ru.md)); в C# — `System.IO`, `Stream` и `Process`. Особенность Node.js — потоки и асинхронный ввод-вывод по умолчанию. Для работы с файлами в [Linux](../../../linux/modules/02-filesystem/basics.ru.md) важны права и владельцы: ошибка `EACCES` соответствует отказу в доступе, о котором там говорится.

## Попробуйте сами

1. Что выведет `await readFile(csv, 'utf8')` для файла в 5 ГБ и как прочитать его безопасно?
2. Замените `pipeline(...)` на `createReadStream(csv).pipe(createGzip()).pipe(createWriteStream(gz))` и подставьте несуществующий входной файл. Что произойдёт с ошибкой?
3. Почему нельзя написать `execFile('sh', ['-c', 'ls ' + userInput])`?

<details>
<summary>Ответы</summary>

1. Операция упадёт с ошибкой (строка длиннее допустимой) или займёт гигабайты памяти. Безопасно — поток: `createReadStream` с `readline` или `pipeline`.
2. С `.pipe` ошибка читателя не попадёт к `try/catch` вокруг `await`: она станет необработанным событием `error` и может обрушить процесс. `pipeline` собирает ошибку в единый промис.
3. Строка идёт в оболочку, и ввод вида `; rm -rf ~` выполнится как команда (внедрение команд). Безопасно передавать аргументы массивом без оболочки: `execFile('ls', [userInput])`.

</details>

## Ошибки файловой системы

```js
try { await fsp.readFile(path.join(dir, 'nope')) } catch (e) { console.log(e.code, e.syscall) }
try { await fsp.mkdir(path.join(dir, 'x')) } catch (e) { console.log(e.code) }
console.log(await fsp.access(f).then(() => true, () => false), fs.existsSync(path.join(dir, 'nope')));
```

```text
ENOENT open
EEXIST
true false
```

- Ошибки несут стабильный `code`: `ENOENT` (нет файла), `EEXIST` (уже есть), `EACCES` (нет прав), `EISDIR`, `ENOTEMPTY`.
- Проверка «есть ли файл» **перед** действием (`existsSync`, `access`) создаёт гонку: между проверкой и действием файл может измениться. Надёжнее выполнять действие и обрабатывать ошибку.

## Процесс, окружение, аргументы

```js
import process from 'node:process';
console.log(process.argv.length >= 2, typeof process.pid, process.platform, typeof process.cwd(), process.version.startsWith('v24'));
process.env.NEW_VAR = 42; console.log(typeof process.env.NEW_VAR, process.env.NEW_VAR, 'MISSING' in process.env, process.env.MISSING ?? 'default');
```

```text
true number win32 string true
string 42 false default
```

- `process.argv` — массив: путь к `node`, путь к скрипту, затем ваши аргументы.
- `process.env` — объект переменных окружения; значения **всегда строки** (число `42` превратилось в строку `'42'`), отсутствующая переменная — `undefined`.
- `process.cwd()` — текущий каталог, `process.platform` — `'win32'`, `'linux'`, `'darwin'`.
- Файл настроек: `node --env-file=.env app.js` загружает пары `КЛЮЧ=значение` в `process.env` (в опыте `API_KEY=secret123`, значения в кавычках без кавычек; комментарии пропускаются; отсутствующий файл — ошибка `not found`, а `--env-file-if-exists` его пропускает).

> Секреты храните в `.env` и добавьте файл в `.gitignore`: в репозиторий он попадать не должен.

## Коды выхода

```js
process.on('exit', c => console.log('exit', c));
process.exitCode = 2;   // задать код, не прерывая работу
// process.exit(1)       // немедленный выход: незавершённые операции потеряются
```

- `0` — успех, ненулевой код — ошибка; CI и оболочка опираются на него.
- Предпочитайте `process.exitCode = N` и естественное завершение: `process.exit()` обрывает работу и может потерять неотправленные данные.
- Событие `exit` получает итоговый код.

## Ошибки новичков

- ❌ Склеивать пути строками (`dir + '/' + name`) → ✅ `path.join`.
- ❌ Читать большой файл целиком → ✅ поток ([продвинутая теория](advanced.ru.md#потоки)).
- ❌ Синхронный `fs` в обработчике запросов → ✅ `fs/promises`.
- ❌ Проверять `existsSync`, а потом читать → ✅ читать и ловить `ENOENT`.
- ❌ Считать `process.env.PORT` числом → ✅ `Number(process.env.PORT)`.
- ❌ Коммитить `.env` с секретами → ✅ `.gitignore`.

## Итоги

- `fs/promises` читает и пишет файлы целиком; большие данные обрабатывают потоками и `readline`.
- `pipeline` соединяет потоки, учитывает обратное давление и передаёт ошибки в один `await`.
- Файл заменяют атомарно: временный файл и `rename`; ошибки файловой системы различают по `code`.
- Пути собирают `path`, внешние программы запускают `execFile` с массивом аргументов.
- Программу завершают `process.exitCode`, а не `process.exit()`.

**Дальше:** в сценарии скрипт работал с локальными файлами и процессами, а браузер — главная среда для интерфейсов. Как JavaScript работает со страницей: дерево DOM, события и обработчики, объясняет [модуль 17](../17-browser-dom-and-events/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — потоки, `pipeline`, дочерние процессы
- Ранее: [14 · Ошибки и отладка](../14-errors-and-debugging/advanced.ru.md#коды-ошибок-nodejs)

## Источники

- [Node.js: File system](https://nodejs.org/docs/latest-v24.x/api/fs.html)
- [Node.js: Path](https://nodejs.org/docs/latest-v24.x/api/path.html)
- [Node.js: Process](https://nodejs.org/docs/latest-v24.x/api/process.html)
- [Node.js: Environment variables (`--env-file`)](https://nodejs.org/docs/latest-v24.x/api/cli.html#--env-fileconfig)
