---
title: "CLI-приложение: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: cli-app
part: 2
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-04
---

# CLI-приложение: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, Typer 0.29, Rich 15.0 (вывод без цвета, ширина 80). **Время:** ~30 мин.

## Задача

Менеджер заметок для терминала: `add` добавляет заметку, `list` показывает таблицу. Данные хранятся в `notes.json`.

## Минимальное решение

`notes.py`:

```python
import json
from pathlib import Path

import typer
from rich.console import Console
from rich.table import Table

app = typer.Typer(help="A tiny notes manager.", no_args_is_help=True)
console = Console()
STORE = Path("notes.json")


def load() -> list[dict]:
    return json.loads(STORE.read_text()) if STORE.exists() else []


@app.command()
def add(text: str) -> None:
    """Add a note."""
    items = load()
    items.append({"id": len(items) + 1, "text": text, "done": False})
    STORE.write_text(json.dumps(items))
    console.print(f"added [bold]#{len(items)}[/]")


@app.command("list")
def list_() -> None:
    """List notes."""
    table = Table("ID", "Done", "Text")
    for n in load():
        table.add_row(str(n["id"]), "x" if n["done"] else "", n["text"])
    console.print(table)


if __name__ == "__main__":
    app()
```

```console
$ python notes.py add "buy milk"
added #1
$ python notes.py add "write docs"
added #2
$ python notes.py list
┌────┬──────┬────────────┐
│ ID │ Done │ Text       │
├────┼──────┼────────────┤
│ 1  │      │ buy milk   │
│ 2  │      │ write docs │
└────┴──────┴────────────┘
$ python notes.py
                                                                               
 Usage: notes.py [OPTIONS] COMMAND [ARGS]...                                   
                                                                               
 A tiny notes manager.                                                         
                                                                               
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --install-completion        <bool>  Install completion for the current      │
│                                     shell.                                  │
│ --show-completion           <bool>  Show completion for the current shell,  │
│                                     to copy it or customize the             │
│                                     installation.                           │
│ --help                      <bool>  Show this message and exit.             │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Commands ──────────────────────────────────────────────────────────────────┐
│ add   Add a note.                                                           │
│ list  List notes.                                                           │
└─────────────────────────────────────────────────────────────────────────────┘
(exit code 2)
```

- `typer.Typer(no_args_is_help=True)` — без аргументов выводится справка (последний вызов); код выхода при этом 2, как у любой ошибки использования.
- Функция `add` — команда; `text: str` без значения по умолчанию становится обязательным аргументом.
- `@app.command("list")` задаёт имя команды `list`, функция называется `list_`, чтобы не затенять встроенный `list`.
- `Table` и `console.print` дают аккуратный вывод.

## Что здесь ещё нет

Единственный файл и жёстко заданный путь к данным. Нет установки как команды, тестов, версии, `--json`, обработки ошибок («заметки нет») и разделения stdout/stderr — это [уровень 2](advanced.ru.md).

## Ошибки новичка

- Печатать результат и ошибки одним `print`: `notes list | grep` захватит и сообщения об ошибках.
- Хранить путь к данным в коде: тесты начнут портить настоящие данные.
- Называть функцию `list`: затеняется встроенный `list`.
- Нет `if __name__ == "__main__"`: файл при импорте запускает приложение.

## Связанные материалы

- [Production](advanced.ru.md)
- [Typer](../../libraries/typer/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)

## Источники

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: Commands](https://typer.tiangolo.com/tutorial/commands/)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
