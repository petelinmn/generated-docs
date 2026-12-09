"""Tests: locks, thread and process pools, worker shutdown.

Module: python/15-concurrency (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_safe_counter_has_no_lost_updates() -> None:
    ns = load("examples", "ex01_counter.py")
    assert ns["run_threads"](ns["SafeCounter"](), 4, 5000) == 20000


def test_thread_pool_keeps_input_order() -> None:
    ns = load("solutions", "sol01_pools.py")
    assert ns["check_all"]([1, 2, 3, 4], lambda n: n % 2 == 0) == [False, True, False, True]


def test_process_pool_computes_cubes() -> None:
    import importlib.util, sys
    spec = importlib.util.spec_from_file_location("sol01_pools", CODE / "solutions" / "sol01_pools.py")
    module = importlib.util.module_from_spec(spec)
    sys.modules["sol01_pools"] = module     # the child process must be able to import cube
    spec.loader.exec_module(module)
    assert module.cubes_in_processes([1, 2, 3]) == [1, 8, 27]


def test_worker_pool_stops_cleanly() -> None:
    WorkerPool = load("solutions", "sol01_pools.py")["WorkerPool"]
    pool = WorkerPool(3, lambda n: n + 1)
    for n in range(5):
        pool.submit(n)
    assert pool.stop() == [1, 2, 3, 4, 5]
