---
title: "Безопасность: продвинутый уровень"
lang: ru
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

# Безопасность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Node.js 24.15; сетевые — только на loopback.

## Загрязнение прототипа

Загрязнение прототипа (prototype pollution) — запись в `Object.prototype`: после неё свойство появляется у **всех** объектов процесса. Источник — слияние объектов, присваивание по пути (`set(obj, "a.b", v)`) и клонирование, которые не отфильтровали ключ `__proto__`. `JSON.parse` создаёт `__proto__` как обычный собственный ключ, и затем небезопасное слияние записывает в прототип:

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

Последствия: подмена проверок `if (user.isAdmin)`, отказ в обслуживании, в худшем случае исполнение кода через гаджеты в библиотеках. Защита:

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

- Пропускайте ключи `__proto__`, `constructor`, `prototype`; копируйте только собственные ключи (`Object.keys`, `Object.hasOwn`).
- Для словарей с недоверенными ключами используйте `Map` или `Object.create(null)`.
- Проверяйте вход схемой со строгим режимом ([Zod](../../libraries/zod/overview.ru.md)).
- Обновляйте зависимости: большинство случаев — уязвимости в `lodash`, `merge`-подобных пакетах.
- Опции Node.js: `--disable-proto=delete` убирает свойство `__proto__`:

```console
$ node --disable-proto=delete app.mjs
false true
```

`Object.freeze(Object.prototype)` в точке входа ломает запись, но и часть легитимных библиотек.

## SSRF

SSRF (server-side request forgery) — сервер делает запрос по адресу, который указал атакующий, и достаёт то, что видно только изнутри: `127.0.0.1`, адреса частных сетей, метаданные облака (`169.254.169.254`). Защита — проверить **все IP**, в которые превращается имя, и не следовать редиректам вслепую:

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

`net.BlockList` понимает и подсети, и адреса IPv4, отображённые в IPv6 (`::ffff:127.0.0.1`). Редирект может перевести проверенный адрес во внутренний, поэтому используйте `redirect: "manual"` и проверяйте каждый переход:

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

Остаточный риск — подмена DNS между проверкой и соединением (DNS rebinding): надёжнее подключаться к проверенному IP или изолировать сеть (исходящий прокси, сетевые политики, запрет доступа к метаданным).

## Обход пути

Имя файла от пользователя нельзя склеивать с каталогом как есть: `../` выводит за пределы корня. Нормализуйте и проверяйте, что результат внутри корня **с разделителем**:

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

Ссылки (symlinks) обходят проверку по строке: для строгости сравнивайте `fs.realpath`.

## CSRF и cookie

CSRF (cross-site request forgery) — чужой сайт заставляет браузер жертвы отправить запрос к вашему сервису с её cookie. Защита слоями: `SameSite=Lax`/`Strict` у cookie сессии, проверка заголовка `Origin` для изменяющих запросов, CSRF-токен, привязанный к сессии, и сравнение токена в постоянное время.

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

Флаги cookie: `HttpOnly` — недоступна из JavaScript (ограничивает кражу при XSS), `Secure` — только HTTPS, `SameSite` — когда отправлять в межсайтовых запросах. API с токеном в заголовке `Authorization` не подвержен классическому CSRF, потому что браузер не добавляет заголовок сам.

## Заголовки безопасности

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

- `Content-Security-Policy` ограничивает источники скриптов и снижает ущерб от XSS.
- `X-Content-Type-Options: nosniff` запрещает браузеру угадывать тип содержимого.
- `Strict-Transport-Security` велит использовать HTTPS.
- `Referrer-Policy` ограничивает утечку адресов.

Набор заголовков удобно ставить одним обработчиком (в [Fastify](../../libraries/fastify/overview.ru.md) — хуком или плагином). Содержимое политик подбирают под приложение и проверяют в браузере.

## ReDoS

Регулярное выражение с вложенными повторениями на специально подобранной строке даёт экспоненциальное число откатов и **блокирует цикл событий** ([производительность](../19-performance-and-memory/overview.ru.md)):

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

Правила: избегайте вложенных квантификаторов `(a+)+`, `(a|a)*`; ограничивайте длину входа до проверки; для недоверенных шаблонов используйте движок без отката. Таймаута у `RegExp` в Node.js нет.

## Пароли и сравнение

Пароль хранят только как результат медленной функции с солью: scrypt (встроен в `node:crypto`), argon2, bcrypt. Хеши сравнивают в постоянное время, чтобы время ответа не выдавало число совпавших байт:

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

`timingSafeEqual` требует буферов одинаковой длины и иначе бросает ошибку:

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

## Входные данные

Принимайте только ожидаемые поля (список разрешённых, а не запрещённых), чтобы не допустить назначения лишних свойств (mass assignment), и ограничивайте размер:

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

## Зависимости

Ваш код — малая часть того, что исполняется. Меры:

- Lock-файл в репозитории и установка `npm ci` (точно по lock-файлу).
- `npm audit` в CI; `npm audit signatures` проверяет подписи пакетов.
- Минимум зависимостей; осмысленный выбор по поддержке и числу сопровождающих.
- Скрипты установки (`preinstall`, `postinstall`) исполняются при установке — `--ignore-scripts` для недоверенных пакетов.
- Защита от подмены имён (typosquatting) и от захвата прав на пакет; публикация с провенансом.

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

`npm audit` завершается с ненулевым кодом, если найдены уязвимости; уровень порога настраивает `--audit-level`. Отчёт зависит от текущей базы уязвимостей, поэтому в тексте приведены только структура и признак «найдены».

## Лучшие практики

- Проверка схемой на каждой границе, списки разрешённого вместо запрещённого.
- Параметризация вместо склейки; экранирование по контексту.
- Минимальные права: отдельный пользователь БД, `--permission` для процесса.
- Секреты — из окружения или хранилища; ротация.
- Единые безопасные значения по умолчанию: заголовки, cookie, таймауты, лимиты размера.
- Обновления зависимостей и журнал аудита — часть процесса, а не разовая акция.

## Частые ошибки

- Проверка `startsWith(root)` без разделителя.
- `redirect: "follow"` при запросе по адресу от пользователя.
- Сравнение секретов оператором `===`.
- CORS `*` вместе с cookie или «зеркалирование» любого `Origin`.
- Подробные трассировки ошибок в ответе клиенту.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [Zod](../../libraries/zod/overview.ru.md) · [Fastify](../../libraries/fastify/overview.ru.md)
- [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md)
- [19 · Производительность и память](../19-performance-and-memory/overview.ru.md)

## Источники

- [OWASP: Prototype Pollution Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Prototype_Pollution_Prevention_Cheat_Sheet.html)
- [OWASP: Server-Side Request Forgery Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Server_Side_Request_Forgery_Prevention_Cheat_Sheet.html)
- [OWASP: CSRF Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html)
- [Node.js: net.BlockList](https://nodejs.org/api/net.html#class-netblocklist)
- [Node.js: crypto.scrypt](https://nodejs.org/api/crypto.html#cryptoscryptsyncpassword-salt-keylen-options)
- [Node.js: crypto.timingSafeEqual](https://nodejs.org/api/crypto.html#cryptotimingsafeequala-b)
- [npm: npm audit](https://docs.npmjs.com/cli/v11/commands/npm-audit)
- [MDN: Set-Cookie](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Set-Cookie)
- [MDN: Content-Security-Policy](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Content-Security-Policy)
