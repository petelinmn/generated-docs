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
updated: 2026-12-24
---

# Typer: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [09 · Type hints](../../modules/09-type-hints/basics.en.md), [11 · Files and I/O](../../modules/11-files-and-io/basics.en.md) · **Time:** ~1.5 h

## What this library is about

A script that needs parameters usually begins with parsing `sys.argv`: check the number of arguments, convert strings to numbers, print a hint. The standard `argparse` copes but needs a lot of boilerplate. Typer builds a command-line interface from a function signature: arguments, types and defaults turn into parameters, checks and the `--help` text. This is the same idea as in [FastAPI](../../modules/19-web-fastapi/basics.en.md): types instead of manual parsing.

By the end the reader can:

- turn a function into a command with arguments, options and flags;
- assemble an application from several subcommands;
- finish a program with an exit code and write errors to stderr;
- test commands with a test run without a terminal.

## How a command-line interface works

An analogy: a service window with a form. The visitor says what is needed (the command) and fills in the form fields (arguments and options). The clerk checks the fields and refuses with an explanation if something is wrong. Typer is this clerk: it builds the form from the function's annotations.

```mermaid
flowchart LR
    A["Line: orders add ann 12.5"] --> B["Typer: find the add command"]
    B --> C["Convert and validate arguments by types"]
    C -->|error| D["Message and code 2"]
    C -->|success| E["Call the add function"]
    E --> F["Exit code 0"]
```

New terms:

- **Argument** — a required value by position: `orders add ann 12.5`.
- **Option** — a named optional parameter: `--customer ann`.
- **Flag** — a switch option without a value: `--yes`.
- **Subcommand** — a separate action inside one program: `add`, `list`, `cancel`, like `git commit`.
- **Exit code** — the number a program finishes with: `0` success, anything else an error; scripts and CI learn the result from it.
- **stdout and stderr** — two output streams: the result and error messages.

Installation: `pip install typer`. The examples were run on Python 3.15.2, Typer 0.29; output without color (`NO_COLOR=1`), terminal width 80.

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

## A scenario: an order-tracking utility

The `orders` utility keeps orders in a JSON file and has three subcommands: `add`, `list` (with a filter) and `cancel` (with a confirmation). The file `orders.py`:

```python
import json
from pathlib import Path
from typing import Annotated

import typer

app = typer.Typer(help="Manage orders stored in a JSON file.")
DB = Path("orders.json")


def load() -> list[dict]:
    return json.loads(DB.read_text()) if DB.exists() else []


@app.command()
def add(customer: str, total: Annotated[float, typer.Argument(min=0.01)]) -> None:
    """Add an order for CUSTOMER with the given TOTAL."""
    orders = load()
    orders.append({"id": len(orders) + 1, "customer": customer, "total": total})
    DB.write_text(json.dumps(orders))
    typer.echo(f"added order {len(orders)}")


@app.command("list")
def list_orders(customer: Annotated[str | None, typer.Option(help="Filter by customer")] = None) -> None:
    """Show orders."""
    for o in load():
        if customer is None or o["customer"] == customer:
            typer.echo(f"{o['id']:>3}  {o['customer']:<6} {o['total']:>8.2f}")


@app.command()
def cancel(order_id: int, yes: Annotated[bool, typer.Option("--yes", help="Do not ask")] = False) -> None:
    """Cancel order ORDER_ID."""
    if not yes:
        typer.confirm(f"Cancel order {order_id}?", abort=True)
    orders = [o for o in load() if o["id"] != order_id]
    DB.write_text(json.dumps(orders))
    typer.echo(f"cancelled {order_id}")


if __name__ == "__main__":
    app()
```

To check commands without a terminal, `CliRunner` is used: it calls the application in-process and returns the exit code and output. The file `run.py`:

```python
import os
os.environ["NO_COLOR"] = "1"
from typer.testing import CliRunner
from orders import app
r = CliRunner()
def show(args, **kw):
    res = r.invoke(app, args, **kw)
    print("$ orders", " ".join(args), "->", res.exit_code)
    print(res.output.rstrip())
import pathlib; pathlib.Path("orders.json").unlink(missing_ok=True)
show(["add", "ann", "12.5"])
show(["add", "bob", "3"])
show(["add", "ann", "0"])
show(["list"])
show(["list", "--customer", "ann"])
show(["cancel", "1"], input="n\n")
show(["cancel", "1", "--yes"])
show(["list"])
```

Output (`root` is the program name that `CliRunner` substitutes):

```text
$ orders add ann 12.5 -> 0
added order 1
$ orders add bob 3 -> 0
added order 2
$ orders add ann 0 -> 2
Usage: root add [OPTIONS] {customer} {total}
Try 'root add --help' for help.
┌─ Error ─────────────────────────────────────────────────────────────────────┐
│ Invalid value for 'total': Input should be greater than or equal to 0.01    │
└─────────────────────────────────────────────────────────────────────────────┘
$ orders list -> 0
  1  ann       12.50
  2  bob        3.00
$ orders list --customer ann -> 0
  1  ann       12.50
$ orders cancel 1 -> 1
Cancel order 1? [y/N]: n
Aborted.
$ orders cancel 1 --yes -> 0
cancelled 1
$ orders list -> 0
  2  bob        3.00
```

### Walkthrough

- `Typer()` builds the application; each function with `@app.command()` becomes a subcommand. The name comes from the function name, and `@app.command("list")` sets another (a function cannot be called `list` without shadowing the built-in name).
- `add ann 12.5` finished with code `0`. The string `"12.5"` became a `float`: Typer performed the conversion by the annotation.
- `add ann 0` violated `min=0.01`: code `2`, an error message naming the parameter, and the `add` function was not called, and the file did not change.
- `list --customer ann` showed one record: the `customer` parameter with `| None` is an optional option, the filter is applied when it is present.
- `cancel 1` without `--yes` asked for confirmation; the answer `n` gave `Aborted.` and code `1` (`typer.confirm(..., abort=True)`). With `--yes` there is no question, the order is deleted.
- The last `list` confirms the result: only order `2` is left.

## How to design a command line

A command is a thin wrapper over ordinary functions. In the scenario `load()` and writing to the file can be moved to a separate module that knows nothing about the command line: then it is tested by ordinary tests, and Typer stays the layer of argument parsing. This is the same separation as between a request handler and business logic in a web service.

The choice between an argument and an option is determined by meaning. What makes a command meaningless without it (whom to add the order to, which number to cancel) is made an argument. What refines behaviour (a filter, a confirmation, a format) is an option with a default. Dangerous actions are protected by a confirmation and a `--yes` flag for automatic runs: this way the command can be called safely by hand and without a person, from a script.

Exit codes are part of the interface. Success is `0`, usage errors are `2` (Typer itself does this), other failures are other non-zero codes through `raise typer.Exit(code=...)`. Error messages are written to `stderr` (`typer.echo(..., err=True)`) so that the pipeline `orders list | sort` does not mix the result with diagnostics. Pretty tables and colour are provided by the [Rich](../rich/overview.en.md) library; Typer uses it for help and errors if it is installed.

## Testing and maintenance

A utility lives longer than it seems when writing it: it is called from scripts, schedules and CI pipelines, so changing the output format or the exit code breaks other people's processes. So a command-line interface is treated as a public contract: the names of commands, options and exit codes are changed deliberately. The `CliRunner` from the scenario lets you fix this contract with tests: both the exit code and the output text are checked, and the file system is isolated with a temporary folder (`tmp_path` from pytest, [module 12](../../modules/12-testing-pytest/basics.en.md)).

The `--help` text is documentation too, and it is always up to date because it is built from the code. So a command's description is written in the docstring and an option's description in `help=`; a separate file describing the parameters is not needed. If a utility gets dozens of commands, they are grouped into nested applications (`app.add_typer(...)`), like `git remote add`.

Finally, distribution. A utility is packaged with an entry point (`[project.scripts]` in `pyproject.toml`, [module 16](../../modules/16-packaging/basics.en.md)): after installation the user runs `orders add ann 12.5` rather than `python orders.py ...`. This way the command is available from any directory, and the version and dependencies are described explicitly.

A typical path of a utility's growth is this: first one script with `typer.run(main)`, then several commands in one `Typer()`, then moving the logic into separate modules with tests, finally a package with an entry point. It is worth moving to the next step when the previous one starts to get in the way: the script gets a second task, a command gets logic that needs checking, the utility gets users on other machines.

## When to use what

| Task | Tool | Why |
|---|---|---|
| a utility with commands and typed parameters | Typer | parameters from annotations, help for free |
| a one-off script with one or two parameters | `sys.argv` or `argparse` | no dependencies |
| the library under Typer | Click | more control, but more code |
| configuration from a file and the environment | [pydantic](../pydantic/overview.en.md) settings | not command-line parameters |
| an interactive full-screen interface | Textual | a separate library |
| a service, not a utility | [FastAPI](../../modules/19-web-fastapi/basics.en.md) | a network interface instead of a terminal |

Comparison: in C# a similar role is played by `System.CommandLine` and Spectre.Console.Cli; in Go — `cobra`. All of them build help and parsing from a command description; Typer differs in that the description is an ordinary function signature.

## Try it yourself

1. Run `orders --help`. What is in the command list and where do their descriptions come from?
2. Run `orders add ann abc`. What is the exit code?
3. Run the non-existent command `orders remove`. What comes back?
4. Answer `y` to the question of `cancel 5`. What happens if order 5 does not exist?

<details>
<summary>Answers</summary>

1. The list contains `add`, `list`, `cancel`; each description is the first line of the function's docstring, and the application title is the `help=` argument in `Typer(...)`. The help also shows the service options `--install-completion`, `--show-completion` and `--help`.
2. Code `2`: the message "Input should be a valid number…" — the input did not convert to `float`, the function was not called.
3. Code `2` and the message `No such command 'remove'.`
4. Nothing breaks: code `0`, the output `cancelled 5`. The function does not check whether the order exists — a gap in the scenario that should be closed with exit code `1` and a message to `stderr`.

</details>

## Summary

- Typer builds a command line from a function signature: an argument is a parameter without a default, an option is one with it, a flag is a `bool`.
- Types and constraints are checked automatically: on error, code `2` and a clear message, the function is not called.
- Several commands are assembled into `Typer()` with `@app.command()` decorators.
- The exit code and `stderr` are part of the interface; dangerous actions are protected by a confirmation and a `--yes` flag.
- Commands are tested with `CliRunner` without a terminal; logic is moved out of commands into ordinary functions.

**Next:** the [advanced level](advanced.en.md) covers nested command groups, context and tests; output decoration is provided by [Rich](../rich/overview.en.md).

## Related materials

- [Advanced theory](advanced.en.md): subcommands, context, tests

## Sources

- [Typer: First Steps](https://typer.tiangolo.com/tutorial/first-steps/)
- [Typer: CLI Arguments](https://typer.tiangolo.com/tutorial/arguments/)
- [Typer: CLI Options](https://typer.tiangolo.com/tutorial/options/)
- [Typer: Terminating](https://typer.tiangolo.com/tutorial/terminating/)
