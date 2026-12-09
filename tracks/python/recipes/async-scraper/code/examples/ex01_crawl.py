"""Example: bounded async crawl with an injected fetch function.

Module: python/recipes/async-scraper (minimal)
Tests: uv run pytest -k crawl
"""

import asyncio
import re

TITLE = re.compile(r"<title>(.*?)</title>", re.I | re.S)


def extract_title(html: str) -> str | None:
    match = TITLE.search(html)
    return match.group(1).strip() if match else None


async def crawl(urls: list[str], fetch, limit: int = 2) -> dict[str, dict]:
    """fetch(url) -> html (async). Returns per-url title or error; never raises for one bad page."""
    semaphore = asyncio.Semaphore(limit)
    report: dict[str, dict] = {}

    async def one(url: str) -> None:
        async with semaphore:
            try:
                report[url] = {"title": extract_title(await fetch(url))}
            except Exception as exc:    # one failing page must not stop the crawl
                report[url] = {"error": type(exc).__name__}

    await asyncio.gather(*(one(u) for u in urls))
    return report


if __name__ == "__main__":
    async def fake(url: str) -> str:
        if "bad" in url:
            raise TimeoutError
        return f"<title> Page {url} </title>"
    print(asyncio.run(crawl(["a", "bad", "c"], fake)))
