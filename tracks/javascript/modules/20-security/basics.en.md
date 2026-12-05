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
updated: 2026-12-04
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

A first acquaintance. All the examples were run on Node.js 24.15 in an isolated folder; dangerous techniques are shown on harmless data.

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

## Beginner mistakes

- String concatenation in SQL, commands and HTML.
- Trusting fields that are "hidden in the form" or came from headers.
- A secret in code, in command-line arguments, in a log.
- Home-made cryptography and `Math.random` for tokens.
- Detailed error messages with internals sent outside.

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
