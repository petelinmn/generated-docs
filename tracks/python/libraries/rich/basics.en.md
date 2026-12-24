---
title: "Rich: basics"
lang: en
track: python
kind: library
doc: basics
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-24
---

# Rich: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · Environment](../../modules/01-environment/basics.en.md), [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md) · **Time:** ~1 h

## What this library is about

Scripts and command-line utilities talk to a person through the terminal. The ordinary `print` outputs solid text: the important cannot be told from the minor, a table has to be aligned with spaces by hand, and a long operation looks hung. Rich solves this: colours and styles, tables, panels, pretty output of structures, progress indicators and log highlighting, while still working correctly without a terminal (output to a file, a pipe).

By the end the reader can:

- output styled text through the markup `[bold red]…[/]`;
- build tables and panels;
- safely output data containing square brackets;
- connect Rich to `logging` and show progress.

## How the library works

An analogy: a shop-window dresser. The content (text, data) is ready; the dresser decides how to show it: a frame, colour, columns. If the "window" does not support colour (output to a file), the dresser quietly simplifies the decoration, and the content stays.

```mermaid
flowchart LR
    A["Data: strings, dicts, lists"] --> B["Console.print"]
    B --> C["Markup and styles"]
    B --> D["Renderable: Table, Panel, Progress"]
    C --> E{"Terminal with colour?"}
    D --> E
    E -->|yes| F["Coloured output with frames"]
    E -->|no| G["Plain text"]
```

New terms:

- **Console (`Console`)** — the output object: it knows the terminal width and colour capabilities.
- **Markup** — tags in square brackets inside a string: `[bold]text[/bold]`.
- **Renderable** — any object Rich can draw: a table, a panel, a tree, styled text.
- **Log handler (`RichHandler`)** — output pluggable into `logging` with colour by levels.

More about logs is in the [logging setup recipe](../../recipes/logging-setup/overview.en.md).

The examples were run on Python 3.15.2, Rich 15.0 with output redirected to a file on Windows: so there is no color and the borders are simple (`┌─┐`) — see the [borders gotcha](expert.en.md#borders-on-windows). In a terminal you will see color and, for example, a heavy table header border.

## Installation

```console
uv add rich
```

## Console and markup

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

- `Console(width=40)` — the width is set explicitly so the output is the same; without it Rich takes the terminal width.
- Markup: `[bold red]…[/]` opens a style and closes the last one; `[i]…[/i]` closes by name. Styles: `bold`, `italic` (`i`), `underline`, colors (`red`, `#ff8800`, `rgb(…)`), background — `on white`.
- `Table`: `add_column` (alignment `justify`), `add_row`; markup works in cells too.

## Panels and rules

```python
from rich.console import Console
from rich.panel import Panel

console = Console(width=40)
console.rule("Deploy")
console.print(Panel("All services are up", title="prod", expand=False))
console.print("a", "b", sep="-", end="!\n")
console.print("centered", justify="center")
```

```text
──────────────── Deploy ────────────────
┌─────── prod ────────┐
│ All services are up │
└─────────────────────┘
a-b!
                centered
```

`rule` draws a separator with a title, `Panel` puts a border around the content (`expand=False` — sized to the text). `print` accepts `sep`, `end`, `justify`, `style` — like the built-in `print`, but with formatting.

## Pretty data output

```python
from rich.console import Console

console = Console(width=40)
console.print({"name": "api", "replicas": 3, "ports": [80, 443], "debug": False})
console.print_json('{"name": "api", "ports": [80, 443]}')
```

```text
{
    'name': 'api',
    'replicas': 3,
    'ports': [80, 443],
    'debug': False
}
{
  "name": "api",
  "ports": [
    80,
    443
  ]
}
```

Dicts, lists and other objects are printed with line breaks and (in a terminal) highlighting. `print_json` formats a JSON string.

## Escaping

```python
from rich.console import Console
from rich.markup import escape

console = Console(width=50)
user = "[bold]admin[/bold]"
console.print(f"user: {user}")
console.print(f"user: {escape(user)}")
console.print("user:", user, markup=False)
console.print("[bogus]unknown tags vanish too")
```

```text
user: admin
user: [bold]admin[/bold]
user: [bold]admin[/bold]
unknown tags vanish too
```

Rich takes square brackets in data for tags: an unknown tag silently disappears, a known one changes the style. Data from users, files and the network is printed through `escape(...)` or with `markup=False`.

## Logging

```python
import logging

from rich.console import Console
from rich.logging import RichHandler

console = Console(width=50)
logging.basicConfig(level="INFO", format="%(message)s",
                    handlers=[RichHandler(console=console, show_time=False, show_path=False)])
log = logging.getLogger("app")
log.info("started on port %d", 8000)
log.warning("disk %s", "low")
```

```text
INFO     started on port 8000
WARNING  disk low
```

`RichHandler` outputs the level, the time and the path to the line of code (here the time and path are disabled for stable output). Logging in detail is in the logging setup recipe.

## Progress

```python
from rich.console import Console
from rich.progress import track

console = Console(width=50)
total = 0
for i in track(range(3), description="work", console=console):
    total += i
print("total", total)
```

```text
work -------------------------------- 100% 0:00:00
total 3
```

`track` wraps an iterable and draws a progress bar; in a terminal it is updated in place.

## A scenario: a deployment report

A deployment utility must show which services came up, highlight the problematic ones with colour and put a summary of failures into a panel. The notes contain square brackets (`[crashloop]`) — a typical source of errors: Rich takes them for tags.

```python
from rich.console import Console
from rich.markup import escape
from rich.panel import Panel
from rich.table import Table

console = Console(width=56)

services = [
    {"name": "api", "replicas": 3, "ready": 3, "note": "ok"},
    {"name": "worker", "replicas": 2, "ready": 0, "note": "[crashloop] image pull failed"},
    {"name": "cache", "replicas": 1, "ready": 1, "note": "ok"},
]

table = Table(title="Deploy report")
table.add_column("Service")
table.add_column("Ready", justify="right")
table.add_column("Note")
for s in services:
    healthy = s["ready"] == s["replicas"]
    status = "[green]" if healthy else "[red]"
    table.add_row(s["name"], f"{status}{s['ready']}/{s['replicas']}[/]", escape(s["note"]))
console.print(table)

failed = [s["name"] for s in services if s["ready"] < s["replicas"]]
if failed:
    console.print(Panel(f"Failed: {', '.join(failed)}", title="attention", expand=False))
console.print(f"note without escape: {services[1]['note']}")
```

Output (into a file, hence no colour; in a terminal the `0/2` lines are red and `3/3` green):

```text
                   Deploy report
┌─────────┬───────┬───────────────────────────────┐
│ Service │ Ready │ Note                          │
├─────────┼───────┼───────────────────────────────┤
│ api     │   3/3 │ ok                            │
│ worker  │   0/2 │ [crashloop] image pull failed │
│ cache   │   1/1 │ ok                            │
└─────────┴───────┴───────────────────────────────┘
┌── attention ───┐
│ Failed: worker │
└────────────────┘
note without escape:  image pull failed
```

### Walkthrough

- The colour is chosen by a condition (`ready == replicas`): the tags `[green]`/`[red]` are inserted into the f-string, and the closing `[/]` ends the last open style.
- The note `[crashloop] image pull failed` is printed fully in the table because it went through `escape(...)`: the brackets became ordinary text.
- The last line shows what happens without `escape`: Rich took the tag `[crashloop]` for a style, removed it silently, and only ` image pull failed` is left of the note. There is less data, and no error is shown.
- `Panel(..., expand=False)` frames the summary and fits the frame to the text size.
- `Console(width=56)` fixes the width; without it Rich takes the terminal width and the output depends on the window.

## Output for people and output for programs

Rich is meant for people. If the utility's output is read by another program (a `| grep` pipeline, a file, CI), colour and frames get in the way. So Rich itself detects whether a terminal is attached: when output goes to a file or a pipe, colour is switched off and frames are simplified. A useful rule: for a person — Rich in `stdout` for reports and in `stderr` (`Console(stderr=True)`) for messages; for a machine — a separate format (`--json`), output without markup through a plain `print` or `print_json`.

Width matters for tables. A narrow console does not cut off data but wraps it across lines inside cells; a check with `Console(width=30)` showed that `image pull failed for registry` splits into three lines inside the column. The table does not need to be computed by hand: Rich distributes the column widths itself.

For tests the console can be directed into a string: `Console(file=io.StringIO())` collects output without a terminal, and it is easy to compare with the expected. With `force_terminal=True` colour control sequences (`\x1b[31m…\x1b[0m`) get into such a buffer.

## Logging and progress: when they are needed

A table and a panel suit a final report, but a utility has two more modes of talking to a person: while it works and when something goes wrong. For the first, a progress indicator serves: a loop over hundreds of files without output looks hung, and `track(...)` shows the share done and the time left. The indicator is updated in place, so in a file or in CI it looks like an ordinary line, and that is normal.

For the second mode a log serves. `RichHandler` does not replace `logging` but only changes the presentation: the level is coloured and exceptions are printed with code highlighting. Messages are still created through `log.info("...", value)`, and they can be redirected to a file or a log server without changing the code. The rule of choice is simple: a report the user requested is output through `console.print`; diagnostics about the progress of work go through `logging`.

One more consideration is portability. Frames and colour depend on the terminal: old Windows consoles, CI terminals and code editors show them differently, and in a file they vanish. So program logic must not depend on decoration: information a person must see (an error, a result) must be expressed in words, and colour and a frame only underline it. That way the output stays clear even in the simplest terminal.

## When to use what

| Task | Tool | Why |
|---|---|---|
| a report or table in a terminal | Rich | frames, alignment, colour |
| an app with commands and options | [Typer](../typer/overview.en.md) + Rich | argument parsing and pretty output |
| an application log | `logging` + `RichHandler` | colour by level, tracebacks |
| structured logs for a server | [structlog](../structlog/overview.en.md) | machine-readable JSON, not colour |
| a long operation with a known number of steps | `track` / `Progress` | shows that the program is working |
| output for another program | plain `print`, JSON | no decoration |
| a full-screen interactive app | Textual | a separate library built on Rich |

Comparison: in C# the analogue is Spectre.Console ([material](../../../csharp/libraries/spectre-console/overview.en.md)): the same idea of markup, tables and progress indicators.

## Try it yourself

1. Print the scenario's table with `Console(width=30)`. What happens to the long note?
2. Direct the console into `io.StringIO` and print `[bold]hi[/bold]`. What lands in the buffer?
3. What does `console.print("[red]x[/blue]")` cause?
4. How to print a string with brackets without `escape`?

<details>
<summary>Answers</summary>

1. The text wraps inside the cell: `image pull / failed for / registry` — three lines, the table row got taller; the data is not lost.
2. `'hi\n'`: the buffer has no colour and no tags, because it is not a terminal.
3. `MarkupError`: `closing tag '[/blue]' at position 6 doesn't match any open tag`. Only an open tag can be closed, or `[/]` used.
4. Pass `markup=False`: `console.print(text, markup=False)`; or print through `print`.

</details>

## Common mistakes

- Printing user and file data without `escape(...)`: brackets in them silently change or remove text.
- Expecting colour in a file or CI: without a terminal colour is switched off.
- Parsing Rich output by another program instead of a separate machine format.
- Many separate `Console()` objects instead of one shared: each has its own width and settings.

## Summary

- `Console.print` outputs text with the markup `[style]…[/]`; tables, panels, trees and progress are renderable objects.
- Data with square brackets is printed through `escape(...)` or `markup=False`.
- Rich itself detects whether there is a terminal and switches colour off in a file and a pipe.
- `RichHandler` connects Rich to `logging`; `track` shows the progress of a loop.
- Machines need a separate format without decoration.

**Next:** the [advanced level](advanced.en.md) shows composite layouts, live updating and trees; Rich together with [Typer](../typer/overview.en.md) builds a full command-line application.

## Related materials

- [Advanced theory](advanced.en.md)
- [Typer](../typer/overview.en.md)
- Analogues: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)

## Sources

- [Rich: Introduction](https://rich.readthedocs.io/en/stable/introduction.html)
- [Rich: Console API](https://rich.readthedocs.io/en/stable/console.html)
- [Rich: Console Markup](https://rich.readthedocs.io/en/stable/markup.html)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
- [Rich: Logging Handler](https://rich.readthedocs.io/en/stable/logging.html)
- [Rich: Progress Display](https://rich.readthedocs.io/en/stable/progress.html)
