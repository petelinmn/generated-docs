"""Tests: title extraction, error isolation and the concurrency limit.

Module: python/recipes/async-scraper (level 6)
Run: uv run pytest
"""

import asyncio
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_extract_title() -> None:
    extract = load("examples", "ex01_crawl.py")["extract_title"]
    assert extract("<html><TITLE>\n Hi \n</TITLE>") == "Hi"
    assert extract("<p>none</p>") is None


def test_crawl_isolates_errors() -> None:
    crawl = load("examples", "ex01_crawl.py")["crawl"]

    async def fake(url: str) -> str:
        if url == "bad":
            raise TimeoutError
        return f"<title>{url}</title>"

    report = asyncio.run(crawl(["a", "bad"], fake))
    assert report == {"a": {"title": "a"}, "bad": {"error": "TimeoutError"}}


def test_crawl_never_exceeds_limit() -> None:
    crawl = load("examples", "ex01_crawl.py")["crawl"]
    running = peak = 0

    async def fake(url: str) -> str:
        nonlocal running, peak
        running += 1
        peak = max(peak, running)
        await asyncio.sleep(0.01)
        running -= 1
        return "<title>x</title>"

    asyncio.run(crawl([str(i) for i in range(6)], fake, limit=2))
    assert peak == 2
