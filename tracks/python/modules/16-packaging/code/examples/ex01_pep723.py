"""Example: parse inline script metadata (PEP 723).

Module: python/16-packaging (advanced)
Tests: uv run pytest -k pep723
"""

import re
import tomllib

BLOCK = re.compile(r"(?m)^# /// (?P<type>[a-zA-Z0-9-]+)$\s(?P<content>(^#(| .*)$\s)+)^# ///$")


def read_script_metadata(source: str) -> dict | None:
    match = BLOCK.search(source)
    if match is None or match.group("type") != "script":
        return None
    lines = match.group("content").splitlines(keepends=True)
    toml_text = "".join(line[2:] if line.startswith("# ") else line[1:] for line in lines)
    return tomllib.loads(toml_text)


if __name__ == "__main__":
    sample = '# /// script\n# requires-python = ">=3.12"\n# dependencies = ["httpx"]\n# ///\nprint(1)\n'
    print(read_script_metadata(sample))
