---
title: "Commander"
lang: ru
track: javascript
kind: library
doc: overview
slug: commander
part: 2
levels: [1, 2, 3, 4, 5]
tags: [commander,cli,argument-parsing,nodejs]
versions: "commander 15.1.0, Node.js 24"
status: draft
updated: 2026-12-17
---

# Commander

🌐 **Русский** · [English](overview.en.md)

> Commander — библиотека для командной строки Node.js: описывает команды, опции и аргументы, разбирает `argv`, печатает справку и ошибки.

## Коротко

Разбор `process.argv` вручную быстро превращается в беспорядок: флаги, значения, подкоманды, справка, коды выхода. Commander описывает интерфейс декларативно и берёт на себя разбор, проверку, `--help` и `--version`.

## Ключевые идеи

- `new Command()` + `.option()`, `.argument()`, `.command()`, `.action()`.
- `parse()` по умолчанию ждёт полный `process.argv`; для тестов — `{ from: "user" }`.
- Значения опций: парсеры, значения по умолчанию, варианты (`choices`), переменные окружения.
- Ошибки пользователя — понятное сообщение и код выхода `1`; в тестах `exitOverride()` превращает выход в исключение.
- Справку и `--version` библиотека строит сама.
- Логика команд должна быть отдельной функцией: тогда её можно тестировать без разбора аргументов.

## Минимальный пример

```js
import { Command, Option, InvalidArgumentError } from "commander";

// parse user arguments (not process.argv) and print errors instead of exiting
const make = (name) =>
  new Command(name).exitOverride().configureOutput({ writeErr: (s) => console.log("stderr:", s.trimEnd()) });
const program = make("wordstat")
  .argument("<files...>", "files to read")
  .option("-n, --top <n>", "how many words to show", Number, 10)
  .option("--json", "print JSON")
  .option("--no-color", "disable colors")
  .action((files, options) => console.log(files, options));

program.parse(["a.txt", "b.txt", "-n", "3", "--json"], { from: "user" });
```

```text
[ 'a.txt', 'b.txt' ] { top: 3, color: true, json: true }
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Утилита с подкомандами, опциями и справкой | commander |
| Один-два флага | встроенный `util.parseArgs` |
| Интерактивные вопросы | отдельная библиотека для диалогов |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | команды, опции и аргументы, значения по умолчанию, справка, коды выхода |
| [2. Продвинутая теория](advanced.ru.md) | подкоманды, свои парсеры значений, варианты и переменные окружения, ошибки, асинхронные действия |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript commander level 6` |

## Связанные материалы

- [16 · Node.js: файлы, потоки, процессы](../../modules/16-nodejs-files-streams-processes/overview.ru.md)
- [15 · Тестирование](../../modules/15-testing/overview.ru.md)
- [Проект: CLI-утилита на Node.js](../../projects/cli-tool/overview.ru.md)
- Аналоги: [Python: Typer](../../../python/libraries/typer/overview.ru.md), [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)
- [Рецепт: консольная утилита](../../recipes/cli-app/overview.ru.md)
