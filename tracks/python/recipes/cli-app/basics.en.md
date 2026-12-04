---
title: "A CLI application: the minimal solution"
lang: en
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

# A CLI application: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, Typer 0.29, Rich 15.0 (output without color, width 80). **Time:** ~30 min.

## The task

A notes manager for the terminal: `add` adds a note, `list` shows a table. The data is stored in `notes.json`.

## The minimal solution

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

- `typer.Typer(no_args_is_help=True)` — with no arguments the help is shown (the last call); the exit code is 2, as for any usage error.
- The `add` function is a command; `text: str` without a default becomes a required argument.
- `@app.command("list")` sets the command name `list`, and the function is called `list_` so as not to shadow the built-in `list`.
- `Table` and `console.print` give neat output.

## What is not here yet

A single file and a hard-coded data path. No installation as a command, no tests, version, `--json`, error handling ("no such note") or stdout/stderr separation — that is [level 2](advanced.en.md).

## Beginner mistakes

- Printing the result and errors with one `print`: `notes list | grep` will capture the error messages too.
- Keeping the data path in code: tests will start spoiling real data.
- Naming the function `list`: the built-in `list` is shadowed.
- No `if __name__ == "__main__"`: the file starts the app on import.

## Related materials

- [Production](advanced.en.md)
- [Typer](../../libraries/typer/overview.en.md) · [Rich](../../libraries/rich/overview.en.md)

## Sources

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: Commands](https://typer.tiangolo.com/tutorial/commands/)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
