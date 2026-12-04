---
title: "Rich: продвинутая теория"
lang: ru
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

# Rich: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md). Примеры запускались на Python 3.15.2, Rich 15.0 с выводом в файл на Windows: поэтому цвета нет, а рамки простые (`┌─┐`) — см. [подвох с рамками](expert.ru.md#рамки-на-windows). В терминале вы увидите цвет и, например, жирную рамку заголовка таблицы.

## Text и стили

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

`Text` — строка со списком диапазонов стилей (`Span`). Разметка — лишь способ построить `Text`; программно стили добавляют `stylize`, `append`, `highlight_words`, `highlight_regex`.

## Темы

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

`Theme` даёт стилям имена: в коде пишут `[warn]`, а цвет меняют в одном месте. Именованный стиль можно передать и параметром `style=`.

## Деревья, колонки, группы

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

`Tree` — иерархия (файлы, зависимости), `Columns` раскладывает элементы по ширине, `Group` объединяет несколько renderables в один — например, внутри `Panel`.

## Код и Markdown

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

`Syntax` подсвечивает код (через Pygments, тема `theme=`), `Markdown` рендерит заголовки, списки, код и таблицы.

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

`Progress` управляет несколькими задачами: колонки (`TextColumn`, `BarColumn`, `TimeRemainingColumn`, `DownloadColumn`…) задают вид, `add_task`/`advance`/`update` — состояние. `transient=True` убирает полосы после завершения. Для неизвестного объёма — `total=None`. Похожие живые элементы: `console.status("…")` (спиннер) и `Live` (обновляемый renderable).

## Захват и экспорт вывода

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

- `capture()` перехватывает вывод в строку.
- `Console(file=…)` пишет в файл; вне терминала цвета нет.
- `force_terminal=True` и `color_system` включают ANSI-коды принудительно.
- `record=True` запоминает вывод для `export_text`/`export_html`/`export_svg`.

Это основа тестов для кода, который печатает через Rich.

## Свои объекты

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

`__rich__` возвращает разметку или готовый renderable. `__rich_console__` получает `ConsoleOptions` (в том числе доступную ширину) и выдаёт части — так написаны все встроенные компоненты.

## Трейсбэки и inspect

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

`inspect` показывает атрибуты и (с `methods=True`) методы объекта с их документацией; `value=False` скрывает `repr` объекта.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- Рецепт: CLI-приложение

## Источники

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
