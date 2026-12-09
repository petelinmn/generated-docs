"""Example: comprehensions versus generator expressions.

Module: python/08-comprehensions-and-functional (basics)
Tests: uv run pytest -k comprehensions
"""

def squares_of_evens(numbers: list[int]) -> list[int]:
    return [n * n for n in numbers if n % 2 == 0]


def index_by_length(words: list[str]) -> dict[int, list[str]]:
    result: dict[int, list[str]] = {}
    for word in words:
        result.setdefault(len(word), []).append(word)
    return result


if __name__ == "__main__":
    print(squares_of_evens([1, 2, 3, 4]))
    print(index_by_length(["a", "bb", "cc", "d"]))
