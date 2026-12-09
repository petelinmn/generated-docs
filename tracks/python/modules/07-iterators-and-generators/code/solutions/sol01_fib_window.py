"""Solution: exercises 1 and 2, Fibonacci generator and sliding window.

Module: python/07-iterators-and-generators (exercises)
Tests: uv run pytest -k fib_window
"""

from collections import deque
from itertools import islice


def fib():
    a, b = 0, 1
    while True:
        yield a
        a, b = b, a + b


def window(iterable, size: int):
    buf: deque = deque(maxlen=size)
    for item in iterable:
        buf.append(item)
        if len(buf) == size:
            yield tuple(buf)


if __name__ == "__main__":
    print(list(islice(fib(), 8)))
    print(list(window(range(5), 3)))
