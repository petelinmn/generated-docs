# Task 10: each problem is shown on the original code and checked on the fixed one.
import inspect
import threading
import time

import pytest

from fixed import rate_limiter as new
from original import rate_limiter as old


class Clock:
    now = 0.0

    def __call__(self):
        return self.now


def test_rejected_requests_extend_the_ban():
    for module, expected in ((old, False), (new, True)):
        clock = Clock()
        limiter = module.RateLimiter(1, 10, clock)
        assert limiter.allow("a")
        for second in (5, 9):
            clock.now = second
            assert not limiter.allow("a")
        clock.now = 11
        assert limiter.allow("a") is expected


def test_wall_clock_is_the_default():
    default = lambda module: inspect.signature(module.RateLimiter).parameters["clock"].default
    assert default(old) is time.time
    assert default(new) is time.monotonic


def test_cleanup_changes_the_dict_while_iterating():
    clock = Clock()
    limiter = old.RateLimiter(1, 10, clock)
    limiter.allow("a")
    clock.now = 100
    with pytest.raises(RuntimeError):
        limiter.cleanup()

    limiter = new.RateLimiter(1, 10, clock)
    limiter.allow("a")
    clock.now = 200
    limiter.cleanup()
    assert limiter.calls == {}


def test_allow_is_not_locked():
    """The clock is read inside allow(): two threads meet there only without a lock."""
    def concurrent_entries(module):
        barrier = threading.Barrier(2)
        met = []

        def clock():
            try:
                barrier.wait(timeout=0.2)
                met.append(True)
            except threading.BrokenBarrierError:
                pass
            return 0.0

        limiter = module.RateLimiter(1, 10, clock)
        threads = [threading.Thread(target=limiter.allow, args=("a",)) for _ in range(2)]
        for thread in threads:
            thread.start()
        for thread in threads:
            thread.join()
        return bool(met)

    assert concurrent_entries(old)
    assert not concurrent_entries(new)
