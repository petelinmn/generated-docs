---
title: "CLI-приложение: масштаб и грани"
lang: ru
track: python
kind: recipe
doc: expert
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# CLI-приложение: масштаб и грани

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md) и [production](advanced.ru.md). Примеры запускались на Python 3.15.2, Typer 0.29, Rich 15.0.

## Масштаб: много команд

Когда команд много, их группируют в подприложения: `app.add_typer(notes_app, name="notes")` и `app.add_typer(config_app, name="config")`; каждая группа живёт в своём модуле, а общие опции (`--verbose`, `--config`) — в `@app.callback()` с передачей через `ctx.obj` (см. [Typer: подкоманды и контекст](../../libraries/typer/advanced.ru.md)). Плагины подгружают через точки входа (`entry_points(group="notes.plugins")` из `importlib.metadata`).

## Грани и подвохи

- **Время запуска.** Каждый вызов (даже `--help`) выполняет импорты верхнего уровня. Тяжёлые библиотеки (pandas, torch) импортируйте внутри команды: запуск ускоряется в разы. Измерить: `python -X importtime`.
- **Кодировка в Windows.** Вывод в файл или пайп использует кодировку системы; для Unicode-вывода задавайте `PYTHONUTF8=1` или `sys.stdout.reconfigure(encoding="utf-8")`.
- **Цвет в CI и пайпах.** Rich и Typer сами отключают цвет вне терминала; `NO_COLOR` отключает принудительно, `FORCE_COLOR` включает.
- **Параллельный запуск.** Два процесса `notes add` одновременно перезапишут файл друг друга; для общих данных используйте блокировку файла или базу (SQLite).
- **Сигналы.** `Ctrl+C` в Typer превращается в `Abort` (код 1); долгие операции должны прибирать за собой (`try`/`finally`).
- **Нестабильный `--json`.** Изменение имён полей ломает скрипты; версионируйте или только добавляйте поля.
- **`pipx` и зависимости.** Приложение ставится в изолированное окружение; пути к данным берите из окружения или пользовательских каталогов (`platformdirs`), а не из каталога установки.

## Автодополнение и распространение

Typer добавляет `--install-completion` и `--show-completion` для bash, zsh, fish и PowerShell. Распространение: пакет в PyPI и `pipx install notes-cli` / `uv tool install notes-cli`; для пользователей без Python — один исполняемый файл (PyInstaller, shiv, zipapp), но он тяжёлый и зависит от платформы.

## Время запуска

Измеряйте, а не гадайте: `python -X importtime -m notes_cli.main --help 2> imports.txt` покажет, сколько тратится на каждый импорт. Для CLI с десятками команд применяют ленивую загрузку подкоманд.

## Альтернативы

- **argparse**: стандартная библиотека, ноль зависимостей.
- **Click**: декораторы, большая экосистема плагинов.
- **cyclopts**, **python-fire**, **docopt-ng**: другие подходы к описанию интерфейса.
- **Textual**: когда нужен полноэкранный интерфейс, а не команды.

## Вопросы с собеседований

<details><summary>1. Почему CLI делают пакетом с точкой входа, а не скриптом?</summary>

Точка входа `[project.scripts]` создаёт настоящую команду (`notes`), работающую из любой папки и в любом окружении; её ставят через `pipx`/`uv tool install`.

→ [advanced](advanced.ru.md#пакет-и-точка-входа)

</details>

<details><summary>2. Что идёт в stdout, а что в stderr?</summary>

Результат программы (данные, JSON) — stdout; сообщения об ошибках, предупреждения, прогресс — stderr. Тогда `notes list --json | jq` не ломается.

→ [advanced](advanced.ru.md#stdout-и-stderr)

</details>

<details><summary>3. Какие коды выхода использовать?</summary>

0 — успех, 1 — прикладная ошибка, 2 — неверное использование (так делает Typer); для разных ошибок можно ввести свои коды и описать их в справке.

→ [advanced](advanced.ru.md#коды-выхода)

</details>

<details><summary>4. Как сделать вывод пригодным и для людей, и для скриптов?</summary>

Таблица для человека по умолчанию, `--json` для машин; цвет отключается вне терминала и по `NO_COLOR`.

→ [advanced](advanced.ru.md#режим-json)

</details>

<details><summary>5. Как тестировать команды?</summary>

`CliRunner().invoke(app, [...])`; настройки (путь к файлу) — через переменные окружения и `monkeypatch`, а не глобальные пути.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>6. Как реализовать `--version`?</summary>

Опция с `callback` и `is_eager=True`, берущая версию из `__version__` или `importlib.metadata.version`.

→ [advanced](advanced.ru.md#пакет-и-точка-входа)

</details>

<details><summary>7. Почему CLI стартует медленно и что делать?</summary>

Импорты верхнего уровня (тяжёлые библиотеки) выполняются при любом вызове, даже `--help`. Тяжёлые импорты переносят внутрь команд.

→ [expert](expert.ru.md#время-запуска)

</details>

<details><summary>8. Как дать автодополнение оболочки?</summary>

Typer: `--install-completion`/`--show-completion`; для своих значений — `autocompletion=` у параметра.

→ [expert](expert.ru.md#автодополнение-и-распространение)

</details>

<details><summary>9. Как распространять CLI?</summary>

Опубликовать пакет и ставить через `pipx install`/`uv tool install`; либо собрать один исполняемый файл (PyInstaller, shiv) для сред без Python.

→ [expert](expert.ru.md#автодополнение-и-распространение)

</details>

<details><summary>10. Когда argparse лучше Typer?</summary>

Когда зависимости недопустимы (стандартная библиотека), скрипт мал, либо нужна полная предсказуемость разбора без зависимости от Pydantic/Rich.

→ [expert](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Production](advanced.ru.md)
- [Typer](../../libraries/typer/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)
- [18 · Производительность](../../modules/18-performance/overview.ru.md)

## Источники

- [Typer: SubCommands](https://typer.tiangolo.com/tutorial/subcommands/)
- [Typer: CLI Option autocompletion](https://typer.tiangolo.com/tutorial/options-autocompletion/)
- [Python: -X importtime](https://docs.python.org/3/using/cmdline.html#cmdoption-X)
- [Python Packaging: entry points for plugins](https://packaging.python.org/en/latest/guides/creating-and-discovering-plugins/)
- [platformdirs](https://platformdirs.readthedocs.io/en/latest/)
