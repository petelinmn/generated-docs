---
title: "Security: basics"
lang: en
track: javascript
kind: module
doc: basics
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-24
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A first acquaintance. All the examples were run on Node.js 24.15 in an isolated folder; dangerous techniques are shown on harmless data.

## What this module is about

Every program accepts data from outside and any such value may turn out to be an attack. The module covers four groups of common mistakes — injections, cross-site scripting (XSS), unsafe paths and secrets — and shows habits that close most threats. This uses knowledge of string conversion ([module 08](../08-strings-numbers-dates-regex/basics.en.md)), paths and files ([module 16](../16-nodejs-files-streams-processes/basics.en.md)), `innerHTML` in the browser ([module 17](../17-browser-dom-and-events/basics.en.md)) and prototypes ([module 05](../05-objects-and-prototypes/basics.en.md)).

By the end of the module the reader can:

- explain why string concatenation in SQL is dangerous and apply parameters;
- escape output in HTML and not insert foreign data through `innerHTML`;
- check paths for leaving a directory, store passwords as a salted hash and compare values in constant time;
- tell `Math.random` from `crypto`, recognize prototype pollution.

## Threat model

Before defending, name what you protect (data, sessions, the server), from whom (an anonymous user, a signed-in user, a dependency) and through which inputs (a request, a file, a variable, an API response). The trust boundary runs where data arrives from outside; at it data is **validated**, and when it is output into another context it is **encoded** (escaped).

## Injections

An injection is when untrusted data becomes part of an interpreted command.

### SQL

```js
import { DatabaseSync } from "node:sqlite";

const db = new DatabaseSync(":memory:");
db.exec("create table users (id integer primary key, name text, secret text)");
const insert = db.prepare("insert into users (name, secret) values (?, ?)");
insert.run("alice", "alice-secret");
insert.run("bob", "bob-secret");

const name = "x' OR '1'='1";                    // attacker-controlled input

// Vulnerable: the input becomes part of the SQL text
const bad = db.prepare(`select name from users where name = '${name}'`).all();
console.log(bad.map((r) => r.name));

// Safe: the input is passed as a parameter, never parsed as SQL
const good = db.prepare("select name from users where name = ?").all(name);
console.log(good.map((r) => r.name));
```

```text
[ 'alice', 'bob' ]
[]
```

In the first query the input `x' OR '1'='1` turned the condition into "always true" and all rows came back. A parameterized query passes the value separately from the SQL text, so it is never parsed as SQL. (The example uses the built-in `node:sqlite` module in Node.js 24; the same rules apply to any driver: `$1` in `pg`, `?` in `mysql2`.)

### Shell commands

```js
import { execSync, execFileSync } from "node:child_process";

const input = "friend && echo INJECTED";       // attacker-controlled input

// Vulnerable: the string goes through a shell
const out = execSync(`echo hello ${input}`, { encoding: "utf8" });
console.log(out.split(/\r?\n/).map((s) => s.trim()).filter(Boolean));

// Safe: no shell, the input is a single argument
const safe = execFileSync(process.execPath, ["-p", "process.argv[1]", input], { encoding: "utf8" });
console.log(JSON.stringify(safe.trim()));
```

```text
[ 'hello friend', 'INJECTED' ]
"friend && echo INJECTED"
```

`exec` and `execSync` run a string through a shell: `&&`, `;`, `|`, backticks are executed. `execFile` and `spawn` (without `shell: true`) pass arguments directly, and the whole string remains a single argument. If you do not need a command, do not run one at all; use a Node.js API.

## XSS

Cross-site scripting is untrusted data output into HTML in a way that the browser executes as code.

```js
const escapeHtml = (s) =>
  String(s).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[c]);

const comment = `<img src=x onerror="alert(1)">`;       // user-controlled input
console.log(`<p>${comment}</p>`);                        // the browser would run onerror
console.log(`<p>${escapeHtml(comment)}</p>`);            // shown as text

// an attribute context needs the quotes escaped too
const title = `" onmouseover="alert(1)`;
console.log(`<a title="${escapeHtml(title)}">link</a>`);
```

```text
<p><img src=x onerror="alert(1)"></p>
<p>&lt;img src=x onerror=&quot;alert(1)&quot;&gt;</p>
<a title="&quot; onmouseover=&quot;alert(1)">link</a>
```

Escape **by context**: in HTML text — `<`, `&`; in an attribute value — quotes too; in a URL — check the scheme; in JavaScript and CSS — do not insert data at all. Simpler and more reliable: a template engine with automatic escaping, and in the browser `textContent` instead of `innerHTML`. Check a user's URL against a list of schemes (`javascript:` executes code):

```js
function safeHref(input) {
  try {
    const url = new URL(input);
    return ["http:", "https:"].includes(url.protocol) ? url.href : "#";
  } catch {
    return "#";
  }
}
console.log(safeHref("https://example.com/a"));
console.log(safeHref("javascript:alert(1)"));
console.log(safeHref("  JaVaScRiPt:alert(1)"));
console.log(safeHref("/relative"));
```

```text
https://example.com/a
#
#
#
```

## Secrets

Secrets (API keys, database passwords, token signing keys) are not stored in code and the repository: take them from the environment or a vault ([recipe](../../recipes/config-from-env/overview.en.md)). Write facts to the log, not values:

```js
const key = process.env.API_KEY;
if (!key) {
  console.log("API_KEY is not set");
} else {
  console.log("key length:", key.length);               // log facts, not the secret
}
```

```text
API_KEY is not set
```

## Randomness

Session tokens, password resets, keys come only from a cryptographic generator:

```js
import { randomBytes, randomUUID, randomInt } from "node:crypto";

console.log(randomBytes(32).toString("hex").length);     // 256 bits of entropy
console.log(randomUUID().length, randomInt(1000000) < 1000000);
console.log(typeof Math.random());                       // fine for animation, never for secrets
```

```text
64
36 true
number
```

## An analogy: a factory checkpoint

Security is a checkpoint: everything that comes from outside (forms, URLs, files, answers of foreign services) is considered a stranger and is checked at the entrance. Data must not become commands: a pass in the form of a value does not give the right to open a lock. The rule of "least privilege" — the guard has the key only to his own doors — and secrets are kept in a safe, not on the wall.

```mermaid
flowchart LR
    U["untrusted input"] --> V["validate and limit"]
    V --> P["parameters / escaping / safe paths"]
    P --> S["SQL, HTML, file system, shell"]
    S -.->|"never string concatenation"| X["injection"]
```

## A scenario: checking a set of typical vulnerabilities

In `secure.js` each vulnerability is shown first on the dangerous variant and then on the safe one: SQL injection on `node:sqlite` (a built-in in-memory database), HTML escaping, leaving a directory, hashing a password through `scrypt`, random values and prototype pollution. The `node:sqlite` module in Node.js 24 prints a warning about its experimental status to `stderr`; it is not shown in the output. The script is harmless: the database is temporary and no files are read:

```js
// Security basics: injection, XSS, path traversal, secrets, randomness, prototype pollution.
import { DatabaseSync } from 'node:sqlite';
import { randomBytes, randomUUID, scryptSync, timingSafeEqual } from 'node:crypto';
import path from 'node:path';

// 1. SQL injection: string concatenation vs parameters
const db = new DatabaseSync(':memory:');
db.exec("CREATE TABLE users (name TEXT, role TEXT); INSERT INTO users VALUES ('ann','user'), ('root','admin');");
const input = "x' OR '1'='1";
const bad = db.prepare(`SELECT name FROM users WHERE name = '${input}'`).all();
const good = db.prepare('SELECT name FROM users WHERE name = ?').all(input);
console.log('concatenated:', bad.map((r) => r.name), '| parameterized:', good.length);

// 2. XSS: escape on output
const escapeHtml = (s) => s.replace(/[&<>"']/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c]);
const comment = '<script>steal()</script> "quoted"';
console.log(`<p>${escapeHtml(comment)}</p>`);

// 3. path traversal
const base = path.resolve('/srv/uploads');
const safeJoin = (name) => {
  const full = path.resolve(base, name);
  if (full !== base && !full.startsWith(base + path.sep)) throw new Error('path escapes the upload folder');
  return full;
};
for (const name of ['a.png', '../etc/passwd', 'x/../../secret']) {
  try { console.log('ok:', path.relative(base, safeJoin(name))); } catch (e) { console.log(`${name} ->`, e.message); }
}

// 4. secrets: hash passwords with a salt, compare in constant time
const hash = (pw, salt) => scryptSync(pw, salt, 32);
const salt = randomBytes(16);
const stored = hash('correct horse', salt);
const check = (pw) => timingSafeEqual(hash(pw, salt), stored);
console.log('right password:', check('correct horse'), '| wrong password:', check('guess'), '| hash bytes:', stored.length);

// 5. randomness: Math.random is predictable, crypto is not
const token = randomBytes(16).toString('hex');
console.log('token length:', token.length, '| uuid format ok:', /^[0-9a-f-]{36}$/.test(randomUUID()), '| two tokens equal:', token === randomBytes(16).toString('hex'));

// 6. prototype pollution through an unsafe merge
function unsafeMerge(target, source) {
  for (const key of Object.keys(source)) {
    if (typeof source[key] === 'object' && source[key] !== null) unsafeMerge(target[key] ??= {}, source[key]);
    else target[key] = source[key];
  }
  return target;
}
unsafeMerge({}, JSON.parse('{"__proto__": {"isAdmin": true}}'));
console.log('a new empty object is admin:', ({}).isAdmin === true);
delete Object.prototype.isAdmin;
const safe = Object.create(null); safe.a = 1;
console.log('null-prototype object has no inherited keys:', 'toString' in safe, '| Map avoids the problem:', new Map([['__proto__', 1]]).get('__proto__'));

// 7. secrets do not belong in code
console.log('API key from the environment:', process.env.API_KEY ? 'set' : 'not set (fail early)');
```

```text
concatenated: [ 'ann', 'root' ] | parameterized: 0
<p>&lt;script&gt;steal()&lt;/script&gt; &quot;quoted&quot;</p>
ok: a.png
../etc/passwd -> path escapes the upload folder
x/../../secret -> path escapes the upload folder
right password: true | wrong password: false | hash bytes: 32
token length: 32 | uuid format ok: true | two tokens equal: false
a new empty object is admin: true
null-prototype object has no inherited keys: false | Map avoids the problem: 1
API key from the environment: not set (fail early)
```

### Walkthrough

- Injection: the string `x' OR '1'='1` when substituted into a query changes its meaning — the condition becomes always true and the query returned `ann` and `root`. A query with the parameter `?` passes the value separately from the query text, so the same value is treated as a name that does not exist (`0` rows). The rule: data and a command are never glued with a string — neither in SQL nor in shell commands nor in HTML.
- XSS: the function `escapeHtml` replaces `&`, `<`, `>`, quotes and `<script>` becomes visible text. Escaping is needed at the moment of output and for the right context (text, attribute, URL, JavaScript). It is simpler to use `textContent` and frameworks that escape by default ([module 17](../17-browser-dom-and-events/basics.en.md)); the Content-Security-Policy header additionally limits the damage.
- Path traversal: the file name `../etc/passwd` after `path.resolve` points outside the upload folder. The check "the resulting path starts with the base directory and a separator" rejects `../etc/passwd` and `x/../../secret` and lets `a.png` through. The resulting normalized path has to be checked, not a search for the substring `..` in the name.
- Passwords are stored not as plain text and not with an ordinary hash but with a slow salted hash (`scrypt` with a random salt): identical passwords give different records and guessing is expensive. Comparison through `timingSafeEqual` takes the same time regardless of where the first difference is, which closes timing attacks. In practice proven libraries and standard algorithms (`argon2`, `scrypt`, `bcrypt`) are taken and own schemes are not invented.
- Tokens and session identifiers are created by `crypto.randomBytes` and `randomUUID`: they come from a cryptographic randomness source. `Math.random` is predictable and unfit for security. Two 16-byte tokens did not coincide and the length of the hex string is `32`.
- Prototype pollution: a recursive merge without key checks accepted `__proto__` from JSON and wrote `isAdmin: true` into `Object.prototype`, after which any new empty object "became an administrator". Protection: skip the keys `__proto__`, `constructor`, `prototype`; create dictionaries through `Object.create(null)` or `Map`; do not write your own deep merge without need. Secrets (API keys, database passwords) are read from environment variables and fail early if they are missing; they are not put into the repository.

## When to use what

| Threat | Protection | Why |
|---|---|---|
| SQL injection | parameterized queries | data separate from the command |
| shell-command injection | `execFile` with an array, no `sh -c` | no shell parsing |
| XSS | `textContent`, escaping, CSP | text stays text |
| leaving a directory | `path.resolve` and a prefix check | a normalized path |
| passwords | `scrypt`/`argon2`/`bcrypt` with salt | guessing is expensive |
| tokens | `crypto.randomBytes`, `randomUUID` | unpredictability |
| prototype pollution | forbid `__proto__`, `Map`, `Object.create(null)` | no effect on all objects |
| secrets | environment variables, a secrets manager | not in code and not in Git |
| vulnerable packages | `npm audit`, updates, a lock file | the supply chain |

Comparison: the same classes of vulnerabilities exist in any language (rankings like the OWASP Top 10 are common), while JavaScript adds special ones: XSS in the browser, prototype pollution and the supply chain through a huge number of npm packages. In C# and Python the similar protections are parameters in ADO.NET and DB-API ([Python: databases](../../../python/modules/20-databases/basics.en.md)); more about the principles is in the general tracks [application security](../../../application-security/overview.en.md) and [cryptography](../../../cryptography/overview.en.md).

## Try it yourself

1. What will the parameterized query return for `input = "ann"`?
2. What will `safeJoin('a/../b.png')` return and why is it allowed?
3. Why must hashes not be compared through `===` when security matters?

<details>
<summary>Answers</summary>

1. One row `ann`: the parameter is passed as a value and the query looks for exactly such a name.
2. The path `/srv/uploads/b.png`: after normalization the result stays inside the directory, so a name with `..` is allowed if it does not cross the boundary.
3. `===` stops at the first difference and by response time a value can be guessed character by character; `timingSafeEqual` compares everything in the same time.

</details>

## Beginner mistakes

- String concatenation in SQL, commands and HTML.
- Trusting fields that are "hidden in the form" or came from headers.
- A secret in code, in command-line arguments, in a log.
- Home-made cryptography and `Math.random` for tokens.
- Detailed error messages with internals sent outside.

## Summary

- Everything that came from outside is untrusted: it is checked and limited at the entrance.
- Data and commands are not glued with a string: parameters for SQL, `textContent` or escaping for HTML, an argument array for processes.
- Paths are normalized and checked so that the result stays inside the allowed directory.
- Passwords are stored as a slow salted hash, tokens are taken from `crypto`, secrets from the environment.
- Dangerous keys (`__proto__`) are cut off when merging objects; dependencies are updated and checked.

**Next:** all the parts are assembled: types, functions, asynchrony, I/O, tests, security. [Module 21](../21-http-service/basics.en.md) joins them in one service that accepts HTTP requests, validates data and answers with JSON.

## Related materials

- [Advanced theory](advanced.en.md) · [Expert theory](expert.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- [Configuration from the environment](../../recipes/config-from-env/overview.en.md)
- [17 · Browser: DOM and events](../17-browser-dom-and-events/overview.en.md)

## Sources

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [OWASP: Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Injection_Prevention_Cheat_Sheet.html)
- [OWASP: Cross Site Scripting Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [Node.js: child_process.execFile](https://nodejs.org/api/child_process.html#child_processexecfilefile-args-options-callback)
- [Node.js: SQLite](https://nodejs.org/api/sqlite.html)
- [Node.js: crypto.randomBytes](https://nodejs.org/api/crypto.html#cryptorandombytessize-callback)
