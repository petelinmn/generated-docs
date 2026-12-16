import threading
import time
from collections.abc import Callable


class RateLimiter:
    def __init__(self, limit: int, window: float, clock: Callable[[], float] = time.monotonic):
        self.limit = limit
        self.window = window
        self.clock = clock
        self.calls: dict[str, list[float]] = {}
        self.lock = threading.Lock()

    def allow(self, user: str) -> bool:
        with self.lock:
            now = self.clock()
            calls = self.calls.setdefault(user, [])
            calls[:] = [t for t in calls if now - t < self.window]
            if len(calls) >= self.limit:
                return False
            calls.append(now)
            return True

    def cleanup(self) -> None:
        with self.lock:
            now = self.clock()
            for user, calls in list(self.calls.items()):
                if not calls or now - calls[-1] >= self.window:
                    del self.calls[user]
