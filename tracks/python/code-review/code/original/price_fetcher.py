import asyncio
import time


async def fetch_prices(names, fetch, audit, limit=5, timeout=1.0) -> dict[str, int]:
    prices = {}
    semaphore = asyncio.Semaphore(limit)

    async def one(name):
        async with asyncio.Semaphore(limit):
            for _ in range(2):
                try:
                    prices[name] = await fetch(name)
                    return
                except:
                    time.sleep(0.05)

    await asyncio.wait_for(
        asyncio.gather(*(one(n) for n in names)),
        timeout,
    )

    asyncio.create_task(audit(prices))
    return prices
