"""Solution: exercise 4, a producer/consumer pipeline over asyncio.Queue.

Module: python/14-asyncio (exercises)
Tests: uv run pytest -k pipeline
"""

import asyncio


async def pipeline(items: list[int], workers: int = 3) -> list[int]:
    queue: asyncio.Queue[int | None] = asyncio.Queue()
    results: list[int] = []

    async def worker() -> None:
        while True:
            item = await queue.get()
            if item is None:            # sentinel: this worker is done
                return
            await asyncio.sleep(0)
            results.append(item * item)

    tasks = [asyncio.create_task(worker()) for _ in range(workers)]
    for item in items:
        await queue.put(item)
    for _ in tasks:
        await queue.put(None)
    await asyncio.gather(*tasks)
    return sorted(results)


if __name__ == "__main__":
    print(asyncio.run(pipeline([1, 2, 3, 4])))
