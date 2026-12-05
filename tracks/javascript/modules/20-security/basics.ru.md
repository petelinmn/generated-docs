---
title: "Безопасность: основы"
lang: ru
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

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первое знакомство. Все примеры запускались на Node.js 24.15 в изолированной папке; опасные приёмы показаны на безобидных данных.

## Модель угроз

Прежде чем защищаться, назовите: что защищаем (данные, сессии, сервер), от кого (анонимный пользователь, вошедший пользователь, зависимость) и через какие входы (запрос, файл, переменная, ответ API). Граница доверия проходит там, где данные приходят извне; на ней данные **проверяют** (валидация), а при выводе в другой контекст — **кодируют** (экранирование).

## Инъекции

Инъекция — когда недоверенные данные становятся частью интерпретируемой команды.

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

В первом запросе ввод `x' OR '1'='1` превратил условие в «всегда истинное», и вернулись все строки. Параметризованный запрос передаёт значение отдельно от текста SQL, и оно никогда не разбирается как SQL. (Пример использует встроенный модуль `node:sqlite` в Node.js 24; те же правила для любого драйвера: `$1` в `pg`, `?` в `mysql2`.)

### Команды оболочки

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

`exec` и `execSync` запускают строку через оболочку: `&&`, `;`, `|`, обратные кавычки исполняются. `execFile` и `spawn` (без `shell: true`) передают аргументы напрямую, и вся строка остаётся одним аргументом. Если команда не нужна — не запускайте её вовсе, а используйте API Node.js.

## XSS

Cross-site scripting — недоверенные данные выведены в HTML так, что браузер исполняет их как код.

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

Экранировать нужно **по контексту**: в тексте HTML — `<`, `&`; в значении атрибута — ещё кавычки; в URL — проверять схему; в JavaScript и CSS — не вставлять данные вообще. Проще и надёжнее: шаблонизатор с автоматическим экранированием, в браузере — `textContent` вместо `innerHTML`. URL от пользователя проверяйте по списку схем (`javascript:` исполняет код):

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

## Секреты

Секреты (ключи API, пароли БД, подписи токенов) не хранят в коде и репозитории: берут из окружения или хранилища ([рецепт](../../recipes/config-from-env/overview.ru.md)). В журнал пишут факты, а не значения:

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

## Случайность

Токены сессий, сбросы пароля, ключи — только из криптографического генератора:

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

## Ошибки новичков

- Склейка строк в SQL, командах и HTML.
- Доверие к полям, которые «скрыты в форме» или пришли из заголовков.
- Секрет в коде, в аргументах командной строки, в журнале.
- Своя криптография и `Math.random` для токенов.
- Подробные сообщения об ошибках с внутренними деталями наружу.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md) · [Экспертная теория](expert.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- [Конфигурация из окружения](../../recipes/config-from-env/overview.ru.md)
- [17 · Браузер: DOM и события](../17-browser-dom-and-events/overview.ru.md)

## Источники

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [OWASP: Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Injection_Prevention_Cheat_Sheet.html)
- [OWASP: Cross Site Scripting Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Cross_Site_Scripting_Prevention_Cheat_Sheet.html)
- [Node.js: child_process.execFile](https://nodejs.org/api/child_process.html#child_processexecfilefile-args-options-callback)
- [Node.js: SQLite](https://nodejs.org/api/sqlite.html)
- [Node.js: crypto.randomBytes](https://nodejs.org/api/crypto.html#cryptorandombytessize-callback)
