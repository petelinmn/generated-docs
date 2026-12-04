---
title: "Typer: basics"
lang: en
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

# Typer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, Typer 0.29; output without color (`NO_COLOR=1`), terminal width 80.

## The first command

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

- `name: str` without a default is a required positional **argument**.
- `count: int = 1` is an **option** `--count` with a type check.
- `shout: bool = False` is a `--shout/--no-shout` flag.
- The docstring became the description in `--help`; a wrong type gives a clear error and exit code 2.

## Exit codes and errors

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

`typer.echo(..., err=True)` writes to stderr; `raise typer.Exit(code=2)` ends the program with a code. Exit codes matter for scripts and CI: 0 is success, non-zero is an error.

## Common mistakes

- `print` instead of `typer.echo` — it works, but `echo` handles encodings and stderr properly.
- `sys.exit` inside a command instead of `typer.Exit` — it gets in the way of tests.
- Logic right in the command function — move it into ordinary functions and call them from the command.

## Related materials

- [Advanced theory](advanced.en.md): subcommands, context, tests

## Sources

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: CLI Arguments](https://typer.tiangolo.com/tutorial/arguments/)
- [Typer: CLI Options](https://typer.tiangolo.com/tutorial/options/)
- [Typer: Terminating](https://typer.tiangolo.com/tutorial/terminating/)
