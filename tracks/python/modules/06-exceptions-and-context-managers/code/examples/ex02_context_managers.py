"""Example: a context manager written two ways.

Module: python/06-exceptions-and-context-managers (basics)
Tests: uv run pytest -k context_managers
"""

from contextlib import contextmanager


class Recorder:
    def __init__(self, events: list[str]) -> None:
        self.events = events

    def __enter__(self) -> "Recorder":
        self.events.append("enter")
        return self

    def __exit__(self, exc_type, exc, tb) -> bool:
        self.events.append(f"exit:{exc_type.__name__ if exc_type else None}")
        return False                    # do not swallow the exception


@contextmanager
def recorder(events: list[str]):
    events.append("enter")
    try:
        yield
    finally:
        events.append("exit")


if __name__ == "__main__":
    log: list[str] = []
    with Recorder(log):
        pass
    print(log)
