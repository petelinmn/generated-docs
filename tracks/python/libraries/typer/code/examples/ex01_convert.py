"""Example: a temperature converter CLI with typer.

Module: python/libraries/typer (basics)
Run: uv run python examples/ex01_convert.py
"""

import typer

app = typer.Typer()


@app.command()
def convert(value: float, to: str = typer.Option("f", help="target unit: f or c")) -> None:
    if to == "f":
        typer.echo(f"{value * 9 / 5 + 32:.1f}")
    elif to == "c":
        typer.echo(f"{(value - 32) * 5 / 9:.1f}")
    else:
        typer.echo("unknown unit", err=True)
        raise typer.Exit(code=2)


if __name__ == "__main__":
    app()
