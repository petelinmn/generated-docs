"""Solution: exercises 1 and 2, word frequencies and top by field.

Module: python/08-comprehensions-and-functional (exercises)
Tests: uv run pytest -k word_freq
"""

from collections import Counter
from operator import itemgetter


def word_frequencies(text: str) -> dict[str, int]:
    return dict(Counter(text.lower().split()))


def top_by(records: list[dict], field: str, count: int) -> list[dict]:
    return sorted(records, key=itemgetter(field), reverse=True)[:count]


if __name__ == "__main__":
    print(word_frequencies("a b a"))
    print(top_by([{"n": 1}, {"n": 5}, {"n": 3}], "n", 2))
