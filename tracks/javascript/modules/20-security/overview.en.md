---
title: "Security"
lang: en
track: javascript
kind: module
doc: overview
slug: 20-security
part: 3
levels: [1, 2, 3, 4, 5]
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-17
---

# Security

🌐 [Русский](overview.ru.md) · **English**

> Security for Node.js applications: how to keep untrusted data from becoming code, how to protect sessions, secrets and dependencies, and which mistakes are the most common.

## In short

Almost all web application vulnerabilities are untrusted data that reached a place where it is interpreted: SQL, a shell, HTML, a file path, a request address, an object key. The basic technique is one: **separate data from code** (parameters instead of string concatenation, context-dependent escaping, schema validation of input) and give each component the minimum rights. The module covers typical vulnerabilities from the OWASP list and their defenses in Node.js 24; all dangerous examples run safely in a sandbox and never leave loopback.

## Key ideas

- Any external input is untrusted: a request body, headers, cookies, variables, files, responses of third-party APIs.
- Injections are cured by parameterization (`?` in SQL, `execFile` instead of `exec`), not by "cleaning" strings.
- XSS is cured by context-dependent escaping and CSP; CSRF by `SameSite`, an `Origin` check and a token.
- Prototype pollution is a JavaScript specialty: the `__proto__` key in an unsafe merge.
- SSRF: the server goes to someone else's address — check allowed IPs and redirects.
- Secrets belong in the environment or a vault, passwords in slow salted hashes, tokens come from `crypto`.
- Dependencies are part of your code: a lock file, `npm audit`, as few packages as possible.

## Minimal example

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

## When to use and when not to

| Situation | What to do |
|---|---|
| User data goes into a query, a shell, HTML | parameterization and escaping — always |
| You accept JSON | schema validation ([Zod](../../libraries/zod/overview.en.md)) at the boundary |
| A request to an address from the user | SSRF protection |
| Running someone else's code | isolation by a process or a container, not `vm` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | threat model, injections, XSS, secrets, randomness |
| [2. Advanced theory](advanced.en.md) | prototype pollution, SSRF, path traversal, CSRF, headers, ReDoS, passwords, dependencies |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| 6. Tests | not created yet — `/learn javascript 20-security level 6` |

## Related materials

- [Zod](../../libraries/zod/overview.en.md) — validation at the boundary
- [Fastify](../../libraries/fastify/overview.en.md)
- [Configuration from the environment](../../recipes/config-from-env/overview.en.md) — secrets
- [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md)
- [08 · Strings, numbers, dates, regular expressions](../08-strings-numbers-dates-regex/overview.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)
- [17 · Browser: DOM and events](../17-browser-dom-and-events/overview.en.md)
- [Angular security](../../../angular/modules/18-security/overview.en.md)
- Signatures and integrity: [hash functions and HMAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- How signed tokens are verified: [digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
- Mistakes around cryptography: [attacks and common mistakes](../../../cryptography/modules/11-attacks-and-pitfalls/overview.en.md)
- Application security: [Injection](../../../application-security/modules/02-injection/overview.en.md), [Cross-site scripting](../../../application-security/modules/03-xss/overview.en.md), [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
