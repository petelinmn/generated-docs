"""Tests: mocks with side_effect, fakes and a sorting invariant.

Module: python/13-testing-advanced (level 6)
Run: uv run pytest
"""

import asyncio
from unittest.mock import Mock
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_weather_returns_value() -> None:
    Weather = load("examples", "ex01_client.py")["Weather"]
    client = Mock()
    client.get.return_value = {"temp": 20.0}
    assert Weather(client).temperature("x") == 20.0
    client.get.assert_called_once_with("x")


def test_weather_retries_once_after_connection_error() -> None:
    Weather = load("examples", "ex01_client.py")["Weather"]
    client = Mock()
    client.get.side_effect = [ConnectionError(), {"temp": 5.0}]
    assert Weather(client).temperature("x") == 5.0
    assert client.get.call_count == 2


def test_weather_gives_up_after_second_error() -> None:
    Weather = load("examples", "ex01_client.py")["Weather"]
    client = Mock()
    client.get.side_effect = ConnectionError()
    try:
        Weather(client).temperature("x")
    except ConnectionError:
        assert client.get.call_count == 2
        return
    raise AssertionError("ConnectionError expected")


def test_sorting_properties_on_fixed_samples() -> None:
    # Property checks on a fixed, deterministic set of inputs (no randomness).
    for data in ([], [1], [3, 1, 2], [2, 2, 1], list(range(10, 0, -1))):
        result = sorted(data)
        assert len(result) == len(data)
        assert sorted(result) == result
        assert all(a <= b for a, b in zip(result, result[1:]))


def test_async_service_with_fake_repo() -> None:
    ns = load("solutions", "sol04_async_fake.py")

    async def scenario() -> tuple[bool, bool, dict]:
        repo = ns["FakeRepo"]()
        service = ns["Service"](repo)
        missing = await service.rename(1, "x")
        await repo.save(1, "old")
        renamed = await service.rename(1, "new")
        return missing, renamed, repo.items

    assert asyncio.run(scenario()) == (False, True, {1: "new"})
