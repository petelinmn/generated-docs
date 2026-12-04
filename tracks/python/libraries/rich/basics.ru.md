---
title: "Rich: базовая теория"
lang: ru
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

# Rich: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, Rich 15.0 с выводом в файл на Windows: поэтому цвета нет, а рамки простые (`┌─┐`) — см. [подвох с рамками](expert.ru.md#рамки-на-windows). В терминале вы увидите цвет и, например, жирную рамку заголовка таблицы.

## Установка

```console
uv add rich
```

## Console и разметка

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

- `Console(width=40)` — ширина задана явно, чтобы вывод был одинаковым; без неё Rich берёт ширину терминала.
- Разметка: `[bold red]…[/]` — открыть стиль и закрыть последний; `[i]…[/i]` — закрыть по имени. Стили: `bold`, `italic` (`i`), `underline`, цвета (`red`, `#ff8800`, `rgb(…)`), фон — `on white`.
- `Table`: `add_column` (выравнивание `justify`), `add_row`; в ячейках тоже работает разметка.

## Панели и разделители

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

`rule` рисует разделитель с заголовком, `Panel` обводит содержимое рамкой (`expand=False` — по размеру текста). `print` принимает `sep`, `end`, `justify`, `style` — как встроенный `print`, но с оформлением.

## Красивый вывод данных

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

Словари, списки и другие объекты выводятся с переносами и (в терминале) подсветкой. `print_json` форматирует строку JSON.

## Экранирование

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

Квадратные скобки в данных Rich принимает за теги: неизвестный тег молча исчезает, известный — меняет стиль. Данные от пользователя, из файлов и сети выводят через `escape(...)` или с `markup=False`.

## Логирование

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

`RichHandler` выводит уровень, время и путь к строке кода (здесь время и путь отключены ради стабильного вывода). Подробно о логировании — в рецепте настройки логирования.

## Прогресс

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

`track` оборачивает итерируемый объект и рисует полосу прогресса; в терминале она обновляется на месте.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Typer](../typer/overview.ru.md)
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)

## Источники

- [Rich: Introduction](https://rich.readthedocs.io/en/stable/introduction.html)
- [Rich: Console API](https://rich.readthedocs.io/en/stable/console.html)
- [Rich: Console Markup](https://rich.readthedocs.io/en/stable/markup.html)
- [Rich: Tables](https://rich.readthedocs.io/en/stable/tables.html)
- [Rich: Logging Handler](https://rich.readthedocs.io/en/stable/logging.html)
- [Rich: Progress Display](https://rich.readthedocs.io/en/stable/progress.html)
