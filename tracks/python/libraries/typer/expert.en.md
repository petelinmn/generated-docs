---
title: "Typer: expert"
lang: en
track: python
kind: library
doc: expert
slug: typer
part: 2
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-04
---

# Typer: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, Typer 0.29.

## Reference

| `typer.Option` / `typer.Argument` | Purpose |
|---|---|
| `"--name", "-n"` | option names |
| `help`, `rich_help_panel` | help and a group in the help |
| `min`, `max`, `clamp` | a number range |
| `exists`, `file_okay`, `dir_okay`, `readable`, `resolve_path` | path checks |
| `envvar` | an environment variable |
| `prompt`, `confirmation_prompt`, `hide_input` | interactive input |
| `callback`, `is_eager` | custom handling, an early call |
| `show_default`, `hidden` | display in the help |

| Exit code | When |
|---|---|
| 0 | success |
| 1 | `typer.Abort()`, an unhandled exception |
| 2 | a usage error (wrong parameters) |
| n | `typer.Exit(code=n)` |

## Internals

Typer reads the function signature (`inspect` + annotations), builds command, option and argument objects from it and hands command-line parsing to them. Since version 0.26 these are classes from Typer's own copy of Click's code (`typer._click`), not from the `click` package; Typer depends on Rich and Pydantic, not on Click:

```python
from importlib.metadata import requires

import typer
from typer.core import TyperCommand

print(sorted(r.split(">")[0].split(";")[0].strip() for r in requires("typer")))
print([c.__module__ for c in TyperCommand.__mro__[:2]])
```

```text
['annotated-doc', 'colorama', 'pydantic', 'rich', 'shellingham']
['typer.core', 'typer._click.core']
```

The consequence: plug-ins and types written for Click do not work with Typer. Help and errors are formatted by Rich if it is installed; completion for bash/zsh/fish/PowerShell is installed with `--install-completion`.

## Gotchas

### The --version option

```python
from typing import Annotated

import typer
from typer.testing import CliRunner

app = typer.Typer()


def version_cb(value: bool) -> None:
    if value:
        typer.echo("todo 1.4.0")
        raise typer.Exit()


@app.callback()
def main(version: Annotated[bool | None, typer.Option("--version", callback=version_cb, is_eager=True)] = None) -> None:
    pass


@app.command()
def run() -> None:
    typer.echo("running")


r = CliRunner().invoke(app, ["--version", "run"])
print(r.exit_code, r.output.strip())
```

```text
0 todo 1.4.0
```

`is_eager=True` processes the option before the others: `--version` works even if the subcommand is wrong or required parameters are missing.

### More

- A mutable default (`list[str] = []`) is better replaced with `None` and a check inside.
- A single command in `Typer()` without a callback runs **without** a subcommand name; add `@app.callback()` to keep subcommands.
- A `bool` without a default is a required flag; flags are usually given `= False`.
- Colored output in tests and CI: turn it off with `NO_COLOR=1` or compare by content.

## Trade-offs and alternatives

- **argparse**: the standard library, zero dependencies; good for small scripts.
- **Click**: decorators instead of annotations, full control, a plug-in ecosystem.
- **cyclopts**, **python-fire**: alternatives with similar ideas.
- **Typer**: a fast start and readability at the cost of depending on Rich and Pydantic.

## Interview questions

<details><summary>1. What is Typer?</summary>

A CLI library (grew out of Click, since 0.26 it includes its code): command parameters come from the function signature and type annotations — arguments, options, types, help, completion.

→ [basics](basics.en.md#the-first-command)

</details>

<details><summary>2. How does Typer tell an argument from an option?</summary>

A parameter without a default is a positional argument; with a default — an option `--name`. Explicitly — `typer.Argument`/`typer.Option` in `Annotated`.

→ [basics](basics.en.md#the-first-command)

</details>

<details><summary>3. How do you set an exit code?</summary>

`raise typer.Exit(code=n)`; parameter parsing errors give code 2, `typer.Abort()` gives 1.

→ [basics](basics.en.md#exit-codes-and-errors)

</details>

<details><summary>4. How do you make subcommands?</summary>

`app = typer.Typer()`, functions with `@app.command()`; nested groups — `app.add_typer(sub, name=...)`.

→ [advanced](advanced.en.md#subcommands)

</details>

<details><summary>5. Where do you handle global options?</summary>

In `@app.callback()`: it runs before the subcommand; shared state goes into `ctx.obj`.

→ [advanced](advanced.en.md#global-options-and-context)

</details>

<details><summary>6. How do you test a Typer CLI?</summary>

`typer.testing.CliRunner().invoke(app, [...], input=...)` — without starting a process; `exit_code` and `output` are checked.

→ [advanced](advanced.en.md#tests)

</details>

<details><summary>7. How do you restrict option values?</summary>

An `Enum` (choices), `min`/`max` for numbers, `Path(exists=True, ...)` for files, a `callback` for your own checks.

→ [advanced](advanced.en.md#subcommands)

</details>

<details><summary>8. How do you implement `--version`?</summary>

An option with a `callback` and `is_eager=True` that prints the version and raises `typer.Exit()` before the other parameters are processed.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. How does Typer differ from argparse?</summary>

argparse is in the standard library with no dependencies but verbose; Typer is declarative through types and gives subcommands, colored help and a test runner.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>10. How do you ask for a password?</summary>

`typer.Option(..., prompt=True, hide_input=True)` or `typer.prompt(..., hide_input=True)`.

→ [advanced](advanced.en.md#prompts)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Rich](../rich/overview.en.md)

## Sources

- [Typer: Click](https://typer.tiangolo.com/tutorial/click/)
- [Typer: Release Notes](https://typer.tiangolo.com/release-notes/)
- [Typer: Version CLI Option, is_eager](https://typer.tiangolo.com/tutorial/options/version/)
- [Typer: CLI Option autocompletion](https://typer.tiangolo.com/tutorial/options-autocompletion/)
- [Click: Exit codes](https://click.palletsprojects.com/en/stable/exceptions/)
- [argparse](https://docs.python.org/3/library/argparse.html)
