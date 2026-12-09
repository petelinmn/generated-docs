"""Example: a lost-update race and its lock-based fix.

Module: python/15-concurrency (advanced)
Tests: uv run pytest -k counter
"""

import threading


class SafeCounter:
    def __init__(self) -> None:
        self.value = 0
        self._lock = threading.Lock()

    def increment(self) -> None:
        with self._lock:                # read-modify-write must be atomic
            self.value += 1


def run_threads(counter, threads: int, per_thread: int) -> int:
    def work() -> None:
        for _ in range(per_thread):
            counter.increment()

    workers = [threading.Thread(target=work) for _ in range(threads)]
    for w in workers:
        w.start()
    for w in workers:
        w.join()
    return counter.value


if __name__ == "__main__":
    print(run_threads(SafeCounter(), 4, 10_000))
