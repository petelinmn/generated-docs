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
updated: 2026-12-24
---

# A CLI application: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the Typer library](../../libraries/typer/overview.en.md), [the Rich library](../../libraries/rich/overview.en.md), [module 11 · Files](../../modules/11-files-and-io/basics.en.md) · **Time:** ~30 min.

## What this recipe is about

A script used only by its author can be written any way. A utility run by colleagues, automation scripts and CI has to be designed: it has commands, help, exit codes, clear errors and tests. The recipe assembles such a utility from two libraries of the track: Typer is responsible for parsing commands, Rich for output.

By the end of the recipe the reader can:

- build an application with several commands and help;
- output a result for a person (a table) and for a program (`--json`);
- report errors to `stderr` and finish with an exit code;
- test the utility with automatic tests without touching real data.

## How the utility works

An analogy: a reception desk. A visitor names a command ("add", "mark", "show"), the desk takes the arguments, performs the action on a shared register and answers: to a person with a formatted table, to another program with a JSON line. On an error the desk refuses with clear text and a special signal (an exit code).

```mermaid
flowchart LR
    A["Command line"] --> B["Typer: command and arguments"]
    B --> C["Logic: load / save"]
    C --> D[("notes.json")]
    B --> E{"Output format"}
    E -->|default| F["Rich: a table in stdout"]
    E -->|--json| G["JSON in stdout"]
    B -->|error| H["Message in stderr + code 1"]
```

New terms:

- **Command** — a named action of the application (`add`, `done`, `list`).
- **Exit code** — the number a process finishes with: `0` success, `1` execution error, `2` incorrect invocation.
- **stdout and stderr** — the result stream and the error-message stream; they are separated so that the result can be passed further down a pipeline.
- **Machine-readable output** — a format (usually JSON) parsed by another program.

The examples were run on Python 3.15.2, Typer 0.29, Rich 15.0 (output without color, width 80).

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

## A scenario: notes with completion and JSON

The minimal version can only add and show. Let us extend it: the `done` command marks a note as done, `list --json` outputs data for programs, the error "no such note" goes to `stderr` with code `1`, and the file path is taken from the `NOTES_FILE` environment variable — so tests do not touch real data.

`notes.py`:

```python
import json
import os
from pathlib import Path
from typing import Annotated

import typer
from rich.console import Console
from rich.table import Table

app = typer.Typer(help="A tiny notes manager.", no_args_is_help=True)
console = Console()
err = Console(stderr=True)


def store() -> Path:
    # path comes from the environment so tests never touch real data
    return Path(os.environ.get("NOTES_FILE", "notes.json"))


def load() -> list[dict]:
    p = store()
    return json.loads(p.read_text()) if p.exists() else []


def save(items: list[dict]) -> None:
    store().write_text(json.dumps(items))


@app.command()
def add(text: str) -> None:
    """Add a note."""
    items = load()
    items.append({"id": len(items) + 1, "text": text, "done": False})
    save(items)
    console.print(f"added [bold]#{len(items)}[/]")


@app.command()
def done(note_id: int) -> None:
    """Mark a note as done."""
    items = load()
    for n in items:
        if n["id"] == note_id:
            n["done"] = True
            save(items)
            console.print(f"done #{note_id}")
            return
    err.print(f"error: no note #{note_id}")
    raise typer.Exit(code=1)


@app.command("list")
def list_(as_json: Annotated[bool, typer.Option("--json", help="Machine-readable output")] = False) -> None:
    """List notes."""
    items = load()
    if as_json:
        typer.echo(json.dumps(items))
        return
    table = Table("ID", "Done", "Text")
    for n in items:
        table.add_row(str(n["id"]), "x" if n["done"] else "", n["text"])
    console.print(table)


if __name__ == "__main__":
    app()
```

A run through `CliRunner` (output without colour):

```text
$ notes add buy milk -> 0
added #1
$ notes add write docs -> 0
added #2
$ notes done 1 -> 0
done #1
$ notes list -> 0
┌────┬──────┬────────────┐
│ ID │ Done │ Text       │
├────┼──────┼────────────┤
│ 1  │ x    │ buy milk   │
│ 2  │      │ write docs │
└────┴──────┴────────────┘
$ notes list --json -> 0
[{"id": 1, "text": "buy milk", "done": true}, {"id": 2, "text": "write docs", "done": false}]
$ notes done 9 -> 1
error: no note #9
```

Tests, `test_notes.py`:

```python
import json

import pytest
from typer.testing import CliRunner

from notes import app

runner = CliRunner()


@pytest.fixture(autouse=True)
def isolated(tmp_path, monkeypatch):
    monkeypatch.setenv("NOTES_FILE", str(tmp_path / "notes.json"))


def test_add_and_list_json():
    runner.invoke(app, ["add", "buy milk"])
    runner.invoke(app, ["add", "write docs"])
    result = runner.invoke(app, ["list", "--json"])
    assert result.exit_code == 0
    assert [n["text"] for n in json.loads(result.output)] == ["buy milk", "write docs"]


def test_done_marks_note():
    runner.invoke(app, ["add", "buy milk"])
    assert runner.invoke(app, ["done", "1"]).exit_code == 0
    assert json.loads(runner.invoke(app, ["list", "--json"]).output)[0]["done"] is True


def test_done_unknown_note_fails():
    result = runner.invoke(app, ["done", "42"])
    assert result.exit_code == 1
    assert "no note #42" in result.output
```

The result of `pytest -q`: `3 passed`.

### Walkthrough

- The `done` command looks for a note; a found one is marked and saved, and when absent it writes to `stderr` and finishes with code `1` (`raise typer.Exit(code=1)`). The last line of the run shows `error: no note #9` and code `1`.
- `list` by default draws a Rich table for a person; with `--json` it outputs one JSON line through `typer.echo` — without frames and colour so that `jq` or another program can parse it.
- Two consoles `Console()` and `Console(stderr=True)` separate the streams: the result goes to `stdout`, errors to `stderr`, and `notes list --json | jq` will not get error messages.
- The `store()` function reads the path from the environment on every call. A test with the fixture `monkeypatch.setenv("NOTES_FILE", ...)` directs data to a temporary folder, so the three tests are independent and do not spoil the real `notes.json`.
- `autouse=True` on the fixture applies the isolation to all tests of the file automatically: it cannot be forgotten.
- The test "no such note" checks both the exit code and the error text: this is the utility's contract for scripts.

## For people and for programs

A utility has two kinds of users with opposite requirements. A person needs tables, colour, hints. A program needs a stable format without decorations and reliable exit codes. So both modes are built in at once: decorated output by default and a `--json` flag for automation. After release the JSON format is treated as a contract: renaming fields breaks other people's scripts just as changing an API breaks clients.

Exit codes: `0` is success, `1` an execution error (no such note), `2` an incorrect invocation (Typer returns it itself on a wrong argument type or a missing required one). A check: `done abc` gives code `2` and the message `Invalid value for 'note_id'`, `done` without an argument gives code `2` and `Missing argument 'note_id'`, and a call without a command (because of `no_args_is_help=True`) shows help, also with code `2`.

Storage in a JSON file suits a teaching utility: it is simple and readable. The limits should be known: two simultaneous runs can overwrite each other (read, modify, write are not atomic), and the file is read into memory whole. For serious data a database is used ([module 20](../../modules/20-databases/basics.en.md)), and file writing is made atomic ([module 11](../../modules/11-files-and-io/basics.en.md)).

## Where to grow next

A minimal utility is a starting point, and it has a natural path of growth. First is installation as a command: a package with an entry point ([module 16](../../modules/16-packaging/basics.en.md)) lets you call `notes add ...` from any directory without `python notes.py`. Second is moving the logic into a separate module without Typer and Rich: the functions `add_note`, `mark_done` take and return ordinary data, and the commands only link them to the command line. Then the logic is tested without `CliRunner`, and changing the interface (for example, adding a web API) does not require rewriting.

Third is attention to compatibility. When a utility gets users, command names, flags and the `--json` format stop being an implementation detail. Renaming a flag without a warning period breaks other people's scripts, so the old name is left working and marked deprecated. Fourth is the version: the `--version` flag helps when handling reports ("which version do you have?") and is taken from the package metadata rather than from yet another constant in the code.

Finally, documentation. The `--help` text is built from the docstring and `help=`, so command descriptions are written when the function is created. Add a call example to the description: it often explains the purpose faster than a paragraph of text. There is no need to update the help and the README separately by hand: the single source is the code.

When checking a utility it is useful to mentally walk through a new user's scenario: what they will see by typing only the command name, how they learn about the available actions, what happens on a typo in an argument. If the utility answers each of these questions with a clear message and the right exit code, it is ready for use by other people.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a utility for colleagues and automation | Typer + `CliRunner` tests | commands, help, type checks |
| a one-off script for yourself | `sys.argv`, `argparse` | no dependencies |
| decorated output for a person | Rich | tables, colour |
| a result for other programs | `--json` or line-by-line text | a stable format |
| data grows, queries are needed | a database ([module 20](../../modules/20-databases/basics.en.md)) | a JSON file does not scale |
| a utility as a network service | [FastAPI](../../modules/19-web-fastapi/basics.en.md) | a network interface |

## Try it yourself

1. Run `done abc`. What exit code and what message?
2. What happens if `done` is called without an argument?
3. Remove the `isolated` fixture. What happens to the tests?
4. How to make `list --json` print `[]` on an empty file?

<details>
<summary>Answers</summary>

1. Code `2`, the message `Invalid value for 'note_id': Input should be a valid integer…`: the `done` function is not called.
2. Code `2` and `Missing argument 'note_id'.`
3. The tests will start reading and writing a shared `notes.json` in the current folder: notes from one test get into another, and a second run of the suite sees the first's data. Isolation is mandatory.
4. Nothing needs to change: `load()` returns an empty list if there is no file, and `json.dumps([])` gives `[]`.

</details>

## Summary

- The application is assembled from Typer commands; Rich is responsible for formatting output for a person.
- Programs need a separate format (`--json`), and scripts need exit codes: `0` success, `1` error, `2` incorrect invocation.
- Errors go to `stderr`, the result to `stdout`.
- The data path is taken from the environment so that tests work in a temporary folder.
- The utility is checked with `CliRunner` and pytest: the exit code and output text are part of the contract.

**Next:** the [production level](advanced.en.md) adds installing the utility as a command, a version and error handling.

## Related materials

- [Production](advanced.en.md)
- [Typer](../../libraries/typer/overview.en.md) · [Rich](../../libraries/rich/overview.en.md)

## Sources

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: Commands](https://typer.tiangolo.com/tutorial/commands/)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
