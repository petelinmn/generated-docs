---
title: "A CLI application"
lang: en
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

# A CLI application

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to make a command-line utility in Python — from a single file to a package with an entry point, tests and neat output.

## In short

A utility grows from a script into a package: commands and subcommands on [Typer](../../libraries/typer/overview.en.md), nice output on [Rich](../../libraries/rich/overview.en.md), settings from the environment, exit codes and tests. An entry point in `pyproject.toml` turns a function into a `notes` command that can be installed with `pipx` or `uv tool`.

## Key ideas

- Commands are annotated functions; Typer builds parsing and help.
- The result goes to stdout, diagnostics to stderr; `--json` for scripts.
- Exit codes: 0, 1 (an application error), 2 (wrong usage).
- Settings come from environment variables; replaced in tests.
- `[project.scripts]` — installation as a command; tests through `CliRunner`.

## Minimal example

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

## When to use and when not

| Situation | Choice |
|---|---|
| A utility for yourself and your team, with subcommands | the whole recipe |
| A one-off script | `argparse` or `typer.run(main)` |
| You need a service, not a command | [FastAPI](../../modules/19-web-fastapi/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal Typer command: add, show, mark; table output; exit code |
| [2. Advanced theory](advanced.en.md) | a package with an entry point, stdout and stderr, `--json`, config from the environment, tests, `--version` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [Typer](../../libraries/typer/overview.en.md) · [Rich](../../libraries/rich/overview.en.md)
- [16 · Packaging and publishing](../../modules/16-packaging/overview.en.md)
- Recipe: configuration management
- Analogues: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)
- [Recipe: configuration management](../config-management/overview.en.md)
