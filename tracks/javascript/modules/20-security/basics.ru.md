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
updated: 2026-12-24
---

# Безопасность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Первое знакомство. Все примеры запускались на Node.js 24.15 в изолированной папке; опасные приёмы показаны на безобидных данных.

## О чём этот модуль

Любая программа принимает данные извне, и любое такое значение может оказаться атакой. Модуль разбирает четыре группы распространённых ошибок — инъекции, межсайтовый скриптинг (XSS), небезопасные пути и секреты — и показывает привычки, которые закрывают большую часть угроз. Здесь используются знания о преобразовании строк ([модуль 08](../08-strings-numbers-dates-regex/basics.ru.md)), путях и файлах ([модуль 16](../16-nodejs-files-streams-processes/basics.ru.md)), `innerHTML` в браузере ([модуль 17](../17-browser-dom-and-events/basics.ru.md)) и прототипах ([модуль 05](../05-objects-and-prototypes/basics.ru.md)).

К концу модуля читатель умеет:

- объяснить, почему конкатенация строк в SQL опасна, и применять параметры;
- экранировать вывод в HTML и не вставлять чужие данные через `innerHTML`;
- проверять пути на выход из каталога, хранить пароли в виде хеша с солью и сравнивать значения за постоянное время;
- различать `Math.random` и `crypto`, распознавать загрязнение прототипа.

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

## Аналогия: проходная предприятия

Безопасность — проходная: всё, что приходит снаружи (формы, URL, файлы, ответы чужих сервисов), считается незнакомцем и проверяется на входе. Данные не должны становиться командами: пропуск в виде значения не даёт права открыть замок. Правило «наименьших прав» — у охранника ключ только от своих дверей, а секреты хранят в сейфе, а не на стене.

```mermaid
flowchart LR
    U["untrusted input"] --> V["validate and limit"]
    V --> P["parameters / escaping / safe paths"]
    P --> S["SQL, HTML, file system, shell"]
    S -.->|"never string concatenation"| X["injection"]
```

## Сценарий: проверка набора типичных уязвимостей

В `secure.js` каждая уязвимость сначала показана на опасном варианте, затем на безопасном: SQL-инъекция на `node:sqlite` (встроенная база в памяти), экранирование HTML, выход из каталога, хеширование пароля через `scrypt`, случайные значения и загрязнение прототипа. Модуль `node:sqlite` в Node.js 24 печатает предупреждение об экспериментальном статусе в `stderr`; оно в выводе не показано. Скрипт безвреден: база временная, файлы не читаются:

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

### Разбор

- Инъекция: строка `x' OR '1'='1` при подстановке в запрос меняет его смысл — условие становится всегда истинным, и запрос вернул `ann` и `root`. Запрос с параметром `?` передаёт значение отдельно от текста запроса, поэтому то же значение трактуется как имя, которого нет (`0` строк). Правило: данные и команда никогда не склеиваются строкой — ни в SQL, ни в командах оболочки, ни в HTML.
- XSS: функция `escapeHtml` заменяет `&`, `<`, `>`, кавычки, и `<script>` превращается в видимый текст. Экранировать нужно в момент вывода и для нужного контекста (текст, атрибут, URL, JavaScript). Проще использовать `textContent` и фреймворки, которые экранируют по умолчанию ([модуль 17](../17-browser-dom-and-events/basics.ru.md)); дополнительно ограничивает ущерб заголовок Content-Security-Policy.
- Обход каталога: имя файла `../etc/passwd` после `path.resolve` указывает за пределы папки загрузок. Проверка «итоговый путь начинается с базового каталога и разделителя» отвергает `../etc/passwd` и `x/../../secret`, пропуская `a.png`. Проверять нужно итоговый, нормализованный путь, а не искать подстроку `..` в имени.
- Пароли хранят не открытым текстом и не обычным хешем, а медленным хешем с солью (`scrypt` с случайной солью): одинаковые пароли дают разные записи, а подбор дорог. Сравнение через `timingSafeEqual` занимает одно время независимо от места первого различия, что закрывает атаку по времени ответа. На практике берут проверенные библиотеки и стандартные алгоритмы (`argon2`, `scrypt`, `bcrypt`), а свои схемы не изобретают.
- Токены и идентификаторы сессий создают `crypto.randomBytes` и `randomUUID`: они берутся из источника криптографической случайности. `Math.random` предсказуем и для безопасности не годится. Два токена по 16 байт не совпали, а длина hex-строки равна `32`.
- Загрязнение прототипа: рекурсивное слияние без проверки ключей приняло `__proto__` из JSON и записало `isAdmin: true` в `Object.prototype`, после чего любой новый пустой объект «стал администратором». Защита: пропускать ключи `__proto__`, `constructor`, `prototype`; создавать словари через `Object.create(null)` или `Map`; не писать собственное глубокое слияние без нужды. Секреты (ключи API, пароли БД) читают из переменных окружения и падают рано, если их нет; в репозиторий их не кладут.

## Когда что использовать

| Угроза | Защита | Почему |
|---|---|---|
| SQL-инъекция | параметризованные запросы | данные отдельно от команды |
| инъекция в команду оболочки | `execFile` с массивом, без `sh -c` | нет разбора оболочкой |
| XSS | `textContent`, экранирование, CSP | текст остаётся текстом |
| выход из каталога | `path.resolve` и проверка префикса | нормализованный путь |
| пароли | `scrypt`/`argon2`/`bcrypt` с солью | подбор дорог |
| токены | `crypto.randomBytes`, `randomUUID` | непредсказуемость |
| загрязнение прототипа | запрет `__proto__`, `Map`, `Object.create(null)` | нет влияния на все объекты |
| секреты | переменные окружения, менеджер секретов | не в коде и не в Git |
| уязвимые пакеты | `npm audit`, обновления, lock-файл | цепочка поставок |

Сравнение: те же классы уязвимостей есть в любом языке (рейтинги вроде OWASP Top 10 общие), а JavaScript добавляет особые: XSS в браузере, загрязнение прототипа и цепочку поставок через огромное число npm-пакетов. В C# и Python аналогичные защиты — параметры в ADO.NET и DB-API ([Python: базы данных](../../../python/modules/20-databases/basics.ru.md)); подробнее о принципах — в общем треке [безопасность приложений](../../../application-security/overview.ru.md) и [криптография](../../../cryptography/overview.ru.md).

## Попробуйте сами

1. Что вернёт параметризованный запрос для `input = "ann"`?
2. Что вернёт `safeJoin('a/../b.png')` и почему это допустимо?
3. Почему нельзя сравнивать хеши через `===`, если важна безопасность?

<details>
<summary>Ответы</summary>

1. Одну строку `ann`: параметр передан как значение, и запрос ищет именно такое имя.
2. Путь `/srv/uploads/b.png`: после нормализации результат остаётся внутри каталога, поэтому имя с `..` допустимо, если не выходит за границу.
3. `===` останавливается на первом различии, и по времени ответа можно подбирать значение посимвольно; `timingSafeEqual` сравнивает всё за одинаковое время.

</details>

## Ошибки новичков

- Склейка строк в SQL, командах и HTML.
- Доверие к полям, которые «скрыты в форме» или пришли из заголовков.
- Секрет в коде, в аргументах командной строки, в журнале.
- Своя криптография и `Math.random` для токенов.
- Подробные сообщения об ошибках с внутренними деталями наружу.

## Итоги

- Всё, что пришло извне, недоверенно: его проверяют и ограничивают на входе.
- Данные и команды не склеивают строкой: параметры для SQL, `textContent` или экранирование для HTML, массив аргументов для процессов.
- Пути нормализуют и проверяют, что результат остаётся внутри разрешённого каталога.
- Пароли хранят как медленный хеш с солью, токены берут из `crypto`, секреты — из окружения.
- Опасные ключи (`__proto__`) отсекают при слиянии объектов; зависимости обновляют и проверяют.

**Дальше:** все части собраны: типы, функции, асинхронность, ввод-вывод, тесты, безопасность. [Модуль 21](../21-http-service/basics.ru.md) соединяет их в одном сервисе, который принимает HTTP-запросы, проверяет данные и отвечает JSON.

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
