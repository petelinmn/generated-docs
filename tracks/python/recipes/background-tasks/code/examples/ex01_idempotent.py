"""Example: idempotent processing of queued jobs (a retried payment is charged once).

Module: python/recipes/background-tasks (minimal)
Tests: uv run pytest -k idempotent
"""

import queue
import threading


class PaymentProcessor:
    def __init__(self) -> None:
        self.charged: dict[str, int] = {}
        self._lock = threading.Lock()

    def charge(self, payment_id: str, amount: int) -> bool:
        """Return True if charged now, False if this payment id was already processed."""
        with self._lock:
            if payment_id in self.charged:
                return False
            self.charged[payment_id] = amount
            return True


def run_workers(jobs: list[tuple[str, int]], processor: PaymentProcessor, workers: int = 3) -> None:
    q: queue.Queue = queue.Queue()
    for job in jobs:
        q.put(job)

    def work() -> None:
        while True:
            try:
                payment_id, amount = q.get_nowait()
            except queue.Empty:
                return
            processor.charge(payment_id, amount)

    threads = [threading.Thread(target=work) for _ in range(workers)]
    for t in threads:
        t.start()
    for t in threads:
        t.join()


if __name__ == "__main__":
    p = PaymentProcessor()
    run_workers([("a", 5), ("a", 5), ("b", 7)], p)
    print(p.charged)
