---
title: "Typer: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Typer: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, Typer 0.29; вывод — без цвета (`NO_COLOR=1`), ширина терминала 80.

## Первая команда

`app.py`:

```python
import typer


def main(name: str, count: int = 1, shout: bool = False) -> None:
    """Greet NAME several times."""
    for _ in range(count):
        text = f"Hello, {name}!"
        typer.echo(text.upper() if shout else text)


if __name__ == "__main__":
    typer.run(main)
```

```console
$ python app.py Ann
Hello, Ann!
$ python app.py Ann --count 2 --shout
HELLO, ANN!
HELLO, ANN!
$ python app.py --help
                                                                               
 Usage: app.py [OPTIONS] {name}                                                
                                                                               
 Greet NAME several times.                                                     
                                                                               
┌─ Arguments ─────────────────────────────────────────────────────────────────┐
│ *    name      <str>  [required]                                            │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --count                  <int>   [default: 1]                               │
│ --shout    --no-shout    <bool>  [default: no-shout]                        │
│ --help                   <bool>  Show this message and exit.                │
└─────────────────────────────────────────────────────────────────────────────┘
$ python app.py Ann --count two
Usage: app.py [OPTIONS] {name}
Try 'app.py --help' for help.
┌─ Error ─────────────────────────────────────────────────────────────────────┐
│ Invalid value for '--count': Input should be a valid integer, unable to     │
│ parse string as an integer                                                  │
└─────────────────────────────────────────────────────────────────────────────┘
```

- `name: str` без значения по умолчанию — обязательный позиционный **аргумент**.
- `count: int = 1` — **опция** `--count` с проверкой типа.
- `shout: bool = False` — флаг `--shout/--no-shout`.
- Docstring стал описанием в `--help`; неверный тип — понятная ошибка и код выхода 2.

## Коды выхода и ошибки

`app.py`:

```python
from pathlib import Path

import typer


def main(path: Path) -> None:
    if not path.exists():
        typer.echo(f"error: {path} not found", err=True)
        raise typer.Exit(code=2)
    typer.echo(f"{path.name}: {len(path.read_text().splitlines())} lines")


if __name__ == "__main__":
    typer.run(main)
```

`notes.txt`:

```text
a
b
c
```

```console
$ python app.py notes.txt
notes.txt: 3 lines
$ python app.py missing.txt
error: missing.txt not found
```

`typer.echo(..., err=True)` пишет в stderr; `raise typer.Exit(code=2)` завершает программу с кодом. Коды выхода важны для скриптов и CI: 0 — успех, не 0 — ошибка.

## Частые ошибки

- `print` вместо `typer.echo` — работает, но `echo` корректно обрабатывает кодировки и stderr.
- `sys.exit` внутри команды вместо `typer.Exit` — мешает тестам.
- Логика прямо в функции команды — выносите её в обычные функции и вызывайте из команды.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): подкоманды, контекст, тесты

## Источники

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: CLI Arguments](https://typer.tiangolo.com/tutorial/arguments/)
- [Typer: CLI Options](https://typer.tiangolo.com/tutorial/options/)
- [Typer: Terminating](https://typer.tiangolo.com/tutorial/terminating/)
