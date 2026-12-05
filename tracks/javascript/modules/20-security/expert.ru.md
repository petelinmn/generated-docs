---
title: "Безопасность: экспертный уровень"
lang: ru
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

# Безопасность: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15.

## Справочник

### Уязвимость → защита

| Уязвимость | Суть | Защита в Node.js |
|---|---|---|
| SQL-инъекция | ввод попал в текст запроса | параметры (`?`, `$1`), ORM/конструктор запросов |
| Инъекция команд | ввод попал в оболочку | `execFile`/`spawn` без `shell`, список аргументов |
| XSS | ввод исполнен как HTML/JS | экранирование по контексту, `textContent`, CSP |
| CSRF | чужой сайт шлёт запрос с cookie | `SameSite`, `Origin`, токен |
| Загрязнение прототипа | запись в `Object.prototype` | фильтр ключей, `Map`, `--disable-proto` |
| SSRF | запрос по адресу атакующего | список хостов, проверка IP, `redirect: "manual"` |
| Обход пути | `../` выводит за корень | `resolve` + проверка с разделителем, `realpath` |
| ReDoS | экспоненциальный откат | простые шаблоны, лимит длины, движок без отката |
| Небезопасная десериализация | исполнение через данные | `JSON.parse` + схема, не `eval`/`vm` |
| Слабые секреты и пароли | предсказуемые токены, быстрые хеши | `crypto.randomBytes`, `scrypt`/argon2 |
| Цепочка поставок | вредоносная зависимость | lock-файл, `npm ci`, `npm audit`, `--ignore-scripts` |
| Утечка данных в ошибках | трассировка клиенту | общие сообщения наружу, детали в журнал |

### Модель разрешений Node.js

| Флаг | Что разрешает |
|---|---|
| `--permission` | включает модель: всё запрещено, кроме явно разрешённого |
| `--allow-fs-read=<путь>` | чтение указанных путей (можно `*`) |
| `--allow-fs-write=<путь>` | запись |
| `--allow-child-process` | запуск дочерних процессов |
| `--allow-worker` | worker-потоки |
| `--allow-addons`, `--allow-wasi`, `--allow-inspector` | нативные аддоны, WASI, инспектор |

## Внутреннее устройство

**Прототипы и `__proto__`.** `__proto__` — унаследованный от `Object.prototype` accessor, а не обычное свойство. Литерал `{ "__proto__": x }` задаёт прототип, а `JSON.parse` создаёт собственное свойство с таким именем; именно поэтому присваивание вида `target[key] = …` и рекурсивный `merge(target[key], …)` доходят до прототипа.

**Модель разрешений.** При `--permission` процесс проверяет доступ в слое Node.js (а не в ядре ОС): запрещённое чтение или запуск завершается ошибкой `ERR_ACCESS_DENIED` с полем `permission`:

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

Это защита в глубину: она не заменяет контейнер или пользователя ОС с минимальными правами, а нативный код (аддоны) выходит за её рамки, если не отключён.

**`vm` не граница безопасности.** Контекст изолирует глобальные переменные, но любой объект, пришедший из внешнего контекста, ведёт к его `Function` и далее — к `process`:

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

**`eval` и `new Function`** исполняют строку в вашем процессе с вашими правами:

```js
const userInput = "console.log('this ran with the full rights of your process')";
new Function(userInput)();                 // the string became code
console.log(JSON.parse("[1, 2]"));          // parse data with JSON.parse, never eval
```

```text
this ran with the full rights of your process
[ 1, 2 ]
```

Флаг `--disallow-code-generation-from-strings` запрещает `eval` и `new Function` в процессе.

## Подвохи

### 1. Сравнение секретов через `===`

Время сравнения зависит от числа совпавших символов; используйте `timingSafeEqual`, предварительно сравнив длины (иначе исключение `ERR_CRYPTO_TIMING_SAFE_EQUAL_LENGTH`, пример в разделе про пароли).

### 2. `startsWith(root)` без разделителя

Каталог `public-secret` начинается с `public`: проверка пропускает чужой каталог (пример про обход пути).

### 3. `JSON.parse("{\"__proto__\": …}")` не меняет прототип сам

Опасно последующее небезопасное слияние, а не разбор (пример про загрязнение прототипа).

### 4. `exec` с «чистым» вводом

Фильтрация символов — хрупкая защита; передавайте аргументы массивом.

### 5. `redirect: "follow"` по умолчанию

`fetch` следует редиректам, поэтому проверенный адрес может привести к внутреннему.

### 6. `vm` и `Function` — не песочница

См. пример выше.

### 7. Экранирование не по контексту

HTML-экранирование не спасает внутри `<script>`, обработчика `onclick`, атрибута `href`/`src`: там нужны другие правила и проверка схемы.

### 8. `npm audit` — не гарантия

Он знает только опубликованные уязвимости, а зависимость может быть вредоносной без записи в базе.

## Компромиссы и альтернативы

- **helmet** и аналоги задают набор заголовков; проверяйте, что политика подходит приложению.
- **argon2/bcrypt** вместо `scrypt` — внешние пакеты (нативные); `scrypt` встроен и достаточен при правильных параметрах.
- **Изоляция**: контейнеры, отдельные процессы с пониженными правами, `--permission`, gVisor/Firecracker — для недоверенного кода.
- **Движок RE2** — регулярные выражения без отката.
- **Сканеры**: `npm audit`, Dependabot, Snyk, Socket; SAST — CodeQL, Semgrep.

## Вопросы с собеседований

<details><summary>1. Что такое инъекция и как от неё защищаться?</summary>

Недоверенные данные попадают в интерпретируемый текст (SQL, оболочка, HTML) и меняют его смысл. Защита: параметризованные запросы, `execFile` без оболочки, экранирование по контексту вывода, проверка входных данных.

→ [basics](basics.ru.md#инъекции)

</details>

<details><summary>2. Чем `exec` отличается от `execFile` с точки зрения безопасности?</summary>

`exec` запускает команду через оболочку — метасимволы в данных исполняются. `execFile` и `spawn` без `shell` передают аргументы напрямую.

→ [basics](basics.ru.md#инъекции)

</details>

<details><summary>3. Что такое XSS и как его предотвратить?</summary>

Внедрение скрипта в страницу, потому что пользовательские данные выведены как HTML. Защита: экранирование по контексту (HTML, атрибут, URL, JS), безопасные API (`textContent`), CSP, фильтрация схем URL.

→ [basics](basics.ru.md#xss)

</details>

<details><summary>4. Почему нельзя использовать `Math.random` для токенов?</summary>

Он не криптографический, его состояние можно восстановить. Токены генерируют `crypto.randomBytes`, `randomUUID`, `randomInt`.

→ [basics](basics.ru.md#случайность)

</details>

<details><summary>5. Что такое загрязнение прототипа (prototype pollution)?</summary>

Запись в `Object.prototype` через ключи `__proto__`/`constructor.prototype` небезопасного слияния или присваивания по пути; свойство появляется у всех объектов.

→ [advanced](advanced.ru.md#загрязнение-прототипа)

</details>

<details><summary>6. Как защититься от загрязнения прототипа?</summary>

Пропускать ключи `__proto__`, `constructor`, `prototype`, использовать `Map` или `Object.create(null)`, проверять входные данные схемой, обновлять зависимости, при необходимости `--disable-proto=delete` и `Object.freeze(Object.prototype)`.

→ [advanced](advanced.ru.md#загрязнение-прототипа)

</details>

<details><summary>7. Что такое SSRF и как защититься?</summary>

Сервер делает запрос по адресу, заданному атакующим, и достаёт внутренние ресурсы (метаданные облака, localhost). Защита: список разрешённых хостов, проверка всех разрешённых IP, запрет редиректов или проверка каждого, изоляция сети.

→ [advanced](advanced.ru.md#ssrf)

</details>

<details><summary>8. Чем CSRF отличается от XSS?</summary>

CSRF заставляет браузер жертвы отправить запрос с её cookie, не читая ответ; XSS исполняет код атакующего в странице. Защита от CSRF: `SameSite`, проверка `Origin`, CSRF-токен.

→ [advanced](advanced.ru.md#csrf-и-cookie)

</details>

<details><summary>9. Какие флаги cookie важны для сессии?</summary>

`HttpOnly` (недоступна из JS), `Secure` (только HTTPS), `SameSite=Lax/Strict`, ограниченные `Path`/`Max-Age`.

→ [advanced](advanced.ru.md#csrf-и-cookie)

</details>

<details><summary>10. Как хранить пароли?</summary>

Только в виде медленного соленого хеша (scrypt, argon2, bcrypt), сравнивать в постоянное время (`timingSafeEqual`), никогда не хранить открытым текстом.

→ [advanced](advanced.ru.md#пароли-и-сравнение)

</details>

<details><summary>11. Что такое ReDoS?</summary>

Регулярное выражение с вложенными квантификаторами на специально подобранной строке даёт экспоненциальный откат и блокирует цикл событий. Упрощайте шаблоны, ограничивайте длину входа, используйте движок без отката.

→ [advanced](advanced.ru.md#redos)

</details>

<details><summary>12. Как защитить цепочку поставок npm?</summary>

Фиксировать версии lock-файлом и ставить через `npm ci`, регулярно запускать `npm audit`, ограничивать скрипты установки (`--ignore-scripts`), проверять подписи и провенанс, минимизировать зависимости.

→ [advanced](advanced.ru.md#зависимости)

</details>

<details><summary>13. Является ли модуль `vm` песочницей?</summary>

Нет: он изолирует глобальные переменные, но объекты из внешнего контекста дают доступ к конструктору `Function` и к процессу. Для недоверенного кода нужны процессы, контейнеры или изолированные среды.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>14. Что даёт модель разрешений Node.js (`--permission`)?</summary>

Ограничивает доступ процесса к файловой системе, дочерним процессам, воркерам и др.; запрещённое действие завершается `ERR_ACCESS_DENIED`. Это защита в глубину, а не замена изоляции.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>


## Шпаргалка

```text
SQL       параметры (?), не конкатенация
Команды   execFile/spawn без shell
HTML      экранирование по контексту, textContent, CSP
CSRF      SameSite + Origin + токен
Прототип  фильтр __proto__/constructor/prototype, Map
SSRF      allow list + все IP + redirect: "manual"
Путь      resolve + startsWith(root + sep)
Секреты   env/vault; crypto.randomBytes; timingSafeEqual
Пароли    scrypt/argon2 + соль
Пакеты    npm ci, npm audit, --ignore-scripts
Процесс   --permission, минимальные права
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)

## Источники

- [Node.js: Permissions](https://nodejs.org/api/permissions.html)
- [Node.js: Security best practices](https://nodejs.org/en/docs/guides/security)
- [Node.js: vm — не механизм безопасности](https://nodejs.org/api/vm.html#vm-executing-javascript)
- [OWASP: Node.js Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Nodejs_Security_Cheat_Sheet.html)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
