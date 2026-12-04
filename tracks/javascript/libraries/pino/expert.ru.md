---
title: "Pino: экспертная теория"
lang: ru
track: javascript
kind: library
doc: expert
slug: pino
part: 2
tags: [pino,logging,structured-logging,nodejs]
versions: "pino 10.4.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Pino: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15, pino 10.4.0.

## Справочник

| Область | Возможности |
|---|---|
| Создание | `pino(options, destination)`, `pino.destination`, `pino.transport`, `pino.multistream` |
| Методы записи | `trace`, `debug`, `info`, `warn`, `error`, `fatal`, `silent` |
| Параметры | `level`, `base`, `timestamp`, `messageKey`, `formatters`, `serializers`, `redact`, `mixin`, `customLevels`, `useOnlyCustomLevels`, `transport` |
| Логгер | `child`, `bindings`, `setBindings`, `isLevelEnabled`, `level`, `levelVal`, `flush` |
| Утилиты | `pino.levels`, `pino.stdSerializers`, `pino.symbols` |

```js
import pino from "pino";
console.log(["child", "bindings", "flush", "isLevelEnabled", "setBindings"].filter((n) => typeof pino()[n] !== "function"));
console.log(["destination", "transport", "multistream", "stdSerializers", "levels", "symbols"].map((n) => [n, n in pino]).filter(([, ok]) => !ok));
```

```text
[]
[]
```

Пустые массивы — все перечисленные члены существуют в версии 10.4.0.

## Внутреннее устройство

Логгер собирает запись в строку напрямую (без промежуточного форматирования объекта в дерево) и пишет её в приёмник. Уровень проверяется до сборки: выключенные методы заменены пустыми функциями, поэтому `log.debug(...)` при уровне `info` почти ничего не стоит. Транспорты запускаются в потоке `worker_threads`: основной поток передаёт строку и продолжает работать.

## Подвохи

- **Аргументы вычисляются до вызова.** `log.debug(expensive())` вычислит `expensive()` даже при выключенном уровне; проверяйте `isLevelEnabled` или передавайте функцию в `mixin`.
- **Ошибка не под ключом `err`** не получит `stack`: передайте `{ err }`.
- **`redact` скрывает только перечисленные пути**: секрет в другом поле или в тексте сообщения останется в записи.
- **Асинхронная запись** (транспорт, неблокирующее назначение) при аварийном завершении может потерять последние записи: перед выходом дождитесь записи (`flush`).
- **Числовой уровень** — не строка: для людей используйте `formatters.level`.
- **`pino-pretty` в продакшене** замедляет приложение и ломает машинную обработку.

## Компромиссы и альтернативы

- **Winston** — гибче по форматам и транспортам, но медленнее; **Bunyan** — предшественник с похожей идеей; **`console`** — без уровней и структуры.
- **OpenTelemetry logs** — стандарт для связи журналов с трассировками; pino можно подключить через интеграцию.
- **Сбор без логгера**: писать `console.log(JSON.stringify(...))` — просто, но без уровней, `redact` и скорости.

## Вопросы с собеседований

<details><summary>1. В каком формате pino пишет записи?</summary>

Одна строка — один JSON-объект: `level`, `time`, `pid`, `hostname`, `msg` и ваши поля.

→ [basics](basics.ru.md#запись-и-формат)

</details>

<details><summary>2. Какие числовые значения у уровней?</summary>

`trace` 10, `debug` 20, `info` 30, `warn` 40, `error` 50, `fatal` 60; запись выводится, если её уровень ≥ уровня логгера.

→ [basics](basics.ru.md#уровни)

</details>

<details><summary>3. Как добавить поля ко всем записям запроса?</summary>

`child({ reqId })`: поля `bindings` попадают в каждую запись дочернего логгера.

→ [basics](basics.ru.md#дочерние-логгеры)

</details>

<details><summary>4. Как не писать пароли в журнал?</summary>

Опция `redact` с путями (`password`, `user.token`, `headers.*.secret`); `remove: true` удаляет ключ, а не маскирует.

→ [advanced](advanced.ru.md#скрытие-секретов)

</details>

<details><summary>5. Как правильно логировать ошибку?</summary>

Под ключом `err`: `log.error({ err }, "msg")` — стандартный сериализатор добавит `type`, `message`, `stack`.

→ [advanced](advanced.ru.md#ошибки)

</details>

<details><summary>6. Почему pino быстрый?</summary>

Минимум работы в основном потоке: сериализация строки без форматирования; тяжёлое (красивый вывод, отправка) выносится в транспорт — отдельный поток или процесс.

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>7. Чем `pino-pretty` отличается от продакшен-вывода?</summary>

Он читает JSON и красиво печатает для разработки; в продакшене пишут сырой JSON и обрабатывают его внешним сборщиком.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>8. Что делает `formatters.level`?</summary>

Меняет форму поля уровня (например, строка вместо числа); число по умолчанию удобно для сравнения.

→ [advanced](advanced.ru.md#форматирование-и-mixin)

</details>

<details><summary>9. Что делает `mixin`?</summary>

Функция, поля которой добавляются к каждой записи (например, идентификатор трассы); вызывается на каждую запись.

→ [advanced](advanced.ru.md#форматирование-и-mixin)

</details>

<details><summary>10. Что происходит с `console.log("%s", x)`‑подобными шаблонами?</summary>

Pino поддерживает `%s`, `%d`, `%j`, `%o` в сообщении, но предпочтительнее структурированные поля.

→ [basics](basics.ru.md#запись-и-формат)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- Аналоги: [Python: structlog](../../../python/libraries/structlog/overview.ru.md), [C#: Serilog](../../../csharp/libraries/serilog/overview.ru.md)

## Источники

- [Pino: API](https://getpino.io/#/docs/api)
- [Pino: Best practices](https://getpino.io/#/docs/help)
- [Node.js: worker_threads](https://nodejs.org/api/worker_threads.html)
