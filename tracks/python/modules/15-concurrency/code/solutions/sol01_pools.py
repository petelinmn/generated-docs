"""Solution: exercises 1, 3 and 4, thread pool, process pool and a worker pool with stop.

Module: python/15-concurrency (exercises)
Tests: uv run pytest -k pools
"""

import queue
import threading
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor


def check_all(values: list[int], predicate) -> list[bool]:
    with ThreadPoolExecutor(max_workers=4) as pool:
        return list(pool.map(predicate, values))


def cube(n: int) -> int:
    return n ** 3


def cubes_in_processes(values: list[int]) -> list[int]:
    with ProcessPoolExecutor(max_workers=2) as pool:
        return list(pool.map(cube, values))


class WorkerPool:
    def __init__(self, size: int, handler) -> None:
        self._jobs: queue.Queue = queue.Queue()
        self._handler = handler
        self.results: list = []
        self._lock = threading.Lock()
        self._threads = [threading.Thread(target=self._run) for _ in range(size)]
        for t in self._threads:
            t.start()

    def _run(self) -> None:
        while True:
            job = self._jobs.get()
            if job is None:             # stop signal
                return
            value = self._handler(job)
            with self._lock:
                self.results.append(value)

    def submit(self, job) -> None:
        self._jobs.put(job)

    def stop(self) -> list:
        for _ in self._threads:
            self._jobs.put(None)
        for t in self._threads:
            t.join()
        return sorted(self.results)


if __name__ == "__main__":
    print(check_all([1, 2, 3], lambda n: n % 2 == 0))
    print(cubes_in_processes([1, 2, 3]))
