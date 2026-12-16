import asyncio

_background: set[asyncio.Task] = set()


async def fetch_prices(names, fetch, audit, limit=5, timeout=1.0) -> dict[str, int]:
    prices = {}
    semaphore = asyncio.Semaphore(limit)

    async def one(name):
        async with semaphore:
            for _ in range(2):
                try:
                    async with asyncio.timeout(timeout):
                        prices[name] = await fetch(name)
                    return
                except Exception:
                    await asyncio.sleep(0.05)

    async with asyncio.TaskGroup() as group:
        for name in names:
            group.create_task(one(name))

    task = asyncio.create_task(audit(prices))
    _background.add(task)
    task.add_done_callback(_background.discard)
    return prices
