---
title: "Rich: expert"
lang: en
track: python
kind: library
doc: expert
slug: rich
part: 2
tags: [rich,cli,terminal-output,logging]
versions: "Rich 15.0, Python 3.15"
status: draft
updated: 2026-12-04
---

# Rich: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, Rich 15.0.

## Reference

| `Console` parameter | Purpose |
|---|---|
| `width`, `height` | size; by default — the terminal's or `COLUMNS`/`LINES`, otherwise 80×25 |
| `file`, `stderr` | where to write |
| `force_terminal`, `force_interactive` | override terminal detection |
| `color_system` | `None`, `"auto"`, `"standard"`, `"256"`, `"truecolor"`, `"windows"` |
| `no_color` | no color (by default from `NO_COLOR`) |
| `theme`, `style`, `highlight`, `markup`, `emoji` | default formatting |
| `record` | keep the output for `export_*` |
| `soft_wrap` | do not wrap lines |
| `legacy_windows`, `safe_box` | the old Windows console and safe borders |

| Method | Purpose |
|---|---|
| `print`, `log` | output; `log` adds the time and the call site |
| `rule`, `print_json`, `out` | a separator, JSON, output without processing |
| `capture()`, `pager()`, `status()`, `screen()` | capture, a pager, a spinner, the alternate screen |
| `export_text/html/svg`, `save_*` | export what was recorded |
| `input` | input with markup in the prompt; `rich.prompt.Prompt`/`Confirm` — with validation |

| Markup | Meaning |
|---|---|
| `[bold red on white]…[/]` | a style and closing the last one |
| `[b]…[/b]` | closing by name |
| `[link=https://…]…[/link]` | a link (in terminals that support it) |
| `:smile:` | an emoji by code |
| `\\[` | a literal bracket |

| `Table.add_column` | Purpose |
|---|---|
| `justify`, `vertical` | alignment |
| `no_wrap`, `overflow` (`fold`, `crop`, `ellipsis`) | behavior of long text |
| `width`, `min_width`, `max_width`, `ratio` | sizes |
| `style`, `header_style` | formatting |

## Internals

Everything that can be printed is a renderable: a string (turned into `Text` through markup), an object with `__rich__` or `__rich_console__`. The console calls `__rich_console__(console, options)`, where `ConsoleOptions` carries the width and the wrapping mode; the component yields other renderables or `Segment`s — a piece of text with a style. A table first measures its columns (`__rich_measure__`: minimum and maximum width), distributes the width and renders the cells. Finally the console turns the segments' styles into ANSI sequences for its `color_system` or writes plain text.

### How Rich detects the terminal

```python
from rich.console import Console

for env in ({}, {"FORCE_COLOR": "1"}, {"FORCE_COLOR": "1", "NO_COLOR": "1"}, {"TTY_COMPATIBLE": "0", "FORCE_COLOR": "1"}):
    c = Console(_environ=env)
    print(env, c.is_terminal, c.no_color)
```

```text
{} False False
{'FORCE_COLOR': '1'} True False
{'FORCE_COLOR': '1', 'NO_COLOR': '1'} True True
{'TTY_COMPATIBLE': '0', 'FORCE_COLOR': '1'} False False
```

The order for `is_terminal`: `TTY_COMPATIBLE` (`0`/`1`), then `FORCE_COLOR` (any non-empty value — yes), then the file's `isatty()`. `NO_COLOR` removes color but does not make the console a "non-terminal". Width: an explicit `width`, otherwise the terminal size, the `COLUMNS` variable and 80 by default; on the old Windows console — one less.

## Gotchas

### Markup in data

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

There is no error — the text just disappears or changes style. This applies to file names, exception messages, user input.

### Unpaired tags

```python
from rich.console import Console
from rich.markup import MarkupError

console = Console(width=40)
console.print("[b]unclosed is fine")
try:
    console.print("[/b] stray closing tag")
except MarkupError as e:
    print("MarkupError:", e)
```

```text
unclosed is fine
MarkupError: closing tag '[/b]' at position 0 doesn't match any open tag
```

An unclosed tag is allowed, an extra closing one is a `MarkupError` at output time, that is, the program crashes because of a message string.

### Wrapping long lines

```python
from rich.console import Console
from rich.table import Table

console = Console(width=30)
console.print("x" * 40)
console.print("x" * 40, soft_wrap=True)
table = Table(width=30)
table.add_column("Name", no_wrap=True, overflow="ellipsis", max_width=8)
table.add_column("Note")
table.add_row("very-long-service-name", "a b c d e f g h i j k l m n")
console.print(table)
```

```text
xxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
xxxxxxxxxx
xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
┌──────────┬─────────────────┐
│ Name     │ Note            │
├──────────┼─────────────────┤
│ very-lo… │ a b c d e f g h │
│          │ i j k l m n     │
└──────────┴─────────────────┘
```

Rich wraps to the console width; `soft_wrap=True` leaves wrapping to the terminal (useful for paths and URLs that people copy). In tables `no_wrap`/`overflow` control long values.

### Borders on Windows

```python
from rich.console import Console
from rich.table import Table

table = Table()
table.add_column("A")
table.add_row("1")
for legacy in (True, False):
    console = Console(width=20, legacy_windows=legacy)
    print("legacy_windows =", legacy, "safe_box =", console.safe_box)
    console.print(table)
```

```text
legacy_windows = True safe_box = True
┌───┐
│ A │
├───┤
│ 1 │
└───┘
legacy_windows = False safe_box = True
┏━━━┓
┃ A ┃
┡━━━┩
│ 1 │
└───┘
```

If Rich considers the console the old Windows console (`legacy_windows`) — including when output goes to a file or a pipe on Windows — borders are replaced with compatible ones (the `safe_box` parameter, `True` by default, only takes effect together with `legacy_windows`). That is why the output of the same code may differ in characters between Windows and Linux.

### More

- The time in `console.log` and `RichHandler` makes the output nondeterministic: in tests turn off `show_time`/`log_time` and `show_path`/`log_path`.
- Progress bars and `status` do not animate in CI without a terminal; for CI logs turn them off or use `transient=True`.
- One `Console` per application: several consoles writing to one stream during `Live` break the redraw.

## Trade-offs and alternatives

- **print + f-strings**: zero dependencies, predictable text.
- **colorama/termcolor**: color only.
- **Textual**: full-screen TUI applications based on Rich.
- **tqdm**: progress only, very light.
- **Rich**: all output formatting in one library at the cost of a dependency (and Pygments for highlighting).

## Interview questions

<details><summary>1. What is Rich?</summary>

A library for formatted terminal output: style markup, tables, panels, trees, progress bars, code highlighting, tracebacks, logging. It detects the terminal's capabilities itself.

→ [basics](basics.en.md#console-and-markup)

</details>

<details><summary>2. How does `console.print` differ from `print`?</summary>

It parses `[bold]…[/]` markup, highlights data, wraps to the width, can print renderable objects (tables, panels) and turns color off outside a terminal.

→ [basics](basics.en.md#console-and-markup)

</details>

<details><summary>3. Why does part of a string with user data disappear?</summary>

Text in square brackets was taken as a markup tag: unknown tags are silently removed. Use `escape(value)` or `markup=False`.

→ [basics](basics.en.md#escaping)

</details>

<details><summary>4. How do you test Rich output?</summary>

`Console(file=io.StringIO(), width=N)` or `console.capture()`; without a terminal there is no color, and the width is fixed — the output is deterministic.

→ [advanced](advanced.en.md#capturing-and-exporting-output)

</details>

<details><summary>5. How do you make your own object printable by Rich?</summary>

`__rich__` returns a markup string or a renderable; `__rich_console__(console, options)` yields parts and knows the available width.

→ [advanced](advanced.en.md#your-own-objects)

</details>

<details><summary>6. How does Rich decide whether to output color?</summary>

`is_terminal` (`isatty`, overridden by `FORCE_COLOR`, `TTY_COMPATIBLE`) and `NO_COLOR`; without a terminal there are no escape sequences.

→ [expert](expert.en.md#how-rich-detects-the-terminal)

</details>

<details><summary>7. How does rendering work?</summary>

Each renderable is turned into a sequence of `Segment`s (text + style) according to `ConsoleOptions` (width, wrapping); the console joins the segments and encodes the styles as ANSI.

→ [expert](expert.en.md#internals)

</details>

<details><summary>8. How do you show progress for several tasks?</summary>

`Progress` as a context manager, `add_task`, `advance`/`update`; for a single collection `track` is enough.

→ [advanced](advanced.en.md#progress)

</details>

<details><summary>9. How do you hook Rich into logging?</summary>

A `RichHandler` in the `handlers` of `logging.basicConfig` with `format="%(message)s"` — Rich outputs the level and time itself.

→ [basics](basics.en.md#logging)

</details>

<details><summary>10. When is Rich not needed?</summary>

Machine-readable output (JSON, CSV), minimal dependencies, logs for an aggregator — there you need plain text or structured logs.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Typer](../typer/overview.en.md)
- Analogues: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.en.md)

## Sources

- [Rich: Console API (environment variables)](https://rich.readthedocs.io/en/stable/console.html)
- [Rich: Console Protocol](https://rich.readthedocs.io/en/stable/protocol.html)
- [Rich: Console Markup (escaping)](https://rich.readthedocs.io/en/stable/markup.html)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
- [Rich: rich.console reference](https://rich.readthedocs.io/en/stable/reference/console.html)
- [NO_COLOR](https://no-color.org/)
