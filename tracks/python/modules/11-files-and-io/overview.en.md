---
title: "Files and I/O"
lang: en
track: python
kind: module
doc: overview
slug: 11-files-and-io
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-09
---

# Files and I/O

🌐 [Русский](overview.ru.md) · **English**

> Working with files and I/O in Python: `open` and modes, encodings, `pathlib`, the JSON, CSV and TOML formats, binary data, temporary files and reliable writes.

## In short

`open(path, mode, encoding=...)` returns a file object; inside `with` it is guaranteed to be closed. Text mode works with `str` and decodes bytes, binary mode (`"b"`) — with `bytes`. Paths are best built with `pathlib.Path`. For formats there are the standard modules `json`, `csv`, `tomllib`.

## Key ideas

- Always `with open(...)` and an explicit `encoding="utf-8"`.
- Large files are read line by line or in blocks, not as a whole.
- `pathlib.Path`: `/` for joining, `read_text`, `glob`, `mkdir(parents=True)`.
- `json` for data, `csv` (with `newline=""`) for tables, `tomllib` for configs.
- `io.StringIO`/`BytesIO` are in-memory files, handy for tests.
- A reliable write goes through a temporary file and `os.replace`.

## Minimal example

```python
import json
from pathlib import Path

config = {"name": "app", "port": 8080, "debug": True, "tags": ["api", "v2"], "owner": None}
Path("config.json").write_text(json.dumps(config, indent=2, ensure_ascii=False), encoding="utf-8")

loaded = json.loads(Path("config.json").read_text(encoding="utf-8"))
print(loaded == config, loaded["port"] + 1)
print(Path("config.json").read_text(encoding="utf-8")[:40])
print(json.dumps({"city": "Москва"}), json.dumps({"city": "Москва"}, ensure_ascii=False))
```

```text
True 8081
{
  "name": "app",
  "port": 8080,
  "de
{"city": "\u041c\u043e\u0441\u043a\u0432\u0430"} {"city": "Москва"}
```

## When to use and when not

| Task | Tool |
|---|---|
| Configuration | TOML (`tomllib`) or environment variables |
| Data exchange, APIs | JSON |
| Tables for Excel and analytics | CSV or Parquet ([21 · Data analysis](../21-data-analysis/overview.en.md)) |
| Many records with queries | a database ([20 · Databases](../20-databases/overview.en.md)) |
| Python objects between your own processes | `pickle` — only for trusted data |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | open and modes, encodings, pathlib, reading and writing text, JSON, CSV, walking directories |
| [2. Advanced theory](advanced.en.md) | binary files, buffering, io.StringIO/BytesIO, tempfile, shutil, atomic writes, TOML, large files |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | examples and [exercise solutions](code/solutions/) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [Regular expressions](../11a-regex/overview.en.md)
- Before: [10 · Decorators and closures](../10-decorators-and-closures/overview.en.md)
- Next: [12 · Testing with pytest](../12-testing-pytest/overview.en.md)
- Analogues: [C#: files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md), [JavaScript: files, streams and processes in Node.js](../../../javascript/modules/16-nodejs-files-streams-processes/overview.en.md)
- [Go I/O and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Rust I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- [03 · Loading and saving (pandas)](../../../pandas/modules/03-loading-data/overview.en.md)
