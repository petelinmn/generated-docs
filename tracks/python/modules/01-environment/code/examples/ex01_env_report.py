"""Example: report which interpreter and environment are running.

Module: python/01-environment (basics)
Tests: uv run pytest -k env
"""

import sys


def is_virtual(prefix: str = sys.prefix, base_prefix: str = sys.base_prefix) -> bool:
    # Inside a venv sys.prefix points to the venv, sys.base_prefix to the parent installation.
    return prefix != base_prefix


def environment_report() -> dict[str, object]:
    return {
        "executable": sys.executable,
        "version": sys.version.split()[0],
        "virtual": is_virtual(),
        "prefix": sys.prefix,
        "base_prefix": sys.base_prefix,
    }


if __name__ == "__main__":
    for key, value in environment_report().items():
        print(f"{key}: {value}")
