---
title: "Консольная утилита: масштаб и граничные случаи"
lang: ru
track: javascript
kind: recipe
doc: expert
slug: cli-app
part: 2
tags: [cli,nodejs,parseargs,exit-code,stdin]
versions: "Node.js 24"
status: draft
updated: 2026-12-04
---

# Консольная утилита: масштаб и граничные случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимальное](basics.ru.md) и [продакшен-решение](advanced.ru.md). Версия: Node.js 24.15.

## Справочник parseArgs

```js
import { parseArgs } from "node:util";

const config = { options: { name: { type: "string" }, tag: { type: "string", multiple: true }, "dry-run": { type: "boolean" } }, allowPositionals: true };
console.log(parseArgs({ ...config, args: ["--name=x", "--tag", "a", "--tag", "b", "--dry-run", "--", "--literal"] }));
console.log(parseArgs({ ...config, args: ["--no-dry-run"], allowNegative: true }).values);
try {
  parseArgs({ ...config, args: ["--wat"] });
} catch (e) {
  console.log(e.code);
}
console.log(parseArgs({ ...config, args: ["--wat", "x"], strict: false }).values);
```

```text
{
  values: [Object: null prototype] {
    name: 'x',
    tag: [ 'a', 'b' ],
    'dry-run': true
  },
  positionals: [ '--literal' ]
}
[Object: null prototype] { 'dry-run': false }
ERR_PARSE_ARGS_UNKNOWN_OPTION
[Object: null prototype] { wat: true }
```

| Возможность | Поведение |
|---|---|
| `type` | `"boolean"` или `"string"` |
| `short` | один символ: `-n` |
| `multiple` | значения собираются в массив |
| `default` | значение, если опции нет |
| `allowPositionals` | разрешает аргументы без имени |
| `strict` | `true` (по умолчанию): неизвестное — ошибка; `false` — игнорируется |
| `allowNegative` | `--no-<имя>` задаёт `false` для boolean |
| `tokens` | подробный разбор для своих проверок |
| `--` | всё после него — позиционное |

## Сигналы

```js
import { spawn } from "node:child_process";

const src = `
  process.on("SIGINT", () => { console.log("cleanup"); process.exit(130); });
  setInterval(() => {}, 1000);
  console.log("ready");
`;
const child = spawn(process.execPath, ["-e", src]);
let out = "";
child.stdout.on("data", (d) => {
  out += d;
  if (out.includes("ready")) child.kill("SIGINT");
});
child.on("close", (code, signal) => console.log(JSON.stringify(out), code, signal));
```

```console
"ready\ncleanup\n" 130 null
```

При `Ctrl+C` процесс получает `SIGINT`. Обработчик выполняет очистку и завершает работу с кодом 130 (128 + 2). Без обработчика процесс завершается по умолчанию. Пример запускался в Linux-контейнере: в Windows `child.kill("SIGINT")` завершает процесс без вызова обработчика.

## Цвет и терминал

```js
import { styleText } from "node:util";
console.log(JSON.stringify(styleText("red", "error")));
console.log(JSON.stringify(styleText(["bold", "green"], "ok")));
console.log(process.stdout.isTTY, process.stdout.hasColors?.());
```

```text
"error"
"ok"
undefined undefined
```

`util.styleText` учитывает, является ли поток терминалом, и переменные `NO_COLOR`/`FORCE_COLOR`; здесь вывод перенаправлен, поэтому цвет не добавлен.

> ⚠️ Проверить: поведение `styleText` при `validateStream` в вашей версии Node.js сверьте с документацией.

## Подвохи

- **`process.exit()` теряет вывод:**

```js
// process.exit() cuts pending output and cleanup; process.exitCode lets the loop drain
import { spawnSync } from "node:child_process";
const code = (src) => spawnSync(process.execPath, ["-e", src], { encoding: "utf8" });

const a = code(`process.stdout.write("x".repeat(100000) + "\\n"); process.exitCode = 3;`);
console.log("exitCode:", a.status, "bytes:", a.stdout.length);
const b = code(`setTimeout(() => console.log("late"), 50); process.exit(4);`);
console.log("exit():", b.status, JSON.stringify(b.stdout));
```

```text
exitCode: 3 bytes: 100001
exit(): 4 ""
```

В первом запуске весь вывод и код 3 сохранились, во втором отложенный `console.log` потерян: код 4, пустой вывод.

- **Числа приходят строками**: `Number(values.times)` и проверка `Number.isInteger`.
- **Ввод из терминала**: без проверки `isTTY` утилита зависнет в ожидании stdin.
- **Не перехваченное исключение** печатает стек, а не понятное сообщение: ловите ошибки на верхнем уровне.
- **Относительные пути** считаются от текущего каталога, а не от каталога скрипта.

## Компромиссы и альтернативы

- **`parseArgs`** — без зависимостей, но минимально.
- **commander, yargs, citty** — подкоманды, справка, подсказки.
- **Другой язык** (Go, Rust) — один бинарный файл без Node.js; для утилит, которые ставят на чужие машины.
- **`node --run`/скрипты npm** — для внутренних задач проекта, не для распространяемых утилит.

## Вопросы с собеседований

<details><summary>1. Почему ошибки пишут в stderr, а не в stdout?</summary>

stdout — результат, который можно передать по конвейеру (`| grep`); stderr — диагностика, она не портит данные.

→ [basics](basics.ru.md#вывод-и-код-возврата)

</details>

<details><summary>2. Что означают коды возврата 0, 1, 2?</summary>

0 — успех; 1 — общая ошибка выполнения; 2 — ошибка использования (неверные аргументы) по соглашению утилит Unix.

→ [basics](basics.ru.md#вывод-и-код-возврата)

</details>

<details><summary>3. Чем `process.exitCode` лучше `process.exit()`?</summary>

`exit()` обрывает программу сразу: отложенный вывод и очистка теряются; `exitCode` даёт циклу событий завершиться само.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>4. Как определить, что данные пришли по конвейеру?</summary>

`process.stdin.isTTY` — `true` в терминале и `undefined`, если stdin перенаправлен.

→ [advanced](advanced.ru.md#stdin-и-конвейеры)

</details>

<details><summary>5. Как тестировать CLI без запуска процесса?</summary>

Выносят логику в `main(argv, stdout)`, возвращающую код; сам запуск — под условием `import.meta.main`. Один-два теста запускают реальный процесс через `spawnSync`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>6. Зачем поле `bin` в package.json?</summary>

Оно делает файл исполняемой командой при `npm install -g` или `npm link`; нужна строка `#!/usr/bin/env node`.

→ [advanced](advanced.ru.md#публикация-как-команды)

</details>

<details><summary>7. Что делает `--` в аргументах?</summary>

Всё после него — позиционные аргументы, даже если начинаются с дефиса.

→ [expert](expert.ru.md#справочник-parseargs)

</details>

<details><summary>8. Как обработать Ctrl+C?</summary>

Подписаться на `SIGINT`, выполнить очистку и выйти с кодом 130 (128 + номер сигнала).

→ [expert](expert.ru.md#сигналы)

</details>

<details><summary>9. Когда брать commander вместо `parseArgs`?</summary>

Когда нужны подкоманды с собственными опциями, автогенерация справки и подсказки; для маленьких утилит хватает `parseArgs`.

→ [advanced](advanced.ru.md#когда-нужна-библиотека)

</details>

<details><summary>10. Почему цвет надо отключать вне терминала?</summary>

Управляющие последовательности попадают в файлы и конвейеры; `styleText` учитывает поток и переменные окружения.

→ [expert](expert.ru.md#цвет-и-терминал)

</details>


## Связанные материалы

- [Продвинутый уровень](advanced.ru.md)
- [Commander](../../libraries/commander/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)

## Источники

- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
- [Node.js: util.styleText](https://nodejs.org/api/util.html#utilstyletextformat-text-options)
- [Node.js: сигналы](https://nodejs.org/api/process.html#signal-events)
