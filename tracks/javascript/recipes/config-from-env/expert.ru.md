---
title: "Конфигурация из окружения: масштаб и граничные случаи"
lang: ru
track: javascript
kind: recipe
doc: expert
slug: config-from-env
part: 2
tags: [configuration,environment-variables,env-file,zod,twelve-factor]
versions: "Node.js 24, zod 4.6.7"
status: draft
updated: 2026-12-04
---

# Конфигурация из окружения: масштаб и граничные случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутое решение](advanced.ru.md). Примеры запускались на Node.js 24.15.

## Слои конфигурации

```js
const defaults = { port: 3000, logLevel: "info", features: { beta: false } };
const fromFile = { port: 4000, features: { beta: true } };
const fromEnv = { logLevel: "debug" };

const merge = (a, b) =>
  Object.fromEntries(
    Object.entries({ ...a, ...b }).map(([k, v]) => [k, v && typeof v === "object" && a[k] ? merge(a[k], v) : v]),
  );

console.log([defaults, fromFile, fromEnv].reduce(merge));
```

```text
{ port: 4000, logLevel: 'debug', features: { beta: true } }
```

Типичный порядок (от слабого к сильному): значения по умолчанию в коде → файл настроек (JSON) → переменные окружения → аргументы командной строки. Каждый слой переопределяет предыдущий; слияние — глубокое для вложенных объектов, но массивы обычно заменяются целиком. После слияния — одна проверка схемой.

## Справочник

| Способ | Что даёт | Замечания |
|---|---|---|
| `process.env` | переменные окружения процесса | только строки |
| `node --env-file=.env` | загрузка файла до запуска | не перезаписывает существующие переменные |
| `--env-file-if-exists` | то же, без ошибки при отсутствии файла | для необязательных файлов |
| `process.loadEnvFile(path)` | загрузка из кода | бросает `ENOENT` для отсутствующего файла |
| `util.parseEnv(text)` | разбор текста `.env` в объект | ничего не меняет в `process.env` |
| JSON-файл + `JSON.parse` | структурированные настройки | секреты не хранить |

## Внутреннее устройство

`process.env` — специальный объект: присваивание любого значения превращает его в строку (`process.env.A = 1` сохранит `"1"`), а `undefined` становится строкой `"undefined"`. Переменные окружения наследуются дочерними процессами и видны локально (например, через список процессов или `/proc/<pid>/environ`) — это важно для секретов.

## Подвохи

- **Присваивание в `process.env` приводит к строке**: `process.env.X = undefined` даст строку `"undefined"` — удаляйте через `delete process.env.X`:

```js
process.env.A = 1;
process.env.B = undefined;
console.log(typeof process.env.A, process.env.A, JSON.stringify(process.env.B));
delete process.env.B;
console.log(process.env.B);
```

```text
string 1 "undefined"
undefined
```
- **`||` вместо `??`** подменяет значения, которые вам нужны (пустую строку, `0`).
- **`Boolean("false")` — `true`**: сравнивайте со строкой или используйте `z.stringbool()`.
- **Пустая переменная (`PORT=`)** — это `""`, а не `undefined`: схема `z.coerce.number()` превратит её в `0`, поэтому ограничивайте минимумом.
- **Заморозка поверхностная**: `Object.freeze` не замораживает вложенные объекты.
- **Чтение `process.env` по всему коду** разносит зависимость от окружения — читайте один раз при старте и передавайте объект.
- **Кавычки и комментарии в `.env`** разбираются правилами Node.js; разные библиотеки (`dotenv` и др.) ведут себя чуть по-разному.
- **Секреты в аргументах командной строки** видны в списке процессов.

## Компромиссы и альтернативы

- **dotenv**, **envalid**, **convict** — популярные библиотеки; встроенный `--env-file` и zod закрывают большинство задач без зависимостей.
- **Секрет-хранилища** (Vault, облачные менеджеры секретов, Kubernetes Secrets) — для продакшена вместо файлов.
- **Файлы конфигурации** (JSON/YAML) — для структурированных настроек, не для секретов.

## Вопросы с собеседований

<details><summary>1. Почему значения `process.env` — всегда строки?</summary>

Окружение процесса — текст: `process.env.PORT` равен `"8080"`, а не числу; значения нужно приводить и проверять самим.

→ [basics](basics.ru.md#переменные-окружения--это-строки)

</details>

<details><summary>2. Чем `||` опасен при чтении конфигурации?</summary>

После приведения `Number("0")` равно `0` — ложное значение, и `||` заменит его значением по умолчанию. Подставляйте умолчание через `??` до приведения типа.

→ [basics](basics.ru.md#значения-по-умолчанию)

</details>

<details><summary>3. Что значит «быстрый отказ» (fail fast) для конфигурации?</summary>

Проверить всё окружение при старте и завершиться с понятным списком ошибок, а не падать позже в случайном месте.

→ [advanced](advanced.ru.md#схема-на-zod)

</details>

<details><summary>4. Какой источник главнее: переменная окружения или файл `.env`?</summary>

Уже заданная переменная окружения: `--env-file` и `process.loadEnvFile` не перезаписывают существующие значения.

→ [advanced](advanced.ru.md#файлы-env)

</details>

<details><summary>5. Как загрузить `.env` без библиотек?</summary>

Флаг `node --env-file=.env` или `process.loadEnvFile(".env")`; разобрать содержимое можно через `util.parseEnv`.

→ [advanced](advanced.ru.md#файлы-env)

</details>

<details><summary>6. Почему нельзя коммитить `.env`?</summary>

В нём секреты: файл идёт в `.gitignore`, а в репозитории лежит `.env.example` без значений.

→ [advanced](advanced.ru.md#файлы-env)

</details>

<details><summary>7. Как тестировать конфигурацию?</summary>

Функция `loadConfig(env)` принимает объект окружения параметром — тесты передают свои значения и не трогают `process.env`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>8. Как не вывести секрет в журнал?</summary>

Маскируйте значения перед логированием и не логируйте объект конфигурации целиком.

→ [advanced](advanced.ru.md#секреты)

</details>

<details><summary>9. Зачем `Object.freeze` для конфигурации?</summary>

Чтобы случайное изменение в коде не меняло настройки на ходу; заморозка поверхностная — вложенные объекты замораживают отдельно.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем слоистая конфигурация лучше одного источника?</summary>

Значения по умолчанию, файл и окружение объединяются в понятном порядке приоритета: окружение переопределяет файл, файл — умолчания.

→ [expert](expert.ru.md#слои-конфигурации)

</details>


## Связанные материалы

- [Продвинутое решение](advanced.ru.md)
- [Zod](../../libraries/zod/overview.ru.md)
- Аналоги: [Python: управление конфигурацией](../../../python/recipes/config-management/overview.ru.md)

## Источники

- [The Twelve-Factor App: Config](https://12factor.net/config)
- [Node.js: process.env](https://nodejs.org/api/process.html#processenv)
- [Node.js: Command-line options](https://nodejs.org/api/cli.html#--env-fileconfig)
