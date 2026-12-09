"""Solution: exercises 3 and 4, validators as data and pipeline composition.

Module: python/08-comprehensions-and-functional (exercises)
Tests: uv run pytest -k pipeline
"""

from functools import reduce

VALIDATORS = {
    "non_empty": lambda s: bool(s),
    "is_digit": str.isdigit,
    "short": lambda s: len(s) <= 5,
}


def failed_checks(value: str, rules: list[str]) -> list[str]:
    return [name for name in rules if not VALIDATORS[name](value)]


def compose(*functions):
    """compose(f, g, h)(x) == h(g(f(x))): left to right, like a pipeline."""
    return lambda value: reduce(lambda acc, fn: fn(acc), functions, value)


if __name__ == "__main__":
    print(failed_checks("abc", ["non_empty", "is_digit"]))
    print(compose(str.strip, str.upper, len)("  hi "))
