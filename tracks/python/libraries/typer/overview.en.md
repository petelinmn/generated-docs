---
title: "Typer"
lang: en
track: python
kind: library
doc: overview
slug: typer
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [typer,cli,command-line]
versions: "Typer 0.29, Python 3.15"
status: draft
updated: 2026-12-11
---

# Typer

🌐 [Русский](overview.ru.md) · **English**

> Typer is a library for command-line tools: arguments, options, subcommands and help are derived from a function's type annotations.

## In short

An ordinary Python function becomes a command: parameters without a default are arguments, with a default — options, types define conversion and validation, the docstring becomes the help. Typer grew out of Click (since version 0.26 it includes its own copy of Click's code), uses Rich for nice help and errors, and provides `CliRunner` for tests.

## Key ideas

- `typer.run(main)` — one command; `typer.Typer()` + `@app.command()` — several.
- Types: `int`, `bool` (flags `--x/--no-x`), `Path`, `Enum`, `list[...]`.
- `Annotated[..., typer.Option(...)]` — short names, help, constraints, environment variables.
- `typer.Exit(code)`, `typer.Abort()`; parameter errors → code 2.
- `@app.callback()` and `ctx.obj` — global options.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| A CLI with subcommands, types, help | Typer |
| A script without dependencies | `argparse` |
| Click plug-ins and types are needed | Click directly |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a command from a function, arguments and options from annotations, defaults, help, exit codes |
| [2. Advanced theory](advanced.en.md) | subcommands, `Annotated` with `Argument`/`Option`, enums and paths, validation, shared context, prompts, tests with `CliRunner` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- Recipe: a CLI application
- [16 · Packaging and publishing](../../modules/16-packaging/overview.en.md) — entry points
- Analogues: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)
- [Rich](../rich/overview.en.md) — terminal output, used by Typer
Analogue in JavaScript: [Commander](../../../javascript/libraries/commander/overview.en.md)
