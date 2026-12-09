"""Solution: exercise 2, sum numbers with *args.

Module: python/03-control-flow-and-functions (exercises)
Tests: uv run pytest -k total
"""


def total(*numbers: float) -> float:
    result = 0
    for number in numbers:
        result += number
    return result


if __name__ == "__main__":
    print(total(1, 2, 3), total())
