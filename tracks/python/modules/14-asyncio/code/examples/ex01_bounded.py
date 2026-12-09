"""Example: bounded concurrency with a semaphore and timeouts.

Module: python/14-asyncio (advanced)
Tests: uv run pytest -k bounded
"""

import asyncio


async def fetch(delay: float, value: str) -> str:
    await asyncio.sleep(delay)          # stands for network I/O
    return value


async def gather_limited(jobs: list[tuple[float, str]], limit: int) -> tuple[list[str], int]:
    """Run jobs with at most `limit` in flight; also report the peak concurrency."""
    semaphore = asyncio.Semaphore(limit)
    running = peak = 0

    async def run(delay: float, value: str) -> str:
        nonlocal running, peak
        async with semaphore:
            running += 1
            peak = max(peak, running)
            try:
                return await fetch(delay, value)
            finally:
                running -= 1

    results = await asyncio.gather(*(run(d, v) for d, v in jobs))
    return list(results), peak


async def with_timeout(delay: float, timeout: float) -> str:
    try:
        return await asyncio.wait_for(fetch(delay, "done"), timeout)
    except asyncio.TimeoutError:
        return "timeout"


if __name__ == "__main__":
    print(asyncio.run(gather_limited([(0.01, "a"), (0.01, "b"), (0.01, "c")], 2)))
    print(asyncio.run(with_timeout(0.5, 0.01)))
