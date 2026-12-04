---
title: "Exercises: Rich"
lang: en
track: python
kind: library
doc: exercises
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Exercises: Rich

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 A file report

**Task:** a function `report(files: dict[str, int], console)` prints a "File | Size" table by descending size, the size right-aligned, and under the table a line `total: N bytes`. Check it through `Console(file=io.StringIO(), width=40)`.

**Expected result:** A table with `b.bin` first and `total: 1300 bytes`.

<details><summary>Hint</summary>

`sorted(files.items(), key=lambda kv: kv[1], reverse=True)`, `justify="right"`.

</details>

<details><summary>Solution</summary>

```python
import io

from rich.console import Console
from rich.table import Table


def report(files: dict[str, int], console: Console) -> None:
    table = Table()
    table.add_column("File")
    table.add_column("Size", justify="right")
    for name, size in sorted(files.items(), key=lambda kv: kv[1], reverse=True):
        table.add_row(name, str(size))
    console.print(table)
    console.print(f"total: {sum(files.values())} bytes")


console = Console(file=io.StringIO(), width=40)
report({"a.txt": 100, "b.bin": 1000, "c.md": 200}, console)
print(console.file.getvalue(), end="")
```

```text
┌───────┬──────┐
│ File  │ Size │
├───────┼──────┤
│ b.bin │ 1000 │
│ c.md  │  200 │
│ a.txt │  100 │
└───────┴──────┘
total: 1300 bytes
```

</details>

## 2. 🟡 An order status

**Task:** an `Order(id, status)` class with `__rich__`: `#ID` in bold and the status in a theme color (`ok` → green for `paid`, `bad` → red for the rest). Check with `capture()` and `export_text` — the text `#7 paid`.

**Expected result:** `'#7 paid\n'` and `True` (the ANSI contains the green code).

<details><summary>Hint</summary>

Theme styles by name in markup; to check the color — `force_terminal=True`, `color_system="standard"`.

</details>

<details><summary>Solution</summary>

```python
import io

from rich.console import Console
from rich.theme import Theme

THEME = Theme({"ok": "green", "bad": "red"})


class Order:
    def __init__(self, id: int, status: str) -> None:
        self.id, self.status = id, status

    def __rich__(self) -> str:
        style = "ok" if self.status == "paid" else "bad"
        return f"[bold]#{self.id}[/] [{style}]{self.status}[/]"


plain = Console(width=30, theme=THEME)
with plain.capture() as cap:
    plain.print(Order(7, "paid"))
print(repr(cap.get()))

ansi = Console(file=io.StringIO(), force_terminal=True, color_system="standard", width=30, theme=THEME)
ansi.print(Order(7, "paid"))
print("\x1b[32m" in ansi.file.getvalue())
```

```text
'#7 paid\n'
True
```

</details>

## 3. 🔴 Your own renderable

**Task:** a `Meter(value, total)` class with `__rich_console__`: draws a bar of `#` and `.` across the whole available width minus 7 characters for the percentage `  50%`. Check at widths 20 and 30.

**Expected result:** The line length equals the width; half the bar is `#`.

<details><summary>Hint</summary>

`options.max_width`; `f"{pct:>5.0%}"`.

</details>

<details><summary>Solution</summary>

```python
from rich.console import Console, ConsoleOptions, RenderResult
from rich.text import Text


class Meter:
    def __init__(self, value: int, total: int) -> None:
        self.value, self.total = value, total

    def __rich_console__(self, console: Console, options: ConsoleOptions) -> RenderResult:
        bar_width = options.max_width - 7
        pct = self.value / self.total
        filled = round(bar_width * pct)
        yield Text("#" * filled + "." * (bar_width - filled) + f"  {pct:>5.0%}")


for width in (20, 30):
    console = Console(width=width)
    with console.capture() as cap:
        console.print(Meter(5, 10))
    line = cap.get().rstrip("\n")
    print(line, len(line))
```

```text
######.......    50% 20
############...........    50% 30
```

</details>
