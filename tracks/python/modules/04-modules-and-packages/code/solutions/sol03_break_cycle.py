"""Solution: exercise 3, break an import cycle by moving shared code.

Module: python/04-modules-and-packages (exercises)
Tests: uv run pytest -k cycle
"""

import sys
import tempfile
from pathlib import Path


def build_and_import() -> str:
    """Create two modules that would import each other and fix it with a third shared module."""
    with tempfile.TemporaryDirectory() as tmp:
        root = Path(tmp)
        (root / "shared_c.py").write_text("def value():\n    return 42\n")
        (root / "mod_a.py").write_text("from shared_c import value\ndef a():\n    return value()\n")
        (root / "mod_b.py").write_text("from shared_c import value\nimport mod_a\ndef b():\n    return mod_a.a() + value()\n")
        sys.path.insert(0, tmp)
        try:
            import mod_b
            return str(mod_b.b())
        finally:
            sys.path.remove(tmp)
            for name in ("mod_a", "mod_b", "shared_c"):
                sys.modules.pop(name, None)


if __name__ == "__main__":
    print(build_and_import())
