---
title: "CLI-приложение"
lang: ru
track: python
kind: recipe
doc: overview
slug: cli-app
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [cli,typer,rich,entry-points,packaging]
versions: "Python 3.15, Typer 0.29, Rich 15.0"
status: draft
updated: 2026-12-11
---

# CLI-приложение

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как сделать командную утилиту на Python — от одного файла до пакета с точкой входа, тестами и аккуратным выводом.

## Коротко

Утилита из скрипта вырастает в пакет: команды и подкоманды на [Typer](../../libraries/typer/overview.ru.md), красивый вывод на [Rich](../../libraries/rich/overview.ru.md), настройки из окружения, коды выхода и тесты. Точка входа в `pyproject.toml` превращает функцию в команду `notes`, которую можно поставить через `pipx` или `uv tool`.

## Ключевые идеи

- Команды — функции с аннотациями; Typer строит разбор и справку.
- Результат — в stdout, диагностика — в stderr; `--json` для скриптов.
- Коды выхода: 0, 1 (ошибка приложения), 2 (неверное использование).
- Настройки — из переменных окружения; в тестах подменяются.
- `[project.scripts]` — установка как команды; тесты через `CliRunner`.

## Минимальный пример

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

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Утилита для себя и команды, с подкомандами | рецепт целиком |
| Одноразовый скрипт | `argparse` или `typer.run(main)` |
| Нужен сервис, а не команда | [FastAPI](../../modules/19-web-fastapi/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальная команда на Typer: добавить, показать, отметить; вывод таблицей; код выхода |
| [2. Продвинутая теория](advanced.ru.md) | пакет с точкой входа, stdout и stderr, `--json`, конфиг из окружения, тесты, `--version` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Typer](../../libraries/typer/overview.ru.md) · [Rich](../../libraries/rich/overview.ru.md)
- [16 · Упаковка и публикация](../../modules/16-packaging/overview.ru.md)
- Рецепт: управление конфигурацией
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)
- [Рецепт: управление конфигурацией](../config-management/overview.ru.md)
