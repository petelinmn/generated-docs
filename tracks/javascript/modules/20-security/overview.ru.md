---
title: "Безопасность"
lang: ru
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

# Безопасность

🌐 **Русский** · [English](overview.en.md)

> Безопасность приложений на Node.js: как не дать недоверенным данным стать кодом, как защитить сессии, секреты и зависимости, и какие ошибки встречаются чаще всего.

## Коротко

Почти все уязвимости веб-приложений — это недоверенные данные, которые попали туда, где их интерпретируют: SQL, оболочка, HTML, путь к файлу, адрес запроса, ключ объекта. Базовый приём один: **разделять данные и код** (параметры вместо склейки строк, экранирование по контексту, проверка входа схемой) и давать каждому компоненту минимум прав. Модуль разбирает типичные уязвимости из списка OWASP и их защиту в Node.js 24; все опасные примеры безопасно запускаются в песочнице и не выходят за loopback.

## Ключевые идеи

- Любой внешний ввод недоверен: тело запроса, заголовки, cookie, переменные, файлы, ответы сторонних API.
- Инъекции лечатся параметризацией (`?` в SQL, `execFile` вместо `exec`), а не «чисткой» строк.
- XSS лечится экранированием по контексту и CSP; CSRF — `SameSite`, проверкой `Origin` и токеном.
- Загрязнение прототипа (prototype pollution) — особенность JavaScript: ключ `__proto__` в небезопасном слиянии.
- SSRF: сервер ходит по чужому адресу — проверяйте разрешённые IP и редиректы.
- Секреты — в окружении или хранилище, пароли — в медленных соленых хешах, токены — из `crypto`.
- Зависимости — часть вашего кода: lock-файл, `npm audit`, минимум пакетов.

## Минимальный пример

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

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Данные пользователя идут в запрос, оболочку, HTML | параметризация и экранирование — всегда |
| Принимаете JSON | проверка схемой ([Zod](../../libraries/zod/overview.ru.md)) на границе |
| Запрос по адресу от пользователя | защита от SSRF |
| Запуск чужого кода | изоляция процессом или контейнером, не `vm` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модель угроз, инъекции, XSS, секреты, случайность |
| [2. Продвинутая теория](advanced.ru.md) | загрязнение прототипа, SSRF, обход пути, CSRF, заголовки, ReDoS, пароли, зависимости |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript 20-security level 6` |

## Связанные материалы

- [Zod](../../libraries/zod/overview.ru.md) — проверка данных на границе
- [Fastify](../../libraries/fastify/overview.ru.md)
- [Конфигурация из окружения](../../recipes/config-from-env/overview.ru.md) — секреты
- [05 · Объекты и прототипы](../05-objects-and-prototypes/overview.ru.md)
- [08 · Строки, числа, даты, регулярные выражения](../08-strings-numbers-dates-regex/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [17 · Браузер: DOM и события](../17-browser-dom-and-events/overview.ru.md)
- [Angular: безопасность](../../../angular/modules/18-security/overview.ru.md)
- Подписи и целостность: [хеш-функции и HMAC](../../../cryptography/modules/02-hashes-and-mac/overview.ru.md)
- Как проверяются подписанные токены: [цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md)
- Ошибки вокруг криптографии: [атаки и типичные ошибки](../../../cryptography/modules/11-attacks-and-pitfalls/overview.ru.md)
- Безопасность приложений: [Инъекции](../../../application-security/modules/02-injection/overview.ru.md), [Межсайтовый скриптинг](../../../application-security/modules/03-xss/overview.ru.md), [Межсайтовые запросы](../../../application-security/modules/04-cross-site-requests/overview.ru.md)
