"""Solution: exercise 1, safe integer parsing.

Module: python/06-exceptions-and-context-managers (exercises)
Tests: uv run pytest -k safe_parse
"""

def safe_int(text: str, default: int | None = None) -> int | None:
    try:
        return int(text)
    except (ValueError, TypeError):
        return default


if __name__ == "__main__":
    print(safe_int("12"), safe_int("x"), safe_int("x", 0), safe_int(None))
