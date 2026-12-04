---
title: "Commander: экспертная теория"
lang: ru
track: javascript
kind: library
doc: expert
slug: commander
part: 2
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-04
---

# Commander: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15, commander 15.1.0.

## Справочник

| Область | Возможности |
|---|---|
| Команда | `new Command(name)`, `description`, `version`, `alias`, `summary`, `command`, `addCommand`, `action`, `hook` |
| Аргументы | `argument("<a>")`, `argument("[a]")`, `<a...>`, значение по умолчанию и парсер аргумента |
| Опции | `option(flags, description, parser, default)`, `requiredOption`, `addOption(new Option(...))`, `--no-*` |
| `Option` | `choices`, `default`, `env`, `preset`, `argParser`, `conflicts`, `implies`, `hideHelp`, `makeOptionMandatory` |
| Разбор | `parse`, `parseAsync`, `{ from: "node" \| "electron" \| "user" }`, `allowUnknownOption`, `allowExcessArguments`, `passThroughOptions`, `enablePositionalOptions` |
| Результат | `opts()`, `optsWithGlobals()`, `args`, `getOptionValue`, `getOptionValueSource` |
| Справка | `helpInformation`, `outputHelp`, `addHelpText`, `helpOption`, `showHelpAfterError`, `showSuggestionAfterError`, `configureHelp` |
| Вывод и выход | `exitOverride`, `configureOutput`, `CommanderError`, `InvalidArgumentError` |

```js
import { Command, Option, InvalidArgumentError } from "commander";
const c = new Command();
const names = ["hook", "addCommand", "alias", "helpOption", "addHelpText", "showHelpAfterError", "showSuggestionAfterError",
  "passThroughOptions", "enablePositionalOptions", "combineFlagAndOptionalValue", "optsWithGlobals", "getOptionValueSource",
  "setOptionValueWithSource", "allowUnknownOption", "allowExcessArguments", "exitOverride", "configureOutput", "configureHelp",
  "createCommand", "copyInheritedSettings", "summary", "nameFromFilename", "executableDir", "parseAsync", "outputHelp", "helpInformation"];
console.log(names.filter((n) => typeof c[n] !== "function"));
const o = new Option("-x");
console.log(["preset", "argParser", "hideHelp", "makeOptionMandatory", "implies", "conflicts", "env", "choices", "default"].filter((n) => typeof o[n] !== "function"));
```

```text
[]
[]
```

Пустые массивы — все перечисленные методы существуют в версии 15.1.0.

## Внутреннее устройство

`Command` хранит список опций, аргументов и подкоманд. `parse` делит `argv` на опции и аргументы, находит подкоманду по имени, вызывает парсеры значений, проверяет обязательные и конфликтующие опции и вызывает `action`. Ошибка пользователя проходит через `error()`: печать в `writeErr` и `process.exit` (или `CommanderError`, если включён `exitOverride`). Для автономных исполняемых подкоманд есть отдельный механизм запуска файлов — `executableDir`.

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const p = make("u").allowUnknownOption().argument("[rest...]").action((rest) => console.log(rest));
p.parse(["--zz", "q"], { from: "user" });

const t = make("t").option("-a").passThroughOptions().argument("<cmd>").argument("[args...]").action((cmd, args) => console.log(cmd, args));
t.parse(["-a", "git", "--version"], { from: "user" });
```

```text
[ '--zz', 'q' ]
git [ '--version' ]
```

## Подвохи

- **`parse()` без `{ from: "user" }`** отбрасывает первые два элемента — в тестах потеряются два аргумента.
- **Лишние аргументы — ошибка** (`commander.excessArguments`): если нужны любые, объявите `[rest...]` или `allowExcessArguments()`.
- **Неизвестная опция — ошибка**, пока не вызван `allowUnknownOption()`.
- **Опции подкоманды не видны родителю** (и наоборот): используйте `optsWithGlobals()` или `enablePositionalOptions()`.
- **Асинхронное действие и `parse`**: ошибка в `async` останется необработанной — нужен `parseAsync`.
- **Печать из действия не перехватывается `configureOutput`** — он управляет лишь выводом самой библиотеки.

## Компромиссы и альтернативы

- **`util.parseArgs`** встроен в Node.js: без подкоманд и справки, зато без зависимостей.
- **yargs**, **oclif**, **cac**, **citty** — другие CLI-фреймворки с похожими идеями; oclif — для крупных плагинных CLI.
- **Ручной разбор** — только для одного-двух флагов.

## Вопросы с собеседований

<details><summary>1. Что принимает `parse` по умолчанию?</summary>

Полный `process.argv`: первые два элемента — путь к `node` и к скрипту. Для массива «только аргументов» нужен `{ from: "user" }`.

→ [basics](basics.ru.md#аргументы-и-опции)

</details>

<details><summary>2. Как задать опцию с числом?</summary>

Парсер значения третьим аргументом: `.option("-n, --top <n>", "desc", Number, 10)`; для проверки бросьте `InvalidArgumentError`.

→ [advanced](advanced.ru.md#свои-парсеры-значений)

</details>

<details><summary>3. Что делает `--no-color`?</summary>

Создаёт булеву опцию `color` со значением `true` по умолчанию; флаг `--no-color` делает её `false`.

→ [basics](basics.ru.md#флаги-и-отрицание)

</details>

<details><summary>4. Как повторяемая опция собирает значения?</summary>

Парсер со вторым параметром `previous`: `(v, prev) => prev.concat(v)` и начальное значение `[]`.

→ [advanced](advanced.ru.md#свои-парсеры-значений)

</details>

<details><summary>5. Чем `argument("<x>")` отличается от `[x]`?</summary>

`<x>` обязателен, `[x]` необязателен; `<x...>`/`[x...]` собирают остаток в массив.

→ [basics](basics.ru.md#аргументы-и-опции)

</details>

<details><summary>6. Как протестировать CLI без завершения процесса?</summary>

`exitOverride()` превращает выход в исключение `CommanderError` с `code` и `exitCode`; вывод ошибок перехватывается `configureOutput`.

→ [advanced](advanced.ru.md#ошибки-и-коды-выхода)

</details>

<details><summary>7. Откуда берётся значение опции: флаг, окружение или умолчание?</summary>

Приоритет: командная строка → `env()` → `default`; источник даёт `getOptionValueSource`.

→ [advanced](advanced.ru.md#варианты-и-переменные-окружения)

</details>

<details><summary>8. Что делает `parseAsync`?</summary>

Ждёт асинхронные `action` и хуки; с обычным `parse` отклонённый промис останется необработанным.

→ [advanced](advanced.ru.md#асинхронные-действия)

</details>

<details><summary>9. Как передать «остаток» команды дальше (как `git --version`)?</summary>

`passThroughOptions()` на команде: опции после первого аргумента не разбираются, а попадают в аргументы.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Зачем `optsWithGlobals()`?</summary>

Подкоманда видит только свои опции; `optsWithGlobals()` объединяет их с опциями родителей.

→ [advanced](advanced.ru.md#подкоманды)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Проект: CLI-утилита на Node.js](../../projects/cli-tool/overview.ru.md)
- Аналоги: [Python: Typer](../../../python/libraries/typer/overview.ru.md), [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)

## Источники

- [Commander.js: README](https://github.com/tj/commander.js#readme)
- [Commander.js: CHANGELOG](https://github.com/tj/commander.js/blob/master/CHANGELOG.md)
- [Node.js: util.parseArgs](https://nodejs.org/api/util.html#utilparseargsconfig)
