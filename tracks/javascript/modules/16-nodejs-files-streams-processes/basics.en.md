---
title: "Node.js: files, streams, processes: basics"
lang: en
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

# Node.js: files, streams, processes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Modules](../09-modules/overview.en.md), [12 · Promises and async/await](../12-promises-and-async-await/overview.en.md), [14 · Errors and debugging](../14-errors-and-debugging/overview.en.md) · **Time:** ~2.5 h

All examples were run on Node.js 24.15 (Windows) in a folder with a `package.json` (`{"type": "module"}`). Paths in the output are normalized to `/`.

## What this module is about

Server programs constantly need files, large data streams and other processes: export orders, compress a report, run an external utility. The module explains the modules `fs`, `path`, streams, `child_process` and proper process termination. I/O operations are asynchronous ([module 12](../12-promises-and-async-await/basics.en.md)) and do not block the event loop ([module 13](../13-event-loop-and-concurrency/basics.en.md)); file-system errors carry a code as in [module 14](../14-errors-and-debugging/basics.en.md); line-by-line iteration uses `for await` from [module 11](../11-iterators-and-generators/basics.en.md).

By the end of the module the reader can:

- read and write files through `fs/promises` and handle errors by code (`ENOENT`);
- read large files as a stream and build a `pipeline` with transformation and compression;
- assemble paths through `path` without gluing strings;
- start processes and end the program with an exit code.

## Why it matters

Almost every Node.js program reads and writes files, gets parameters and the environment, and exits with a code. This is the basis of console tools and services.

## Three styles of fs

```js
import fs from 'node:fs';
import fsp from 'node:fs/promises';
const text = fs.readFileSync('a.txt', 'utf8');                 // synchronous
fs.readFile('a.txt', 'utf8', (err, data) => { /* callback */ });   // callbacks
const text2 = await fsp.readFile('a.txt', 'utf8');              // promises
```

- **Synchronous** functions block the event loop ([module 13](../13-event-loop-and-concurrency/basics.en.md#blocking-the-loop)): acceptable in startup scripts and CLIs, but not in server handlers.
- **Callbacks** are the old style (`(err, data)`), almost unneeded today.
- **`node:fs/promises`** is the default style for new code.

## Reading and writing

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

- `writeFile` creates or **overwrites** a file, `appendFile` adds to the end.
- `readFile(path, 'utf8')` returns a string; without an encoding — a `Buffer` (bytes, `length` `18`).
- `stat` gives metadata: `isFile()`, `isDirectory()`, `size`, `mtime`.
- `mkdtemp` creates a temporary folder with a unique name — handy for tests and scripts.

Other operations: `rename`, `copyFile`, `rm`, `access`. Writing with the flag `'a'`: `fs.writeFileSync(f, 'b', { flag: 'a' })` appends to the end (in the experiment `a` + `b` → `ab`).

## Directories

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

- `mkdir(…, { recursive: true })` creates the whole chain and does not fail if the folder exists.
- `readdir` returns names; `{ recursive: true }` walks deep; `{ withFileTypes: true }` gives `Dirent` objects with `isDirectory()`.
- `JSON.parse(await readFile(…, 'utf8'))` is the typical way to read a JSON file.

Deletion: `await fsp.rm(dir, { recursive: true, force: true })`. Without `force` a missing path gives `ENOENT`, and a non-empty folder without `recursive` gives an error.

## Paths: the path module

Paths are built with `path`, not with strings: the separator depends on the OS.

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

(On Windows `path.join` gives `b\c.txt`; the output is normalized to `/`.)

- `join` joins and normalizes (`..` is collapsed), `resolve` builds an absolute path from the current directory.
- `basename`, `extname`, `dirname`, `parse` take a path apart; the extension of `file.tar.gz` is `.gz`.
- `path.posix` and `path.win32` give the behavior of a specific OS regardless of the current one.
- ES modules have no `__dirname`: use `import.meta.dirname` and `import.meta.filename` ([module 09](../09-modules/basics.en.md)); from `import.meta.url` a path is obtained with `fileURLToPath`.

## File system errors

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

- Errors carry a stable `code`: `ENOENT` (no file), `EEXIST` (already exists), `EACCES` (no permission), `EISDIR`, `ENOTEMPTY`.
- Checking "does the file exist" **before** an action (`existsSync`, `access`) creates a race: between the check and the action the file may change. It is more reliable to perform the action and handle the error.

## The process, the environment, arguments

```js
import process from 'node:process';
console.log(process.argv.length >= 2, typeof process.pid, process.platform, typeof process.cwd(), process.version.startsWith('v24'));
process.env.NEW_VAR = 42; console.log(typeof process.env.NEW_VAR, process.env.NEW_VAR, 'MISSING' in process.env, process.env.MISSING ?? 'default');
```

```text
true number win32 string true
string 42 false default
```

- `process.argv` is an array: the path to `node`, the path to the script, then your arguments.
- `process.env` is an object of environment variables; values are **always strings** (the number `42` became the string `'42'`), a missing variable is `undefined`.
- `process.cwd()` is the current directory, `process.platform` is `'win32'`, `'linux'`, `'darwin'`.
- A settings file: `node --env-file=.env app.js` loads `KEY=value` pairs into `process.env` (in the experiment `API_KEY=secret123`, quoted values without quotes; comments are skipped; a missing file is a `not found` error, and `--env-file-if-exists` skips it).

> Keep secrets in `.env` and add the file to `.gitignore`: it must not get into the repository.

## Exit codes

```js
process.on('exit', c => console.log('exit', c));
process.exitCode = 2;   // set the code without stopping work
// process.exit(1)       // an immediate exit: unfinished operations are lost
```

- `0` is success, a nonzero code is an error; CI and the shell rely on it.
- Prefer `process.exitCode = N` and a natural finish: `process.exit()` cuts work off and can lose unsent data.
- The `exit` event receives the final code.

## An analogy: a water pipe and a jerrycan

`readFile` is drawing water into a jerrycan entirely: fast and simple but the jerrycan must hold everything. A stream is a water pipe: water flows in portions (chunks), it can be filtered and compressed on the way (`Transform`, `gzip`), and if the receiving side cannot keep up, the tap slows itself down (backpressure). A child process is a separate workshop to which a task is passed and from which a result and a return code are received.

```mermaid
flowchart LR
    F["orders.csv"] -->|"createReadStream"| T["Transform: toUpperCase"]
    T --> G["createGzip"]
    G --> W["orders.csv.gz"]
    F -.->|"readline: line by line"| S["sum of qty * price"]
```

## A scenario: exporting orders: reading, compression, starting a process

The script creates a temporary folder, writes a CSV of 100,000 orders (about 1.3 MB), computes a total by line-by-line reading, compresses the file through `pipeline`, atomically writes a report, shows file-system errors, paths, starting a child process and termination. The file `files.js`:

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

### Walkthrough

- `mkdtemp` creates a unique temporary folder and `writeFile` writes the file entirely: this suits small data. `stat` returns the size (`1270908` bytes). At the end the folder is removed (`rm` with `recursive`) and the script checks it: `stat(...)` on a removed path is rejected and turned into `null`.
- Line-by-line reading through `readline` and `for await` keeps one line in memory rather than 1.3 MB: this is how files larger than memory are processed. The result `rows: 100000` and the sum `785000000` were computed without loading the whole file.
- `pipeline(reader, Transform, gzip, writer)` connects streams, accounts for backpressure and, most importantly, closes all streams and passes the error of any link to a single `await`; manual `a.pipe(b).pipe(c)` does not propagate errors. The `.gz` file turned out to be less than a third of the original and the first line after unpacking is `ID,QTY,PRICE` (the uppercase transformation applied).
- The report is first written to a temporary file and then `rename` replaces the real one with it: renaming within one file system is atomic, so a reader never sees a half-written `report.json`. In the directory listing `orders.csv`, `orders.csv.gz`, `report.json` remain — there is no temporary file.
- File-system errors carry a code: `ENOENT` (no such file or directory) for reading a missing file and `ENOENT` also for writing to a missing directory (`fs` does not create the directory itself; `mkdir(..., { recursive: true })` is needed). By the code, not by the message text, it is decided what to do (`EACCES` — no permission, `EEXIST` — already exists).
- `path.join` and `path.resolve` assemble paths without gluing strings by hand; the scenario uses `path.posix` so that the output does not depend on the system, while plain `path` uses the system separator: the last value in the output line is `path.sep`, the run was on Windows (`\`), on Linux it will be `/`. The extension of `x/y.tar.gz` is only `.gz`.
- `execFile` starts another program (here Node.js itself), passes arguments as an array (no shell, hence no command injection), returns `stdout`; on a non-zero exit code the promise is rejected and `e.code` equals `3`. `process.exitCode = ...` sets the exit code and lets the process end naturally; `process.exit()` cuts it off without waiting for stream writes.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a small file | `readFile`, `writeFile` | simple |
| a large file, line-by-line processing | `readline` + `for await` | constant memory |
| a chain of transformations | `pipeline` | errors and stream closing |
| a file must not be visible partially | write to a temporary file and `rename` | atomicity |
| a path | `path.join`, `path.resolve` | separators and `..` |
| call an external program | `execFile` with an argument array | no shell |
| exit with a code | `process.exitCode` | lets streams finish |
| computation on several cores | `worker_threads` | ([module 13](../13-event-loop-and-concurrency/basics.en.md)) |

Comparison: in Python the same tasks are solved by `pathlib`, `open` with a context manager and `subprocess` ([Python: files](../../../python/modules/11-files-and-io/basics.en.md)); in C# by `System.IO`, `Stream` and `Process`. The feature of Node.js is streams and asynchronous I/O by default. For working with files in [Linux](../../../linux/modules/02-filesystem/basics.en.md) permissions and owners matter: the `EACCES` error corresponds to the denial of access discussed there.

## Try it yourself

1. What will `await readFile(csv, 'utf8')` do for a 5 GB file and how to read it safely?
2. Replace `pipeline(...)` with `createReadStream(csv).pipe(createGzip()).pipe(createWriteStream(gz))` and use a missing input file. What happens to the error?
3. Why must `execFile('sh', ['-c', 'ls ' + userInput])` not be written?

<details>
<summary>Answers</summary>

1. The operation will fail with an error (the string is longer than allowed) or take gigabytes of memory. The safe way is a stream: `createReadStream` with `readline` or `pipeline`.
2. With `.pipe` the reader's error does not reach a `try/catch` around `await`: it becomes an unhandled `error` event and can bring down the process. `pipeline` collects the error into a single promise.
3. The string goes to a shell and input like `; rm -rf ~` will run as a command (command injection). It is safe to pass arguments as an array without a shell: `execFile('ls', [userInput])`.

</details>

## Beginner mistakes

- ❌ Joining paths with strings (`dir + '/' + name`) → ✅ `path.join`.
- ❌ Reading a big file whole → ✅ a stream ([advanced theory](advanced.en.md#streams)).
- ❌ Synchronous `fs` in a request handler → ✅ `fs/promises`.
- ❌ Checking `existsSync` and then reading → ✅ read and catch `ENOENT`.
- ❌ Treating `process.env.PORT` as a number → ✅ `Number(process.env.PORT)`.
- ❌ Committing `.env` with secrets → ✅ `.gitignore`.

## Summary

- `fs/promises` reads and writes files whole; large data is processed with streams and `readline`.
- `pipeline` connects streams, accounts for backpressure and passes errors to a single `await`.
- A file is replaced atomically: a temporary file and `rename`; file-system errors are told apart by `code`.
- Paths are assembled by `path`, external programs started by `execFile` with an argument array.
- A program is ended with `process.exitCode`, not `process.exit()`.

**Next:** in the scenario the script worked with local files and processes while the browser is the main environment for interfaces. How JavaScript works with a page: the DOM tree, events and handlers, is explained by [module 17](../17-browser-dom-and-events/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md) — streams, `pipeline`, child processes
- Earlier: [14 · Errors and debugging](../14-errors-and-debugging/advanced.en.md#nodejs-error-codes)

## Sources

- [Node.js: File system](https://nodejs.org/docs/latest-v24.x/api/fs.html)
- [Node.js: Path](https://nodejs.org/docs/latest-v24.x/api/path.html)
- [Node.js: Process](https://nodejs.org/docs/latest-v24.x/api/process.html)
- [Node.js: Environment variables (`--env-file`)](https://nodejs.org/docs/latest-v24.x/api/cli.html#--env-fileconfig)
