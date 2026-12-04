---
title: "Files and I/O: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Files and I/O: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

## Binary files

```python
from pathlib import Path

data = bytes([0x89, 0x50, 0x4E, 0x47]) + b"rest-of-file"
Path("image.bin").write_bytes(data)

with open("image.bin", "rb") as f:        # "b": bytes, no decoding, no newline translation
    header = f.read(4)
    print(header, header == b"\x89PNG", f.tell())
    f.seek(0)
    print(len(f.read()))
```

```text
b'\x89PNG' True 4
16
```

In binary mode there is no decoding and no line-ending translation. `f.tell()` is the current position in bytes, `f.seek(n)` moves to a position. To pack numbers into bytes — the `struct` module:

```python
import struct

record = struct.pack("<IHf", 1024, 7, 2.5)    # little-endian: uint32, uint16, float32
print(record.hex(" "), len(record), struct.calcsize("<IHf"))
print(struct.unpack("<IHf", record))
```

```text
00 04 00 00 07 00 00 00 20 40 10 10
(1024, 7, 2.5)
```

## Large files

```python
import hashlib
from pathlib import Path

Path("big.bin").write_bytes(b"x" * 1_000_000)


def sha256(path: Path, chunk: int = 64 * 1024) -> str:
    h = hashlib.sha256()
    with open(path, "rb") as f:
        while block := f.read(chunk):         # constant memory for any file size
            h.update(block)
    return h.hexdigest()


print(sha256(Path("big.bin"))[:16])
print(hashlib.file_digest(open("big.bin", "rb"), "sha256").hexdigest()[:16])   # 3.11+
```

```text
1b977e9f84f1b26b
1b977e9f84f1b26b
```

Reading fixed-size blocks keeps one block in memory. For text, `for line in f` does the same. `hashlib.file_digest` (3.11+) does it for you.

## In-memory files

```python
import csv
import io

buf = io.StringIO()                       # a file-like object in memory
writer = csv.writer(buf)
writer.writerow(["id", "name"])
writer.writerow([1, "Ann"])
print(repr(buf.getvalue()))

raw = io.BytesIO(b"line1\nline2\n")
text = io.TextIOWrapper(raw, encoding="utf-8")   # bytes stream -> text stream
print(text.readlines())
```

```text
'id,name\r\n1,Ann\r\n'
['line1\n', 'line2\n']
```

`io.StringIO` and `io.BytesIO` implement the file interface on top of a string or bytes — functions that take a "file" can be tested without a disk. `TextIOWrapper` turns a binary stream into a text stream.

## Temporary files

```python
import tempfile
from pathlib import Path

with tempfile.TemporaryDirectory() as tmp:          # removed on exit
    path = Path(tmp) / "report.txt"
    path.write_text("draft", encoding="utf-8")
    print(path.exists(), path.read_text(encoding="utf-8"))
print(path.exists())

with tempfile.NamedTemporaryFile("w+", suffix=".csv", encoding="utf-8", delete=True) as f:
    f.write("a,b\n")
    f.seek(0)
    print(f.name.endswith(".csv"), f.read().strip())
```

```text
True draft
False
True a,b
```

`TemporaryDirectory` and `NamedTemporaryFile` are removed automatically. In pytest tests there is the `tmp_path` fixture for this ([12 · Testing with pytest](../12-testing-pytest/overview.en.md)).

## shutil

```python
import shutil
from pathlib import Path

Path("site/css").mkdir(parents=True, exist_ok=True)
Path("site/index.html").write_text("<h1>hi</h1>", encoding="utf-8")
Path("site/css/app.css").write_text("h1{}", encoding="utf-8")

shutil.copy2("site/index.html", "index.bak")              # file + metadata
shutil.copytree("site", "site-copy", dirs_exist_ok=True)   # whole tree
shutil.move("index.bak", "archive.html")
archive = shutil.make_archive("site-backup", "zip", "site")
print(sorted(p.as_posix() for p in Path("site-copy").rglob("*")))
print(Path(archive).name, Path("archive.html").exists())
shutil.rmtree("site-copy")
print(Path("site-copy").exists())
```

```text
['site-copy/css', 'site-copy/css/app.css', 'site-copy/index.html']
site-backup.zip True
False
```

| Function | Purpose |
|---|---|
| `copy`, `copy2` | copy a file (`copy2` — with metadata) |
| `copytree(src, dst, dirs_exist_ok=True)` | copy a tree |
| `move` | move or rename |
| `rmtree` | remove a tree — carefully |
| `make_archive`, `unpack_archive` | zip/tar |
| `disk_usage`, `which` | free space, the path to a program |

## Atomic writes

If the program crashes during `write_text`, half a file stays on the disk. The reliable way is a temporary file and an atomic rename:

```python
import json
import os
import tempfile
from pathlib import Path


def write_atomic(path: Path, text: str) -> None:
    """Readers see either the old or the new file, never a half-written one."""
    fd, tmp = tempfile.mkstemp(dir=path.parent, prefix=path.name, suffix=".tmp")
    try:
        with os.fdopen(fd, "w", encoding="utf-8") as f:
            f.write(text)
            f.flush()
            os.fsync(f.fileno())           # data reaches the disk
        os.replace(tmp, path)              # atomic rename on the same file system
    except BaseException:
        os.unlink(tmp)
        raise


state = Path("state.json")
write_atomic(state, json.dumps({"version": 1}))
write_atomic(state, json.dumps({"version": 2}))
print(state.read_text(encoding="utf-8"), [p.name for p in Path(".").glob("*.tmp")])
```

```text
{"version": 2} []
```

`os.replace` is atomic within one file system, which is why the temporary file is created in the same directory.

## TOML

```python
import tomllib
from pathlib import Path

Path("pyproject.toml").write_text("""
[project]
name = "demo"
version = "0.1.0"
dependencies = ["httpx>=0.28"]

[tool.demo]
retries = 3
timeout = 2.5
""", encoding="utf-8")

with open("pyproject.toml", "rb") as f:     # tomllib requires a binary file
    cfg = tomllib.load(f)
print(cfg["project"]["name"], cfg["project"]["dependencies"], cfg["tool"]["demo"])
```

```text
demo ['httpx>=0.28'] {'retries': 3, 'timeout': 2.5}
```

`tomllib` (3.11+) only reads TOML; writing needs a third-party package (`tomli-w`). The file is opened in binary mode.

## JSON with custom types

```python
import json
from dataclasses import asdict, dataclass
from datetime import date


@dataclass
class Event:
    title: str
    day: date


def default(obj):
    if isinstance(obj, date):
        return obj.isoformat()
    raise TypeError(f"not JSON serializable: {type(obj).__name__}")


events = [Event("release", date(2026, 12, 4))]
try:
    json.dumps([asdict(e) for e in events])
except TypeError as e:
    print("TypeError:", e)
text = json.dumps([asdict(e) for e in events], default=default)
print(text)
print(json.loads(text, object_hook=lambda d: {**d, "day": date.fromisoformat(d["day"])} if "day" in d else d))
```

```text
TypeError: Object of type date is not JSON serializable
[{"title": "release", "day": "2026-12-04"}]
[{'title': 'release', 'day': datetime.date(2026, 12, 4)}]
```

`default=` is called for unsupported objects, `object_hook=` — for every object read. For full schema validation pydantic is used (the pydantic library).

JSON Lines — one document per line, handy for logs and stream processing:

```python
import json
from pathlib import Path

with open("events.jsonl", "w", encoding="utf-8") as f:      # one JSON document per line
    for i in range(3):
        f.write(json.dumps({"id": i, "ok": i % 2 == 0}) + "\n")

with open("events.jsonl", encoding="utf-8") as f:
    ok = [json.loads(line)["id"] for line in f if json.loads(line)["ok"]]
print(ok, Path("events.jsonl").read_text(encoding="utf-8").count("\n"))
```

```text
[0, 2] 3
```

## Best practices

- `pathlib` for paths, `with` and `encoding="utf-8"` for files.
- Stream processing of large files; `read()` only for small ones.
- Important files — with an atomic write.
- Temporary files through `tempfile`, in tests — `tmp_path`.
- Functions accept a file object or a path — test them with `StringIO`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- Recipe: config management
- [C#: System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)

## Sources

- [io — Core tools for working with streams](https://docs.python.org/3/library/io.html)
- [tempfile](https://docs.python.org/3/library/tempfile.html)
- [shutil](https://docs.python.org/3/library/shutil.html)
- [os.replace](https://docs.python.org/3/library/os.html#os.replace)
- [tomllib](https://docs.python.org/3/library/tomllib.html)
- [struct](https://docs.python.org/3/library/struct.html)
- [hashlib.file_digest](https://docs.python.org/3/library/hashlib.html#hashlib.file_digest)
