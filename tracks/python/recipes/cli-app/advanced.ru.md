---
title: "CLI-приложение: production"
lang: ru
track: python
kind: recipe
doc: advanced
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# CLI-приложение: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md). Примеры запускались на Python 3.15.2, uv 0.13, Typer 0.29, Rich 15.0.

## Пакет и точка входа

`pyproject.toml`:

```toml
[project]
name = "notes-cli"
version = "0.1.0"
description = "A tiny notes manager"
requires-python = ">=3.12"
dependencies = ["typer>=0.29", "rich>=15"]

[project.scripts]
notes = "notes_cli.main:app"

[build-system]
requires = ["hatchling"]
build-backend = "hatchling.build"
```

`src/notes_cli/__init__.py`:

```python
__version__ = "0.1.0"
```

`src/notes_cli/main.py`:

```python
import json
import os
from pathlib import Path
from typing import Annotated

import typer
from rich.console import Console
from rich.table import Table

from notes_cli import __version__

app = typer.Typer(help="A tiny notes manager.", no_args_is_help=True)
out = Console()
err = Console(stderr=True)


def store_path() -> Path:
    return Path(os.environ.get("NOTES_FILE", "notes.json"))


def load() -> list[dict]:
    path = store_path()
    return json.loads(path.read_text()) if path.exists() else []


def save(items: list[dict]) -> None:
    store_path().write_text(json.dumps(items, indent=2))


def version_callback(value: bool) -> None:
    if value:
        typer.echo(__version__)
        raise typer.Exit()


@app.callback()
def main(version: Annotated[bool, typer.Option("--version", callback=version_callback, is_eager=True)] = False) -> None:
    """Manage notes stored in a JSON file (NOTES_FILE)."""


@app.command()
def add(text: str, tag: Annotated[list[str] | None, typer.Option("--tag", "-t", help="Repeatable.")] = None) -> None:
    """Add a note."""
    items = load()
    items.append({"id": len(items) + 1, "text": text, "tags": tag or [], "done": False})
    save(items)
    out.print(f"added [bold]#{len(items)}[/]")


@app.command("list")
def list_(tag: Annotated[str | None, typer.Option("--tag", "-t")] = None,
          as_json: Annotated[bool, typer.Option("--json")] = False) -> None:
    """List notes."""
    items = [n for n in load() if tag is None or tag in n["tags"]]
    if as_json:
        typer.echo(json.dumps(items))
        return
    table = Table("ID", "Done", "Text", "Tags")
    for n in items:
        table.add_row(str(n["id"]), "x" if n["done"] else "", n["text"], ", ".join(n["tags"]))
    out.print(table)


@app.command()
def done(id: int) -> None:
    """Mark a note as done."""
    items = load()
    for n in items:
        if n["id"] == id:
            n["done"] = True
            save(items)
            return
    err.print(f"[red]error:[/] no note #{id}")
    raise typer.Exit(code=1)
```

`tests/test_main.py`:

```python
import json

from typer.testing import CliRunner

from notes_cli.main import app

runner = CliRunner()


def test_add_and_list(tmp_path, monkeypatch):
    monkeypatch.setenv("NOTES_FILE", str(tmp_path / "n.json"))
    assert runner.invoke(app, ["add", "milk", "-t", "home"]).exit_code == 0
    result = runner.invoke(app, ["list", "--json"])
    assert json.loads(result.output)[0]["text"] == "milk"


def test_done_missing_note_fails(tmp_path, monkeypatch):
    monkeypatch.setenv("NOTES_FILE", str(tmp_path / "n.json"))
    assert runner.invoke(app, ["done", "9"]).exit_code == 1
```

```console
$ notes --version
0.1.0
$ notes add "buy milk" -t home -t shop
added #1
$ notes add "write docs"
added #2
$ notes done 1
$ notes list
┌────┬──────┬────────────┬────────────┐
│ ID │ Done │ Text       │ Tags       │
├────┼──────┼────────────┼────────────┤
│ 1  │ x    │ buy milk   │ home, shop │
│ 2  │      │ write docs │            │
└────┴──────┴────────────┴────────────┘
$ notes list --json --tag shop
[{"id": 1, "text": "buy milk", "tags": ["home", "shop"], "done": true}]
$ notes done 9
error: no note #9
(exit code 1)
$ pytest -q
..                                                                       [100%]
2 passed
```

- `src/`-раскладка: пакет `notes_cli` не импортируется «случайно» из текущей папки.
- `[project.scripts] notes = "notes_cli.main:app"` — после установки в окружении появляется команда `notes`. Установка для разработки — `uv pip install -e .`, для пользователей — `pipx install .` или `uv tool install .`.
- `--version` — eager-опция с `callback`; версию лучше брать из метаданных пакета (`importlib.metadata.version("notes-cli")`), чтобы она не расходилась с `pyproject.toml`.
- Путь к данным берётся из `NOTES_FILE` — настройка из окружения (подробнее — рецепт управление конфигурацией).

## stdout и stderr

```python
import typer

typer.echo("data for pipes")                 # stdout: the program's result
typer.echo("warning: slow disk", err=True)   # stderr: diagnostics
```

```text
data for pipes
warning: slow disk
```

Результат уходит в stdout, диагностика — в stderr (у Rich для этого `Console(stderr=True)`, у Typer — `typer.echo(..., err=True)`). Тогда `notes list --json | jq` получает только данные, а ошибка видна пользователю.

## Коды выхода

Программа сообщает результат кодом: `0` — успех, `1` — ошибка приложения (`raise typer.Exit(code=1)`, как в `notes done 9` выше), `2` — неверное использование (Typer делает это сам для неверных параметров). Скрипты и CI опираются на код, а не на текст.

## Режим JSON

`notes list --json` печатает машинно-читаемый результат без таблицы и цвета: для человека — таблица, для программ — JSON. Это один из главных приёмов CLI, который будут вызывать скрипты.

## Справка

`app.py`:

```python
from typing import Annotated

import typer

app = typer.Typer(no_args_is_help=True)


@app.command()
def greet(name: str, shout: Annotated[bool, typer.Option(help="Uppercase the greeting.")] = False) -> None:
    """Print a greeting."""
    text = f"Hello, {name}!"
    typer.echo(text.upper() if shout else text)


if __name__ == "__main__":
    app()
```

```console
$ python app.py --help
                                                                               
 Usage: app.py [OPTIONS] {name}                                                
                                                                               
 Print a greeting.                                                             
                                                                               
┌─ Arguments ─────────────────────────────────────────────────────────────────┐
│ *    name      <str>  [required]                                            │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --shout                 --no-shout    <bool>  Uppercase the greeting.       │
│                                               [default: no-shout]           │
│ --install-completion                  <bool>  Install completion for the    │
│                                               current shell.                │
│ --show-completion                     <bool>  Show completion for the       │
│                                               current shell, to copy it or  │
│                                               customize the installation.   │
│ --help                                <bool>  Show this message and exit.   │
└─────────────────────────────────────────────────────────────────────────────┘
$ python app.py Ann --shout
HELLO, ANN!
```

Справка строится из docstring и `help=` у параметров. Хорошая справка — часть интерфейса: описывайте параметры и приводите значения по умолчанию.

## Тесты

Файл `tests/test_main.py` выше проверяет команды через `CliRunner` и подменяет путь к данным через `monkeypatch.setenv`. Тесты не ходят в настоящую файловую систему пользователя и работают без терминала.

## Лучшие практики

- Команды — тонкий слой: вынесите логику в обычные функции и тестируйте их отдельно.
- Один способ выхода из ошибки: `typer.Exit(code=n)` с понятным текстом в stderr.
- Не печатайте в командах секреты; пароли — через `prompt`/окружение.
- Стабильный формат `--json` — публичный контракт: меняйте его осторожно.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [16 · Упаковка и публикация](../../modules/16-packaging/overview.ru.md)
- Рецепт: настройка логирования

## Источники

- [Python Packaging: entry points](https://packaging.python.org/en/latest/specifications/entry-points/)
- [Python Packaging: pyproject.toml, scripts](https://packaging.python.org/en/latest/guides/writing-pyproject-toml/#creating-executable-scripts)
- [Typer: Testing](https://typer.tiangolo.com/tutorial/testing/)
- [Typer: Printing and Colors, stderr](https://typer.tiangolo.com/tutorial/printing/)
- [pipx](https://pipx.pypa.io/stable/)
- [no-color.org](https://no-color.org/)
