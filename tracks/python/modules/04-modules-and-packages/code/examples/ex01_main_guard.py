"""Example: code that runs as a script and as an importable module.

Module: python/04-modules-and-packages (basics)
Tests: uv run pytest -k main_guard
"""

def greet(name: str) -> str:
    return f"Hello, {name}!"


def main() -> None:
    print(greet("world"))


# The guard keeps main() from running when another module imports this file.
if __name__ == "__main__":
    main()
