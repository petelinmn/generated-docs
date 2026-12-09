"""Example: closure counters and nonlocal.

Module: python/10-decorators-and-closures (basics)
Tests: uv run pytest -k closure
"""

def make_counter(start: int = 0):
    count = start

    def increment() -> int:
        nonlocal count                   # without nonlocal this would raise UnboundLocalError
        count += 1
        return count

    return increment


if __name__ == "__main__":
    a, b = make_counter(), make_counter(10)
    print(a(), a(), b())
