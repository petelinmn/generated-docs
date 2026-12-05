---
title: "Security: expert"
lang: en
track: javascript
kind: module
doc: expert
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-04
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Node.js 24.15.

## Reference

### Vulnerability → defense

| Vulnerability | Essence | Defense in Node.js |
|---|---|---|
| SQL injection | input got into the query text | parameters (`?`, `$1`), an ORM/query builder |
| Command injection | input got into a shell | `execFile`/`spawn` without `shell`, an argument list |
| XSS | input executed as HTML/JS | context-dependent escaping, `textContent`, CSP |
| CSRF | another site sends a request with a cookie | `SameSite`, `Origin`, a token |
| Prototype pollution | a write to `Object.prototype` | key filtering, `Map`, `--disable-proto` |
| SSRF | a request to the attacker's address | a host list, an IP check, `redirect: "manual"` |
| Path traversal | `../` leads out of the root | `resolve` + a check with a separator, `realpath` |
| ReDoS | exponential backtracking | simple patterns, a length limit, an engine without backtracking |
| Insecure deserialization | execution through data | `JSON.parse` + a schema, not `eval`/`vm` |
| Weak secrets and passwords | predictable tokens, fast hashes | `crypto.randomBytes`, `scrypt`/argon2 |
| Supply chain | a malicious dependency | a lock file, `npm ci`, `npm audit`, `--ignore-scripts` |
| Data leaks in errors | a trace to the client | generic messages outside, details in the log |

### The Node.js permission model

| Flag | What it allows |
|---|---|
| `--permission` | turns the model on: everything is forbidden except what is explicitly allowed |
| `--allow-fs-read=<path>` | reading the given paths (`*` is possible) |
| `--allow-fs-write=<path>` | writing |
| `--allow-child-process` | spawning child processes |
| `--allow-worker` | worker threads |
| `--allow-addons`, `--allow-wasi`, `--allow-inspector` | native addons, WASI, the inspector |

## Internals

**Prototypes and `__proto__`.** `__proto__` is an accessor inherited from `Object.prototype`, not an ordinary property. The literal `{ "__proto__": x }` sets the prototype, while `JSON.parse` creates an own property with that name; that is why an assignment like `target[key] = …` and a recursive `merge(target[key], …)` reach the prototype.

**The permission model.** With `--permission` the process checks access in the Node.js layer (not in the OS kernel): a forbidden read or spawn ends with an `ERR_ACCESS_DENIED` error with the `permission` field:

```js
import { spawnSync } from "node:child_process";
import path from "node:path";

const allowed = path.resolve("allowed");
const r = spawnSync(process.execPath, ["--permission", `--allow-fs-read=${allowed}`, "allowed/child.mjs"], { encoding: "utf8" });
console.log(r.stdout.trim());
```

```text
fine
ERR_ACCESS_DENIED FileSystemRead
ERR_ACCESS_DENIED ChildProcess
false
```

It is defense in depth: it does not replace a container or an OS user with minimum rights, and native code (addons) is outside its reach unless disabled.

**`vm` is not a security boundary.** A context isolates global variables, but any object that came from the outer context leads to its `Function` and then to `process`:

```js
import vm from "node:vm";

// vm is isolation of globals, not a security boundary
console.log(vm.runInNewContext("typeof process"));
console.log(vm.runInNewContext("x.constructor.constructor('return typeof process')()", { x: {} }));
```

```text
undefined
object
```

**`eval` and `new Function`** execute a string in your process with your rights:

```js
const userInput = "console.log('this ran with the full rights of your process')";
new Function(userInput)();                 // the string became code
console.log(JSON.parse("[1, 2]"));          // parse data with JSON.parse, never eval
```

```text
this ran with the full rights of your process
[ 1, 2 ]
```

The `--disallow-code-generation-from-strings` flag forbids `eval` and `new Function` in the process.

## Gotchas

### 1. Comparing secrets with `===`

Comparison time depends on the number of matching characters; use `timingSafeEqual` after comparing lengths first (otherwise the `ERR_CRYPTO_TIMING_SAFE_EQUAL_LENGTH` exception, the example is in the passwords section).

### 2. `startsWith(root)` without a separator

The directory `public-secret` begins with `public`: the check lets another directory through (the path traversal example).

### 3. `JSON.parse("{\"__proto__\": …}")` does not change the prototype by itself

What is dangerous is the subsequent unsafe merge, not the parse (the prototype pollution example).

### 4. `exec` with "clean" input

Character filtering is fragile protection; pass arguments as an array.

### 5. `redirect: "follow"` by default

`fetch` follows redirects, so a checked address can lead to an internal one.

### 6. `vm` and `Function` are not a sandbox

See the example above.

### 7. Escaping not by context

HTML escaping does not help inside `<script>`, an `onclick` handler, or an `href`/`src` attribute: there other rules and a scheme check are needed.

### 8. `npm audit` is not a guarantee

It knows only published vulnerabilities, and a dependency can be malicious without an entry in the database.

## Trade-offs and alternatives

- **helmet** and analogues set a group of headers; check that the policy suits the application.
- **argon2/bcrypt** instead of `scrypt` are external (native) packages; `scrypt` is built in and sufficient with proper parameters.
- **Isolation**: containers, separate processes with reduced rights, `--permission`, gVisor/Firecracker — for untrusted code.
- **The RE2 engine** — regular expressions without backtracking.
- **Scanners**: `npm audit`, Dependabot, Snyk, Socket; SAST — CodeQL, Semgrep.

## Interview questions

<details><summary>1. What is an injection and how do you defend against it?</summary>

Untrusted data gets into interpreted text (SQL, shell, HTML) and changes its meaning. Defense: parameterized queries, `execFile` without a shell, output escaping by context, input validation.

→ [basics](basics.en.md#injections)

</details>

<details><summary>2. How do `exec` and `execFile` differ from a security point of view?</summary>

`exec` runs a command through a shell, so metacharacters in data are executed. `execFile` and `spawn` without `shell` pass arguments directly.

→ [basics](basics.en.md#injections)

</details>

<details><summary>3. What is XSS and how do you prevent it?</summary>

Injecting a script into a page because user data is output as HTML. Defense: context-dependent escaping (HTML, attribute, URL, JS), safe APIs (`textContent`), CSP, filtering URL schemes.

→ [basics](basics.en.md#xss)

</details>

<details><summary>4. Why must `Math.random` not be used for tokens?</summary>

It is not cryptographic and its state can be recovered. Generate tokens with `crypto.randomBytes`, `randomUUID`, `randomInt`.

→ [basics](basics.en.md#randomness)

</details>

<details><summary>5. What is prototype pollution?</summary>

Writing to `Object.prototype` through the keys `__proto__`/`constructor.prototype` in an unsafe merge or path assignment; the property appears on all objects.

→ [advanced](advanced.en.md#prototype-pollution)

</details>

<details><summary>6. How do you protect against prototype pollution?</summary>

Skip the keys `__proto__`, `constructor`, `prototype`, use `Map` or `Object.create(null)`, validate input with a schema, update dependencies, and where needed use `--disable-proto=delete` and `Object.freeze(Object.prototype)`.

→ [advanced](advanced.en.md#prototype-pollution)

</details>

<details><summary>7. What is SSRF and how do you defend against it?</summary>

The server makes a request to an address chosen by the attacker and reaches internal resources (cloud metadata, localhost). Defense: an allow list of hosts, checking all resolved IPs, forbidding redirects or checking each one, network isolation.

→ [advanced](advanced.en.md#ssrf)

</details>

<details><summary>8. How does CSRF differ from XSS?</summary>

CSRF makes the victim's browser send a request with their cookie without reading the response; XSS runs the attacker's code in the page. Defense against CSRF: `SameSite`, an `Origin` check, a CSRF token.

→ [advanced](advanced.en.md#csrf-and-cookies)

</details>

<details><summary>9. Which cookie flags matter for a session?</summary>

`HttpOnly` (not available to JS), `Secure` (HTTPS only), `SameSite=Lax/Strict`, limited `Path`/`Max-Age`.

→ [advanced](advanced.en.md#csrf-and-cookies)

</details>

<details><summary>10. How should passwords be stored?</summary>

Only as a slow salted hash (scrypt, argon2, bcrypt), compared in constant time (`timingSafeEqual`), never in plain text.

→ [advanced](advanced.en.md#passwords-and-comparison)

</details>

<details><summary>11. What is ReDoS?</summary>

A regular expression with nested quantifiers on a crafted string gives exponential backtracking and blocks the event loop. Simplify patterns, limit input length, use an engine without backtracking.

→ [advanced](advanced.en.md#redos)

</details>

<details><summary>12. How do you protect the npm supply chain?</summary>

Pin versions with a lock file and install with `npm ci`, run `npm audit` regularly, restrict install scripts (`--ignore-scripts`), check signatures and provenance, minimize dependencies.

→ [advanced](advanced.en.md#dependencies)

</details>

<details><summary>13. Is the `vm` module a sandbox?</summary>

No: it isolates global variables, but objects from the outer context give access to the `Function` constructor and to the process. Untrusted code needs processes, containers or isolated environments.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>14. What does the Node.js permission model (`--permission`) give?</summary>

It restricts a process's access to the file system, child processes, workers and so on; a forbidden action ends in `ERR_ACCESS_DENIED`. It is defense in depth, not a replacement for isolation.

→ [expert](expert.en.md#internals)

</details>


## Cheat sheet

```text
SQL         parameters (?), not concatenation
Commands    execFile/spawn without a shell
HTML        context escaping, textContent, CSP
CSRF        SameSite + Origin + a token
Prototype   filter __proto__/constructor/prototype, Map
SSRF        allow list + all IPs + redirect: "manual"
Path        resolve + startsWith(root + sep)
Secrets     env/vault; crypto.randomBytes; timingSafeEqual
Passwords   scrypt/argon2 + a salt
Packages    npm ci, npm audit, --ignore-scripts
Process     --permission, minimum rights
```

## Related materials

- [Advanced theory](advanced.en.md)
- [Zod](../../libraries/zod/overview.en.md)
- [16 · Node.js: files, streams, processes](../16-nodejs-files-streams-processes/overview.en.md)

## Sources

- [Node.js: Permissions](https://nodejs.org/api/permissions.html)
- [Node.js: Security best practices](https://nodejs.org/en/docs/guides/security)
- [Node.js: vm — not a security mechanism](https://nodejs.org/api/vm.html#vm-executing-javascript)
- [OWASP: Node.js Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Nodejs_Security_Cheat_Sheet.html)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
