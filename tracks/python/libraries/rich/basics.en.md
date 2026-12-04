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
updated: 2026-12-04
---

# Rich: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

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
