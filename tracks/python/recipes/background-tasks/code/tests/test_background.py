"""Tests: idempotent charging under several workers.

Module: python/recipes/background-tasks (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_duplicate_payment_is_charged_once() -> None:
    ns = load("examples", "ex01_idempotent.py")
    processor = ns["PaymentProcessor"]()
    assert processor.charge("p1", 10) is True
    assert processor.charge("p1", 10) is False
    assert processor.charged == {"p1": 10}


def test_workers_process_every_unique_job() -> None:
    ns = load("examples", "ex01_idempotent.py")
    processor = ns["PaymentProcessor"]()
    jobs = [(f"p{i % 5}", i) for i in range(50)]
    ns["run_workers"](jobs, processor, workers=4)
    assert set(processor.charged) == {f"p{i}" for i in range(5)}
