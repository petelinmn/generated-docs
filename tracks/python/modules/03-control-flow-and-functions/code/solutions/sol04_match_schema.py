"""Solution: exercise 4, structural pattern matching on event dictionaries.

Module: python/03-control-flow-and-functions (exercises)
Tests: uv run pytest -k match_schema
"""


def describe(event: object) -> str:
    match event:
        case {"type": "click", "x": int(x), "y": int(y)}:
            return f"click at {x},{y}"
        case {"type": "key", "key": str(key)}:
            return f"key {key}"
        case {"type": str(kind)}:
            return f"unknown event {kind}"
        case _:
            return "not an event"


if __name__ == "__main__":
    for event in ({"type": "click", "x": 1, "y": 2}, {"type": "key", "key": "a"}, {"type": "scroll"}, 5):
        print(describe(event))
