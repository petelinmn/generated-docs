---
title: "Rich"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

> Rich — библиотека красивого вывода в терминал: цвет и стили через разметку, таблицы, панели, деревья, прогресс-бары, подсветка кода и трейсбэков.

## Коротко

Вместо `print` используется `Console.print`: он понимает разметку `[bold red]…[/]`, переносит текст по ширине терминала и печатает готовые компоненты (renderables) — `Table`, `Panel`, `Tree`, `Syntax`, `Markdown`. Rich сам определяет, терминал ли это: при выводе в файл или пайп цвет отключается. Его используют Typer, pip и многие CLI.

## Ключевые идеи

- `Console` — точка вывода: ширина, цвет, тема, файл.
- Разметка `[style]текст[/]`; пользовательские данные экранируются `escape`.
- Renderables: `Table`, `Panel`, `Tree`, `Columns`, `Syntax`, `Markdown`; свои — через `__rich__`.
- `RichHandler` для logging, `track`/`Progress` для прогресса, `rich.traceback.install()` для трейсбэков.
- Для тестов — `Console(file=io.StringIO(), width=N)` или `capture()`.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Человекочитаемый вывод CLI: таблицы, цвет, прогресс | Rich |
| Полноэкранный интерфейс с виджетами | Textual (построен на Rich) |
| Машинно-читаемый вывод, логи для агрегатора | `print`/`json`, structlog |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Console.print` и разметка, таблицы, панели, красивый вывод данных, экранирование, логирование, `track` |
| [2. Продвинутая теория](advanced.ru.md) | `Text` и стили, темы, деревья и колонки, `Syntax`/`Markdown`, `Progress`, захват и экспорт вывода, протоколы `__rich__`, трейсбэки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Typer](../typer/overview.ru.md) — CLI, использует Rich для справки
- Рецепт: CLI-приложение
- Рецепт: настройка логирования
- Аналоги: [C#: Spectre.Console](../../../csharp/libraries/spectre-console/overview.ru.md)
- [structlog](../structlog/overview.ru.md) — структурное логирование
