"""Example: generators are lazy and single-pass.

Module: python/07-iterators-and-generators (basics)
Tests: uv run pytest -k generators
"""

def countdown(n: int):
    while n > 0:
        yield n
        n -= 1


def first(iterable, count: int) -> list:
    result = []
    for item in iterable:
        if len(result) == count:
            break
        result.append(item)
    return result


if __name__ == "__main__":
    gen = countdown(3)
    print(list(gen), list(gen))         # the second pass is empty: a generator is exhausted once
