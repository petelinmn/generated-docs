"""Solution: exercise 4, an async service tested with an in-memory fake.

Module: python/13-testing-advanced (exercises)
Tests: uv run pytest -k async_fake
"""

import asyncio


class FakeRepo:
    def __init__(self) -> None:
        self.items: dict[int, str] = {}

    async def save(self, key: int, value: str) -> None:
        await asyncio.sleep(0)
        self.items[key] = value

    async def load(self, key: int) -> str | None:
        await asyncio.sleep(0)
        return self.items.get(key)


class Service:
    def __init__(self, repo) -> None:
        self.repo = repo

    async def rename(self, key: int, name: str) -> bool:
        if await self.repo.load(key) is None:
            return False
        await self.repo.save(key, name)
        return True


if __name__ == "__main__":
    async def demo() -> None:
        repo = FakeRepo()
        await repo.save(1, "old")
        print(await Service(repo).rename(1, "new"), repo.items)
    asyncio.run(demo())
