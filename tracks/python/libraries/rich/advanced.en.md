---
title: "Rich: advanced"
lang: en
track: python
kind: library
doc: advanced
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Rich: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The examples were run on Python 3.15.2, Rich 15.0 with output redirected to a file on Windows: so there is no color and the borders are simple (`┌─┐`) — see the [borders gotcha](expert.en.md#borders-on-windows). In a terminal you will see color and, for example, a heavy table header border.

## Text and styles

```python
from rich.console import Console
from rich.text import Text

console = Console(width=40)
text = Text("hello world")
text.stylize("bold", 0, 5)
text.append("!", style="red")
print(text.plain, text.spans)
print(Text.from_markup("[b]x[/b] y").spans)
console.print(text)
```

```text
hello world! [Span(0, 5, 'bold'), Span(11, 12, 'red')]
[Span(0, 1, 'bold')]
hello world!
```

`Text` is a string with a list of style ranges (`Span`). Markup is only one way to build a `Text`; programmatically styles are added with `stylize`, `append`, `highlight_words`, `highlight_regex`.

## Themes

```python
from rich.console import Console
from rich.theme import Theme

console = Console(width=40, theme=Theme({"warn": "yellow", "danger": "bold red"}))
console.print("[warn]careful[/warn], [danger]boom[/]")
console.print("plain", style="danger")
```

```text
careful, boom
plain
```

A `Theme` gives styles names: the code says `[warn]`, and the color is changed in one place. A named style can also be passed as the `style=` parameter.

## Trees, columns, groups

```python
from rich.columns import Columns
from rich.console import Console, Group
from rich.panel import Panel
from rich.tree import Tree

console = Console(width=40)
tree = Tree("project")
src = tree.add("src")
src.add("app.py")
tree.add("README.md")
console.print(tree)
console.print(Columns(["alpha", "beta", "gamma", "delta"]))
console.print(Panel(Group("first line", "second line"), title="group"))
```

```text
project
├── src
│   └── app.py
└── README.md
alpha beta gamma delta
┌─────────────── group ────────────────┐
│ first line                           │
│ second line                          │
└──────────────────────────────────────┘
```

`Tree` is a hierarchy (files, dependencies), `Columns` lays items out across the width, `Group` combines several renderables into one — for example, inside a `Panel`.

## Code and Markdown

```python
from rich.console import Console
from rich.markdown import Markdown
from rich.syntax import Syntax

console = Console(width=40)
console.print(Syntax("def f(x):\n    return x * 2", "python", line_numbers=True))
console.print(Markdown("# Title\n\n- one\n- **two**"))
```

```text
  1 def f(x):
  2     return x * 2
                 Title

 • one
 • two
```

`Syntax` highlights code (through Pygments, the `theme=` theme), `Markdown` renders headings, lists, code and tables.

## Progress

```python
from rich.console import Console
from rich.progress import BarColumn, Progress, TextColumn

console = Console(width=50)
with Progress(TextColumn("{task.description}"), BarColumn(), console=console) as progress:
    download = progress.add_task("download", total=3)
    unpack = progress.add_task("unpack", total=2)
    for _ in range(3):
        progress.advance(download)
    progress.update(unpack, completed=2)
    print(progress.finished, [t.percentage for t in progress.tasks])
```

```text
True [100.0, 100.0]
download ----------------------------------------
unpack   ----------------------------------------
```

`Progress` manages several tasks: columns (`TextColumn`, `BarColumn`, `TimeRemainingColumn`, `DownloadColumn`…) define the look, `add_task`/`advance`/`update` the state. `transient=True` removes the bars when finished. For an unknown amount — `total=None`. Similar live elements: `console.status("…")` (a spinner) and `Live` (an updating renderable).

## Capturing and exporting output

```python
import io

from rich.console import Console

console = Console(width=30)
with console.capture() as capture:
    console.print("[b]hello[/b]")
print(repr(capture.get()))

file_console = Console(file=io.StringIO(), width=30)
file_console.print("[red]x[/] in a file")
print(repr(file_console.file.getvalue()))

ansi = Console(file=io.StringIO(), force_terminal=True, color_system="standard", width=30)
ansi.print("[red]x[/]")
print(repr(ansi.file.getvalue()))

recorder = Console(record=True, file=io.StringIO(), width=30)
recorder.print("[green]saved[/]")
print(repr(recorder.export_text()), "<pre" in recorder.export_html())
```

```text
'hello\n'
'x in a file\n'
'\x1b[31mx\x1b[0m\n'
'saved\n' True
```

- `capture()` captures output into a string.
- `Console(file=…)` writes to a file; outside a terminal there is no color.
- `force_terminal=True` and `color_system` force ANSI codes on.
- `record=True` keeps the output for `export_text`/`export_html`/`export_svg`.

This is the basis for testing code that prints through Rich.

## Your own objects

```python
from rich.console import Console, ConsoleOptions, RenderResult
from rich.text import Text


class Point:
    def __init__(self, x: int, y: int) -> None:
        self.x, self.y = x, y

    def __rich__(self) -> str:
        return f"[bold]Point[/]({self.x}, {self.y})"


class Bar:
    def __rich_console__(self, console: Console, options: ConsoleOptions) -> RenderResult:
        yield f"width={options.max_width}"
        yield Text("#" * (options.max_width // 4))


console = Console(width=40)
console.print(Point(1, 2))
console.print(Bar())
```

```text
Point(1, 2)
width=40
##########
```

`__rich__` returns markup or a ready renderable. `__rich_console__` receives `ConsoleOptions` (including the available width) and yields parts — all the built-in components are written this way.

## Tracebacks and inspect

```python
from rich.traceback import install

install(show_locals=True)  # uncaught exceptions are printed by Rich, with local variables
```

```python
from rich import inspect
from rich.console import Console


class Config:
    """Service settings."""

    def __init__(self) -> None:
        self.port = 8000

    def reload(self) -> None:
        """Reload from disk."""


inspect(Config(), methods=True, value=False, console=Console(width=50))
```

```text
┌────────── <class '__main__.Config'> ───────────┐
│ Service settings.                              │
│                                                │
│   port = 8000                                  │
│ reload = def reload() -> None: Reload from     │
│          disk.                                 │
└────────────────────────────────────────────────┘
```

`inspect` shows an object's attributes and (with `methods=True`) methods with their documentation; `value=False` hides the object's `repr`.

## Related materials

- [Basics](basics.en.md) · [Expert theory](expert.en.md)
- Recipe: a CLI application

## Sources

- [Rich: Text](https://rich.readthedocs.io/en/stable/text.html)
- [Rich: Styles and Themes](https://rich.readthedocs.io/en/stable/style.html)
- [Rich: Tree](https://rich.readthedocs.io/en/stable/tree.html)
- [Rich: Columns](https://rich.readthedocs.io/en/stable/columns.html)
- [Rich: Group](https://rich.readthedocs.io/en/stable/group.html)
- [Rich: Syntax](https://rich.readthedocs.io/en/stable/syntax.html)
- [Rich: Progress Display](https://rich.readthedocs.io/en/stable/progress.html)
- [Rich: Live Display](https://rich.readthedocs.io/en/stable/live.html)
- [Rich: Console Protocol](https://rich.readthedocs.io/en/stable/protocol.html)
- [Rich: Traceback](https://rich.readthedocs.io/en/stable/traceback.html)
