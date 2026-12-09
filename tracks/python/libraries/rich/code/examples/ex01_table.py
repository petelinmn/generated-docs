"""Example: render a table to a string (testable) with rich.

Module: python/libraries/rich (basics)
Run: uv run python examples/ex01_table.py
"""

from rich.console import Console
from rich.table import Table


def render_files(rows: list[tuple[str, int]]) -> str:
    table = Table(title="Files")
    table.add_column("name")
    table.add_column("size", justify="right")
    for name, size in rows:
        table.add_row(name, str(size))
    console = Console(width=40, record=True, force_terminal=False, color_system=None)
    console.print(table)
    return console.export_text()


if __name__ == "__main__":
    print(render_files([("a.txt", 10), ("b.txt", 2048)]))
