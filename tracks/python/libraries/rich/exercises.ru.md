---
title: "Упражнения: Rich"
lang: ru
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

# Упражнения: Rich

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Отчёт о файлах

**Задача:** функция `report(files: dict[str, int], console)` печатает таблицу «Файл | Размер» по убыванию размера, размер выровнен вправо, а под таблицей — строку `total: N bytes`. Проверьте через `Console(file=io.StringIO(), width=40)`.

**Ожидаемый результат:** Таблица с `b.bin` первой и `total: 1300 bytes`.

<details><summary>Подсказка</summary>

`sorted(files.items(), key=lambda kv: kv[1], reverse=True)`, `justify="right"`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Статус заказа

**Задача:** класс `Order(id, status)` с `__rich__`: `#ID` жирным и статус цветом из темы (`ok` → зелёный для `paid`, `bad` → красный для остального). Проверьте `capture()` и `export_text` — текст `#7 paid`.

**Ожидаемый результат:** `'#7 paid\n'` и `True` (в ANSI есть код зелёного).

<details><summary>Подсказка</summary>

Стили темы — по имени в разметке; для проверки цвета — `force_terminal=True`, `color_system="standard"`.

</details>

<details><summary>Решение</summary>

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

## 3. 🔴 Свой renderable

**Задача:** класс `Meter(value, total)` с `__rich_console__`: рисует полосу из `#` и `.` на всю доступную ширину минус 7 символов под процент `  50%`. Проверьте на ширинах 20 и 30.

**Ожидаемый результат:** Длина строки равна ширине; половина полосы — `#`.

<details><summary>Подсказка</summary>

`options.max_width`; `f"{pct:>5.0%}"`.

</details>

<details><summary>Решение</summary>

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
