"""Example: closures capture variables, not values.

Module: python/03-control-flow-and-functions (advanced)
Tests: uv run pytest -k late_binding
"""


def late_binding() -> list[int]:
    functions = [lambda: i for i in range(3)]
    return [f() for f in functions]     # every lambda reads the same variable i, now 2


def early_binding() -> list[int]:
    functions = [lambda i=i: i for i in range(3)]   # the default argument freezes the value
    return [f() for f in functions]


if __name__ == "__main__":
    print(late_binding(), early_binding())
