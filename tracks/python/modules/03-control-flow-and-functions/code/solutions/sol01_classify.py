"""Solution: exercise 1, classify a number.

Module: python/03-control-flow-and-functions (exercises)
Tests: uv run pytest -k classify
"""


def classify(number: int) -> str:
    if number < 0:
        return "negative"
    if number == 0:
        return "zero"
    return "even" if number % 2 == 0 else "odd"


if __name__ == "__main__":
    print([classify(n) for n in (-5, 0, 4, 7)])
