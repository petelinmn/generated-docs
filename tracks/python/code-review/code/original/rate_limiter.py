import threading
import time
from collections.abc import Callable


class RateLimiter:
    def __init__(self, limit: int, window: float, clock: Callable[[], float] = time.time):
        self.limit = limit
        self.window = window
        self.clock = clock
        self.calls: dict[str, list[float]] = {}
        self.lock = threading.Lock()

    def allow(self, user: str) -> bool:
        now = self.clock()
        calls = self.calls.setdefault(user, [])
        calls[:] = [t for t in calls if now - t < self.window]
        calls.append(now)

        if len(calls) > self.limit:
            return False
        return True

    def cleanup(self) -> None:
        now = self.clock()
        for user, calls in self.calls.items():
            if not calls or now - calls[-1] >= self.window:
                del self.calls[user]
