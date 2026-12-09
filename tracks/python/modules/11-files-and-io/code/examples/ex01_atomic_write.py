"""Example: atomic file replacement (write to a temp file, then rename).

Module: python/11-files-and-io (advanced)
Tests: uv run pytest -k atomic
"""

import os
import tempfile
from pathlib import Path


def atomic_write(path: Path, text: str) -> None:
    """A reader never sees a half-written file: os.replace swaps the content in one step."""
    fd, tmp = tempfile.mkstemp(dir=path.parent, prefix=path.name, suffix=".tmp")
    try:
        with os.fdopen(fd, "w", encoding="utf-8") as handle:
            handle.write(text)
            handle.flush()
            os.fsync(handle.fileno())
        os.replace(tmp, path)
    except BaseException:
        Path(tmp).unlink(missing_ok=True)
        raise


if __name__ == "__main__":
    with tempfile.TemporaryDirectory() as folder:
        target = Path(folder) / "state.json"
        atomic_write(target, '{"v": 1}')
        print(target.read_text())
