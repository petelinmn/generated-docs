---
title: "Typer: экспертная теория"
lang: ru
track: python
kind: library
doc: expert
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Typer: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, Typer 0.29.

## Справочник

| `typer.Option` / `typer.Argument` | Назначение |
|---|---|
| `"--name", "-n"` | имена опции |
| `help`, `rich_help_panel` | справка и группа в справке |
| `min`, `max`, `clamp` | диапазон чисел |
| `exists`, `file_okay`, `dir_okay`, `readable`, `resolve_path` | проверки путей |
| `envvar` | переменная окружения |
| `prompt`, `confirmation_prompt`, `hide_input` | интерактивный ввод |
| `callback`, `is_eager` | своя обработка, ранний вызов |
| `show_default`, `hidden` | отображение в справке |

| Код выхода | Когда |
|---|---|
| 0 | успех |
| 1 | `typer.Abort()`, необработанное исключение |
| 2 | ошибка использования (неверные параметры) |
| n | `typer.Exit(code=n)` |

## Внутреннее устройство

Typer читает сигнатуру функции (`inspect` + аннотации), строит по ней объекты команд, опций и аргументов и передаёт им разбор командной строки. С версии 0.26 это классы из собственной копии кода Click внутри Typer (`typer._click`), а не из пакета `click`; Typer зависит от Rich и Pydantic, а не от Click:

```python
from importlib.metadata import requires

import typer
from typer.core import TyperCommand

print(sorted(r.split(">")[0].split(";")[0].strip() for r in requires("typer")))
print([c.__module__ for c in TyperCommand.__mro__[:2]])
```

```text
['annotated-doc', 'colorama', 'pydantic', 'rich', 'shellingham']
['typer.core', 'typer._click.core']
```

Следствие: плагины и типы, написанные для Click, с Typer не работают. Справку и ошибки оформляет Rich, если он установлен; автодополнение для bash/zsh/fish/PowerShell ставится командой `--install-completion`.

## Подвохи

### Опция --version

```python
from typing import Annotated

import typer
from typer.testing import CliRunner

app = typer.Typer()


def version_cb(value: bool) -> None:
    if value:
        typer.echo("todo 1.4.0")
        raise typer.Exit()


@app.callback()
def main(version: Annotated[bool | None, typer.Option("--version", callback=version_cb, is_eager=True)] = None) -> None:
    pass


@app.command()
def run() -> None:
    typer.echo("running")


r = CliRunner().invoke(app, ["--version", "run"])
print(r.exit_code, r.output.strip())
```

```text
0 todo 1.4.0
```

`is_eager=True` обрабатывает опцию раньше остальных: `--version` срабатывает, даже если подкоманда неверна или обязательные параметры не переданы.

### Ещё

- Изменяемое значение по умолчанию (`list[str] = []`) лучше заменить на `None` и проверку внутри.
- Одна команда в `Typer()` без callback запускается **без** имени подкоманды; добавьте `@app.callback()`, чтобы сохранить подкоманды.
- `bool` без значения по умолчанию — обязательный флаг; обычно флаги делают с `= False`.
- Вывод с цветом в тестах и CI: отключайте `NO_COLOR=1` или сравнивайте по содержимому.

## Компромиссы и альтернативы

- **argparse**: стандартная библиотека, ноль зависимостей; хорош для маленьких скриптов.
- **Click**: декораторы вместо аннотаций, полный контроль, экосистема плагинов.
- **cyclopts**, **python-fire**: альтернативы с похожими идеями.
- **Typer**: быстрый старт и читаемость за счёт зависимостей Rich и Pydantic.

## Вопросы с собеседований

<details><summary>1. Что такое Typer?</summary>

Библиотека для CLI (выросла из Click, с 0.26 включает его код в себя): параметры команды берутся из сигнатуры функции и аннотаций типов — аргументы, опции, типы, справка, автодополнение.

→ [basics](basics.ru.md#первая-команда)

</details>

<details><summary>2. Как Typer отличает аргумент от опции?</summary>

Параметр без значения по умолчанию — позиционный аргумент; с значением по умолчанию — опция `--name`. Явно — `typer.Argument`/`typer.Option` в `Annotated`.

→ [basics](basics.ru.md#первая-команда)

</details>

<details><summary>3. Как задать код выхода?</summary>

`raise typer.Exit(code=n)`; ошибки разбора параметров дают код 2, `typer.Abort()` — 1.

→ [basics](basics.ru.md#коды-выхода-и-ошибки)

</details>

<details><summary>4. Как сделать подкоманды?</summary>

`app = typer.Typer()`, функции с `@app.command()`; вложенные группы — `app.add_typer(sub, name=...)`.

→ [advanced](advanced.ru.md#подкоманды)

</details>

<details><summary>5. Где обрабатывать глобальные опции?</summary>

В `@app.callback()`: он выполняется до подкоманды; общее состояние кладут в `ctx.obj`.

→ [advanced](advanced.ru.md#общие-опции-и-контекст)

</details>

<details><summary>6. Как тестировать CLI на Typer?</summary>

`typer.testing.CliRunner().invoke(app, [...], input=...)` — без запуска процесса; проверяются `exit_code` и `output`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>7. Как ограничить значения опции?</summary>

`Enum` (варианты), `min`/`max` для чисел, `Path(exists=True, ...)` для файлов, `callback` для своих проверок.

→ [advanced](advanced.ru.md#подкоманды)

</details>

<details><summary>8. Как реализовать `--version`?</summary>

Опция с `callback` и `is_eager=True`, которая печатает версию и поднимает `typer.Exit()` до обработки остальных параметров.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>9. Чем Typer отличается от argparse?</summary>

argparse в стандартной библиотеке и без зависимостей, но многословен; Typer декларативен через типы, даёт подкоманды, справку с цветом и тестовый раннер.

→ [expert](expert.ru.md#компромиссы-и-альтернативы)

</details>

<details><summary>10. Как запросить пароль?</summary>

`typer.Option(..., prompt=True, hide_input=True)` или `typer.prompt(..., hide_input=True)`.

→ [advanced](advanced.ru.md#подсказки-ввода)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Rich](../rich/overview.ru.md)

## Источники

- [Typer: Click](https://typer.tiangolo.com/tutorial/click/)
- [Typer: Release Notes](https://typer.tiangolo.com/release-notes/)
- [Typer: Version CLI Option, is_eager](https://typer.tiangolo.com/tutorial/options/version/)
- [Typer: CLI Option autocompletion](https://typer.tiangolo.com/tutorial/options-autocompletion/)
- [Click: Exit codes](https://click.palletsprojects.com/en/stable/exceptions/)
- [argparse](https://docs.python.org/3/library/argparse.html)
