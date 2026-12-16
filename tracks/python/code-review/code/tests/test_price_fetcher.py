# Task 09: each problem is shown on the original code and checked on the fixed one.
import asyncio

import pytest

from fixed import price_fetcher as new
from original import price_fetcher as old


async def audit(result):
    pass


def peak_concurrency(module):
    running = peak = 0

    async def fetch(name):
        nonlocal running, peak
        running += 1
        peak = max(peak, running)
        await asyncio.sleep(0.01)
        running -= 1
        return 1

    asyncio.run(module.fetch_prices(range(6), fetch, audit, limit=2))
    return peak


def test_limit_is_not_applied():
    assert peak_concurrency(old) == 6
    assert peak_concurrency(new) == 2


async def one_slow(name):
    if name == "slow":
        await asyncio.sleep(10)
    return 1


def test_one_slow_supplier_fails_everything():
    with pytest.raises(TimeoutError):
        asyncio.run(old.fetch_prices(["ok", "slow"], one_slow, audit, timeout=0.1))
    assert asyncio.run(new.fetch_prices(["ok", "slow"], one_slow, audit, timeout=0.1)) == {"ok": 1}


def ticks_while_failing(module):
    async def fail(name):
        raise OSError

    async def main():
        ticks = 0

        async def ticker():
            nonlocal ticks
            while True:
                await asyncio.sleep(0.01)
                ticks += 1

        watcher = asyncio.create_task(ticker())
        await asyncio.sleep(0)
        await module.fetch_prices(range(4), fail, audit)
        watcher.cancel()
        return ticks

    return asyncio.run(main())


def test_blocking_sleep_stops_the_event_loop():
    assert ticks_while_failing(old) == 0
    assert ticks_while_failing(new) >= 2


def test_bare_except_swallows_cancellation():
    calls = []

    async def fetch(name):
        calls.append(name)
        await asyncio.sleep(10)

    async def main(module):
        task = asyncio.create_task(module.fetch_prices(["a"], fetch, audit, timeout=5))
        await asyncio.sleep(0.02)
        task.cancel()
        with pytest.raises(asyncio.CancelledError):
            await task

    asyncio.run(main(old))
    assert calls == ["a", "a"]  # the request was repeated after being cancelled
    calls.clear()
    asyncio.run(main(new))
    assert calls == ["a"]
