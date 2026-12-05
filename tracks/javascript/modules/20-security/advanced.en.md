---
title: "Security: advanced"
lang: en
track: javascript
kind: module
doc: advanced
slug: 20-security
part: 3
tags: [security,injection,xss,csrf,prototype-pollution,ssrf,npm-audit,owasp]
versions: "Node.js 24, OWASP Top 10"
status: draft
updated: 2026-12-04
---

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Node.js 24.15; network examples only on loopback.

## Prototype pollution

Prototype pollution is a write to `Object.prototype`: afterwards the property appears on **all** objects in the process. The source is object merge, assignment by path (`set(obj, "a.b", v)`) and cloning that did not filter the `__proto__` key. `JSON.parse` creates `__proto__` as an ordinary own key, and then an unsafe merge writes into the prototype:

```js
function merge(target, source) {
  for (const key in source) {
    if (typeof source[key] === "object" && source[key] !== null) {
      target[key] ??= {};
      merge(target[key], source[key]);
    } else {
      target[key] = source[key];
    }
  }
  return target;
}

const payload = JSON.parse('{"__proto__": {"isAdmin": true}}');
console.log(Object.keys(payload));                // __proto__ is an ordinary own key after JSON.parse
merge({}, payload);

console.log({}.isAdmin);                           // every object is now "an admin"
```

```text
[ '__proto__' ]
true
```

Consequences: bypassing `if (user.isAdmin)` checks, denial of service, in the worst case code execution through gadgets in libraries. Defense:

```js
const FORBIDDEN = new Set(["__proto__", "constructor", "prototype"]);

function merge(target, source) {
  for (const key of Object.keys(source)) {
    if (FORBIDDEN.has(key)) continue;
    const value = source[key];
    if (value && typeof value === "object" && !Array.isArray(value)) {
      if (!Object.hasOwn(target, key)) target[key] = {};
      merge(target[key], value);
    } else {
      target[key] = value;
    }
  }
  return target;
}

merge({}, JSON.parse('{"__proto__": {"isAdmin": true}, "a": {"b": 1}}'));
console.log({}.isAdmin, merge({}, { a: { b: 1 } }));

// other protections
const dict = Object.create(null);                 // no prototype at all
dict["__proto__"] = 1;
console.log(Object.keys(dict), Object.getPrototypeOf(dict));
console.log(new Map([["__proto__", 1]]).get("__proto__"));
```

```text
undefined { a: { b: 1 } }
[ '__proto__' ] null
1
```

- Skip the keys `__proto__`, `constructor`, `prototype`; copy only own keys (`Object.keys`, `Object.hasOwn`).
- For dictionaries with untrusted keys use `Map` or `Object.create(null)`.
- Validate input with a schema in strict mode ([Zod](../../libraries/zod/overview.en.md)).
- Update dependencies: most cases are vulnerabilities in `lodash` and `merge`-like packages.
- Node.js option: `--disable-proto=delete` removes the `__proto__` property:

```console
$ node --disable-proto=delete app.mjs
false true
```

`Object.freeze(Object.prototype)` at the entry point breaks the write, but also some legitimate libraries.

## SSRF

SSRF (server-side request forgery) is when the server makes a request to an address the attacker chose and reaches what is visible only from the inside: `127.0.0.1`, private network addresses, cloud metadata (`169.254.169.254`). The defense is to check **all IPs** that the name resolves to and not to follow redirects blindly:

```js
import { BlockList, isIP } from "node:net";
import { lookup } from "node:dns/promises";

const internal = new BlockList();
for (const [net, bits] of [["0.0.0.0", 8], ["10.0.0.0", 8], ["127.0.0.0", 8], ["169.254.0.0", 16],
                           ["172.16.0.0", 12], ["192.168.0.0", 16]]) internal.addSubnet(net, bits, "ipv4");
internal.addAddress("::1", "ipv6");
internal.addSubnet("fc00::", 7, "ipv6");        // unique local addresses
internal.addSubnet("fe80::", 10, "ipv6");       // link-local addresses

const isInternal = (ip) => internal.check(ip, isIP(ip) === 6 ? "ipv6" : "ipv4");
for (const ip of ["127.0.0.1", "169.254.169.254", "10.1.2.3", "::ffff:127.0.0.1", "93.184.216.34"]) {
  console.log(ip.padEnd(18), isInternal(ip));
}

// resolve first, check every address, then connect
async function assertPublicUrl(input) {
  const url = new URL(input);
  if (!["http:", "https:"].includes(url.protocol)) throw new Error("scheme not allowed");
  const addrs = await lookup(url.hostname, { all: true });
  if (addrs.some((a) => isInternal(a.address))) throw new Error("blocked address");
  return url;
}
for (const u of ["http://localhost/admin", "file:///etc/passwd", "http://127.0.0.1:8080/"]) {
  await assertPublicUrl(u).catch((e) => console.log(u, "->", e.message));
}
```

```text
127.0.0.1          true
169.254.169.254    true
10.1.2.3           true
::ffff:127.0.0.1   true
93.184.216.34      false
http://localhost/admin -> blocked address
etc/passwd -> scheme not allowed
http://127.0.0.1:8080/ -> blocked address
```

`net.BlockList` understands both subnets and IPv4 addresses mapped into IPv6 (`::ffff:127.0.0.1`). A redirect can move a checked address to an internal one, so use `redirect: "manual"` and check every hop:

```js
import http from "node:http";

const server = http.createServer((req, res) => {
  res.writeHead(302, { Location: "http://169.254.169.254/latest/meta-data/" });   // redirect to an internal address
  res.end();
}).listen(0, "127.0.0.1", async () => {
  const { port } = server.address();
  const res = await fetch(`http://127.0.0.1:${port}/`, { redirect: "manual" });
  console.log(res.status, res.headers.get("location"));          // you decide whether to follow it
  server.close();
});
```

```text
302 http://169.254.169.254/latest/meta-data/
```

The residual risk is DNS substitution between the check and the connection (DNS rebinding): it is more reliable to connect to the checked IP or to isolate the network (an egress proxy, network policies, blocking access to metadata).

## Path traversal

A file name from a user must not be concatenated with a directory as is: `../` leads out of the root. Normalize and check that the result is inside the root **with a separator**:

```js
import path from "node:path";

const root = path.resolve("public");

function safeJoin(root, userPath) {
  const full = path.resolve(root, userPath);
  if (full !== root && !full.startsWith(root + path.sep)) throw new Error("path traversal");
  return full;
}

console.log(path.relative(root, safeJoin(root, "css/site.css")));
for (const p of ["../secret.txt", "/etc/passwd", "css/../../secret.txt"]) {
  try { safeJoin(root, p); } catch (e) { console.log(p, "->", e.message); }
}

// a classic bug: a prefix check without a separator
const sibling = path.resolve("public-secret/a.txt");
console.log(sibling.startsWith(root), sibling.startsWith(root + path.sep));
```

```text
css\site.css
../secret.txt -> path traversal
/etc/passwd -> path traversal
css/../../secret.txt -> path traversal
true false
```

Symlinks bypass a string check: for strictness compare `fs.realpath`.

## CSRF and cookies

CSRF (cross-site request forgery) is when another site makes the victim's browser send a request to your service with their cookie. Defense in layers: `SameSite=Lax`/`Strict` on the session cookie, an `Origin` header check for state-changing requests, a CSRF token bound to the session, and a constant-time token comparison.

```js
import http from "node:http";
import { randomBytes, timingSafeEqual } from "node:crypto";

const ALLOWED_ORIGIN = "https://app.example";
const sessions = new Map([["sid1", { csrf: randomBytes(16).toString("hex") }]]);

const server = http.createServer((req, res) => {
  const sid = /sid=(\w+)/.exec(req.headers.cookie ?? "")?.[1];
  const session = sessions.get(sid);
  if (!session) { res.writeHead(401).end("login"); return; }
  if (req.method === "POST") {
    const origin = req.headers.origin;
    if (origin !== ALLOWED_ORIGIN) { res.writeHead(403).end("bad origin"); return; }
    const sent = Buffer.from(req.headers["x-csrf-token"] ?? "");
    const real = Buffer.from(session.csrf);
    if (sent.length !== real.length || !timingSafeEqual(sent, real)) { res.writeHead(403).end("bad token"); return; }
  }
  res.writeHead(200, { "Set-Cookie": "sid=sid1; HttpOnly; Secure; SameSite=Lax; Path=/; Max-Age=3600" }).end("ok");
}).listen(0, "127.0.0.1", async () => {
  const url = `http://127.0.0.1:${server.address().port}/transfer`;
  const cookie = { Cookie: "sid=sid1" };
  const token = sessions.get("sid1").csrf;
  const post = (headers) => fetch(url, { method: "POST", headers: { ...cookie, ...headers } }).then(async (r) => `${r.status} ${await r.text()}`);

  console.log("no origin:    ", await post({}));
  console.log("evil origin:  ", await post({ Origin: "https://evil.example", "X-CSRF-Token": token }));
  console.log("no token:     ", await post({ Origin: ALLOWED_ORIGIN }));
  console.log("origin+token: ", await post({ Origin: ALLOWED_ORIGIN, "X-CSRF-Token": token }));
  const r = await fetch(url, { headers: cookie });
  console.log(r.headers.getSetCookie());
  server.close();
});
```

```text
no origin:     403 bad origin
evil origin:   403 bad origin
no token:      403 bad token
origin+token:  200 ok
[ 'sid=sid1; HttpOnly; Secure; SameSite=Lax; Path=/; Max-Age=3600' ]
```

Cookie flags: `HttpOnly` — not accessible from JavaScript (limits theft under XSS), `Secure` — HTTPS only, `SameSite` — when to send in cross-site requests. An API with a token in the `Authorization` header is not subject to classic CSRF because the browser does not add the header itself.

## Security headers

```js
import http from "node:http";

const SECURITY_HEADERS = {
  "Content-Security-Policy": "default-src 'self'; script-src 'self'; object-src 'none'; frame-ancestors 'none'",
  "X-Content-Type-Options": "nosniff",
  "Referrer-Policy": "no-referrer",
  "Strict-Transport-Security": "max-age=31536000; includeSubDomains",
};

const server = http.createServer((req, res) => {
  res.writeHead(200, { "Content-Type": "text/plain", ...SECURITY_HEADERS });
  res.end("hi");
}).listen(0, "127.0.0.1", async () => {
  const res = await fetch(`http://127.0.0.1:${server.address().port}/`);
  for (const name of Object.keys(SECURITY_HEADERS)) console.log(name + ":", res.headers.get(name));
  server.close();
});
```

```text
Content-Security-Policy: default-src 'self'; script-src 'self'; object-src 'none'; frame-ancestors 'none'
X-Content-Type-Options: nosniff
Referrer-Policy: no-referrer
Strict-Transport-Security: max-age=31536000; includeSubDomains
```

- `Content-Security-Policy` limits script sources and reduces damage from XSS.
- `X-Content-Type-Options: nosniff` forbids the browser to guess the content type.
- `Strict-Transport-Security` tells to use HTTPS.
- `Referrer-Policy` limits the leakage of addresses.

It is convenient to set the headers in one handler (in [Fastify](../../libraries/fastify/overview.en.md) with a hook or a plugin). Policy contents are tuned to the application and checked in a browser.

## ReDoS

A regular expression with nested repetitions on a crafted string produces an exponential number of backtracks and **blocks the event loop** ([performance](../19-performance-and-memory/overview.en.md)):

```js
function time(re, n) {
  const input = "a".repeat(n) + "!";
  const t0 = performance.now();
  re.test(input);
  return performance.now() - t0;
}

const bad = /^(a+)+$/;                              // nested quantifiers: exponential backtracking
const good = /^a+$/;                                // the same language, linear
const t16 = time(bad, 16);
const t26 = time(bad, 26);
console.log("1000 times slower for 10 more characters:", t26 > t16 * 50);
console.log("linear version is fast:", time(good, 100000) < 100);
```

```text
1000 times slower for 10 more characters: true
linear version is fast: true
```

Rules: avoid nested quantifiers `(a+)+`, `(a|a)*`; limit input length before matching; for untrusted patterns use an engine without backtracking. `RegExp` has no timeout in Node.js.

## Passwords and comparison

A password is stored only as the result of a slow function with a salt: scrypt (built into `node:crypto`), argon2, bcrypt. Hashes are compared in constant time so that the response time does not reveal the number of matching bytes:

```js
import { scryptSync, randomBytes, timingSafeEqual } from "node:crypto";

function hashPassword(password) {
  const salt = randomBytes(16);
  const key = scryptSync(password, salt, 64);
  return `${salt.toString("hex")}:${key.toString("hex")}`;
}

function verifyPassword(password, stored) {
  const [salt, key] = stored.split(":");
  const candidate = scryptSync(password, Buffer.from(salt, "hex"), 64);
  return timingSafeEqual(candidate, Buffer.from(key, "hex"));      // constant time
}

const a = hashPassword("correct horse");
const b = hashPassword("correct horse");
console.log(a.length, a !== b);                                      // a random salt: different hashes
console.log(verifyPassword("correct horse", a), verifyPassword("wrong", a));
```

```text
161 true
true false
```

`timingSafeEqual` needs buffers of the same length and otherwise throws:

```js
import { timingSafeEqual } from "node:crypto";

try {
  timingSafeEqual(Buffer.from("a"), Buffer.from("ab"));
} catch (e) {
  console.log(e.code);
}
```

```text
ERR_CRYPTO_TIMING_SAFE_EQUAL_LENGTH
```

## Input data

Accept only expected fields (an allow list, not a deny list) to prevent mass assignment, and limit the size:

```js
import { z } from "zod";

const body = JSON.parse('{"name": "Ann", "email": "ann@example.com", "role": "admin"}');   // the attacker adds a role

const Strict = z.strictObject({ name: z.string().min(1).max(50), email: z.email() });
console.log(Strict.safeParse(body).success);                 // unknown keys are rejected

const Update = z.object({ name: z.string().min(1).max(50), email: z.email() });
console.log(Update.parse(body));                              // unknown keys are dropped
```

```text
false
{ name: 'Ann', email: 'ann@example.com' }
```

```js
// untrusted JSON can be large and deeply nested: limit the size before parsing
const MAX = 1_000_000;
function parseJsonSafe(text) {
  if (text.length > MAX) throw new RangeError("payload too large");
  return JSON.parse(text);
}
try { parseJsonSafe("x".repeat(MAX + 1)); } catch (e) { console.log(e.name, e.message); }

const deep = "[".repeat(5000) + "]".repeat(5000);
try { console.log(JSON.parse(deep).length); } catch (e) { console.log(e.name); }
```

```text
RangeError payload too large
1
```

## Dependencies

Your code is a small part of what runs. Measures:

- A lock file in the repository and installation by `npm ci` (exactly by the lock file).
- `npm audit` in CI; `npm audit signatures` verifies package signatures.
- As few dependencies as possible; a deliberate choice by maintenance and the number of maintainers.
- Install scripts (`preinstall`, `postinstall`) run on install — `--ignore-scripts` for untrusted packages.
- Defense against name confusion (typosquatting) and package takeover; publishing with provenance.

```js
import { spawnSync } from "node:child_process";

const run = (...args) => spawnSync("npm", args, { encoding: "utf8", shell: true });
run("init", "-y");
run("install", "lodash@4.17.15", "--ignore-scripts", "--no-fund");   // an old version with known advisories

const audit = run("audit", "--json");
const report = JSON.parse(audit.stdout);
console.log("exit status:", audit.status);
console.log("found vulnerabilities:", report.metadata.vulnerabilities.total > 0);
console.log(Object.keys(report.vulnerabilities));
console.log(Object.keys(report.metadata.vulnerabilities));
```

```text
exit status: 1
found vulnerabilities: true
[ 'lodash' ]
[ 'info', 'low', 'moderate', 'high', 'critical', 'total' ]
```

`npm audit` exits with a non-zero code when vulnerabilities are found; the threshold level is set with `--audit-level`. The report depends on the current vulnerability database, so the text shows only the structure and the "found" flag.

## Best practices

- Schema validation at every boundary, allow lists instead of deny lists.
- Parameterization instead of concatenation; context-dependent escaping.
- Minimum rights: a separate database user, `--permission` for the process.
- Secrets from the environment or a vault; rotation.
- Uniform safe defaults: headers, cookies, timeouts, size limits.
- Dependency updates and an audit log are part of the process, not a one-time action.

## Common mistakes

- A `startsWith(root)` check without a separator.
- `redirect: "follow"` when requesting an address from a user.
- Comparing secrets with the `===` operator.
- CORS `*` together with cookies, or "mirroring" any `Origin`.
- Detailed error traces in a response to the client.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- [Zod](../../libraries/zod/overview.en.md) · [Fastify](../../libraries/fastify/overview.en.md)
- [05 · Objects and prototypes](../05-objects-and-prototypes/overview.en.md)
- [19 · Performance and memory](../19-performance-and-memory/overview.en.md)

## Sources

- [OWASP: Prototype Pollution Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Prototype_Pollution_Prevention_Cheat_Sheet.html)
- [OWASP: Server-Side Request Forgery Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [OWASP: CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [Node.js: net.BlockList](https://nodejs.org/api/net.html#class-netblocklist)
- [Node.js: crypto.scrypt](https://nodejs.org/api/crypto.html#cryptoscryptsyncpassword-salt-keylen-options)
- [Node.js: crypto.timingSafeEqual](https://nodejs.org/api/crypto.html#cryptotimingsafeequala-b)
- [npm: npm audit](https://docs.npmjs.com/cli/v11/commands/npm-audit)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Content-Security-Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Content-Security-Policy)
