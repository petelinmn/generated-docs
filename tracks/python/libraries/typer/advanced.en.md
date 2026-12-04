---
title: "Typer: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Typer: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2, Typer 0.29.

## Subcommands

`app.py`:

```python
from enum import Enum
from typing import Annotated

import typer

app = typer.Typer(help="Manage a todo list.", no_args_is_help=True)
TODOS: list[str] = ["buy milk"]


class Fmt(str, Enum):
    text = "text"
    json = "json"


@app.command()
def add(title: Annotated[str, typer.Argument(help="What to do")],
        priority: Annotated[int, typer.Option("--priority", "-p", min=1, max=5)] = 3) -> None:
    """Add a task."""
    TODOS.append(title)
    typer.echo(f"added {title!r} (p{priority}), total {len(TODOS)}")


@app.command("list")
def list_(fmt: Annotated[Fmt, typer.Option("--format")] = Fmt.text) -> None:
    """Show tasks."""
    if fmt is Fmt.json:
        import json
        typer.echo(json.dumps(TODOS))
    else:
        for i, t in enumerate(TODOS, 1):
            typer.echo(f"{i}. {t}")


if __name__ == "__main__":
    app()
```

```console
$ python app.py --help
                                                                               
 Usage: app.py [OPTIONS] COMMAND [ARGS]...                                     
                                                                               
 Manage a todo list.                                                           
                                                                               
┌─ Options ───────────────────────────────────────────────────────────────────┐
│ --install-completion        <bool>  Install completion for the current      │
│                                     shell.                                  │
│ --show-completion           <bool>  Show completion for the current shell,  │
│                                     to copy it or customize the             │
│                                     installation.                           │
│ --help                      <bool>  Show this message and exit.             │
└─────────────────────────────────────────────────────────────────────────────┘
┌─ Commands ──────────────────────────────────────────────────────────────────┐
│ add   Add a task.                                                           │
│ list  Show tasks.                                                           │
└─────────────────────────────────────────────────────────────────────────────┘
$ python app.py add "read a book" -p 1
added 'read a book' (p1), total 2
$ python app.py add x -p 9
Usage: app.py add [OPTIONS] {title}
Try 'app.py add --help' for help.
┌─ Error ─────────────────────────────────────────────────────────────────────┐
│ Invalid value for '--priority' / '-p': Input should be less than or equal   │
│ to 5                                                                        │
└─────────────────────────────────────────────────────────────────────────────┘
$ python app.py list --format json
["buy milk"]
```

- `typer.Typer(help=..., no_args_is_help=True)` is a command group; `@app.command("list")` sets the name when the function is named differently.
- `Annotated[int, typer.Option("--priority", "-p", min=1, max=5)]` — names and a range check.
- An `Enum` becomes a choice of values.
- Nested groups: `app.add_typer(users_app, name="users")` → `app users add …`.

## Global options and context

`app.py`:

```python
from dataclasses import dataclass
from typing import Annotated

import typer

app = typer.Typer()


@dataclass
class State:
    verbose: bool = False
    env: str = "dev"


@app.callback()
def main(ctx: typer.Context,
         verbose: Annotated[bool, typer.Option("--verbose", "-v")] = False,
         env: Annotated[str, typer.Option(envvar="APP_ENV")] = "dev") -> None:
    """Global options go before the subcommand."""
    ctx.obj = State(verbose, env)


@app.command()
def deploy(ctx: typer.Context, service: str,
           yes: Annotated[bool, typer.Option("--yes/--no-yes", prompt="Really deploy?")] = False) -> None:
    state: State = ctx.obj
    if not yes:
        raise typer.Abort()
    if state.verbose:
        typer.echo(f"[{state.env}] deploying {service}...")
    typer.echo("done")


if __name__ == "__main__":
    app()
```

```console
$ python app.py -v --env prod deploy api --yes
[prod] deploying api...
done
$ python app.py deploy api --no-yes
Aborted.
```

`@app.callback()` runs before any subcommand — the place for global options (`--verbose`, `--env`). `envvar="APP_ENV"` takes the value from an environment variable. `prompt=` asks for the value if it was not passed; `typer.Abort()` cancels with code 1.

## Prompts

```python
import typer
from typer.testing import CliRunner

app = typer.Typer()


@app.command()
def login(user: str, password: str = typer.Option(..., prompt=True, hide_input=True)) -> None:
    typer.echo(f"{user} logged in, password length {len(password)}")


result = CliRunner().invoke(app, ["ann"], input="s3cret\n")
print(result.exit_code)
print(result.output)
```

```text
0
Password: 
ann logged in, password length 6
```

## Paths

```python
from pathlib import Path
from typing import Annotated

import typer
from typer.testing import CliRunner

app = typer.Typer()


@app.command()
def count(files: Annotated[list[Path], typer.Argument(exists=True, dir_okay=False, readable=True)]) -> None:
    for f in files:
        typer.echo(f"{f}: {f.stat().st_size} bytes")


Path("a.txt").write_text("hello")
r = CliRunner().invoke(app, ["a.txt", "missing.txt"])
print(r.exit_code)
print(r.output.strip().splitlines()[-2])
```

```text
2
│ Invalid value for 'files': file 'missing.txt' does not exist.               │
```

`Path` with `exists=True`, `dir_okay=False`, `readable=True` checks files before the function is called.

## Tests

`test_todo.py`:

```python
from typer.testing import CliRunner

from todo import app

runner = CliRunner()


def test_add():
    result = runner.invoke(app, ["add", "write tests", "-p", "2"])
    assert result.exit_code == 0
    assert "added 'write tests' (p2)" in result.output


def test_bad_priority():
    result = runner.invoke(app, ["add", "x", "--priority", "0"])
    assert result.exit_code == 2
```

```console
$ pytest -q
..                                                                       [100%]
2 passed in …s
```

`CliRunner.invoke` calls the application in the same process, captures the output and the exit code; `input=` feeds input for prompts.

## Best practices

- Thin commands: parameter parsing and output; logic in separate functions.
- Exit codes and error messages on stderr.
- Tests through `CliRunner` for every command.
- An entry point in `pyproject.toml` (`[project.scripts]`) — the command is installed with `uv tool install`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- Recipe: a CLI application

## Sources

- [Typer: Commands](https://typer.tiangolo.com/tutorial/commands/)
- [Typer: SubCommands (add_typer)](https://typer.tiangolo.com/tutorial/subcommands/)
- [Typer: Callback and Context](https://typer.tiangolo.com/tutorial/commands/context/)
- [Typer: Prompt](https://typer.tiangolo.com/tutorial/options/prompt/)
- [Typer: Path](https://typer.tiangolo.com/tutorial/parameter-types/path/)
- [Typer: Testing](https://typer.tiangolo.com/tutorial/testing/)
