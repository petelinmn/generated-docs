---
title: "Rich"
lang: en
track: python
kind: library
doc: overview
slug: rich
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-11
---

# Rich

🌐 [Русский](overview.ru.md) · **English**

> Rich is a library for nice terminal output: color and styles through markup, tables, panels, trees, progress bars, highlighting of code and tracebacks.

## In short

Instead of `print` you use `Console.print`: it understands `[bold red]…[/]` markup, wraps text to the terminal width and prints ready-made components (renderables) — `Table`, `Panel`, `Tree`, `Syntax`, `Markdown`. Rich itself detects whether it writes to a terminal: when output goes to a file or a pipe, color is turned off. Typer, pip and many CLIs use it.

## Key ideas

- `Console` is the output point: width, color, theme, file.
- `[style]text[/]` markup; user data is escaped with `escape`.
- Renderables: `Table`, `Panel`, `Tree`, `Columns`, `Syntax`, `Markdown`; your own — through `__rich__`.
- `RichHandler` for logging, `track`/`Progress` for progress, `rich.traceback.install()` for tracebacks.
- For tests — `Console(file=io.StringIO(), width=N)` or `capture()`.

## Minimal example

```python
from rich.console import Console
from rich.table import Table

console = Console(width=40)
console.print("[bold red]Error:[/] file [i]a.txt[/i] not found")

table = Table(title="Services")
table.add_column("Name")
table.add_column("Port", justify="right")
table.add_column("Status")
table.add_row("api", "8000", "[green]up[/]")
table.add_row("worker", "-", "[red]down[/]")
console.print(table)
```

```text
Error: file a.txt not found
         Services
┌────────┬──────┬────────┐
│ Name   │ Port │ Status │
├────────┼──────┼────────┤
│ api    │ 8000 │ up     │
│ worker │    - │ down   │
└────────┴──────┴────────┘
```

## When to use and when not

| Task | Choice |
|---|---|
| Human-readable CLI output: tables, color, progress | Rich |
| A full-screen interface with widgets | Textual (built on Rich) |
| Machine-readable output, logs for an aggregator | `print`/`json`, structlog |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | `Console.print` and markup, tables, panels, pretty data output, escaping, logging, `track` |
| [2. Advanced theory](advanced.en.md) | `Text` and styles, themes, trees and columns, `Syntax`/`Markdown`, `Progress`, capturing and exporting output, the `__rich__` protocols, tracebacks |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [Typer](../typer/overview.en.md) — CLIs, uses Rich for help
- Recipe: a CLI application
- Recipe: logging setup
- Analogues: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)
- [structlog](../structlog/overview.en.md) — structured logging
