"""Example: retry with a stop condition, and no real sleeping in tests.

Module: python/libraries/tenacity (basics)
Run: uv run python examples/ex01_retry.py
"""

from tenacity import retry, retry_if_exception_type, stop_after_attempt, wait_none


def flaky_reader(failures: int, wait=wait_none()):
    state = {"calls": 0}

    @retry(retry=retry_if_exception_type(OSError), stop=stop_after_attempt(3), wait=wait, reraise=True)
    def read() -> str:
        state["calls"] += 1
        if state["calls"] <= failures:
            raise OSError("temporary")
        return "data"

    return read, state


if __name__ == "__main__":
    read, state = flaky_reader(2)
    print(read(), state["calls"])
