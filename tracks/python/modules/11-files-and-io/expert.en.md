---
title: "Files and I/O: expert"
lang: en
track: python
kind: module
doc: expert
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Files and I/O: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2.

## Reference

| `open` parameter | Default | Purpose |
|---|---|---|
| `mode` | `"r"` | the mode (`r`, `w`, `a`, `x`, `+`, `b`, `t`) |
| `buffering` | `-1` | `0` — unbuffered (binary only), `1` — line-buffered (text only), `>1` — the buffer size |
| `encoding` | UTF-8 in 3.15+ (UTF-8 mode), earlier — from the locale | the text encoding |
| `errors` | `"strict"` | `ignore`, `replace`, `backslashreplace`, `surrogateescape` |
| `newline` | `None` | `None` — universal newlines; `""` — no translation; `"\n"`/`"\r\n"` — on writing |
| `closefd`, `opener` | `True`, `None` | for working with existing descriptors |

| Module | Purpose |
|---|---|
| `os`, `os.path` | low-level operations, `os.scandir`, `os.stat`, `os.environ` |
| `pathlib` | object paths |
| `shutil`, `tempfile`, `glob`, `fnmatch` | copying, temporary files, patterns |
| `json`, `csv`, `tomllib`, `configparser` | formats |
| `pickle`, `shelve`, `marshal` | serializing Python objects |
| `gzip`, `bz2`, `lzma`, `zipfile`, `tarfile`, `zstd` (3.14+, `compression.zstd`) | compression and archives |
| `mmap`, `struct`, `array` | binary data |

## Internals

A file object is a stack of three layers:

```python
import io

f = open("buffered.txt", "w", encoding="utf-8")
print(type(f).__name__, type(f.buffer).__name__, type(f.buffer.raw).__name__)
print(io.DEFAULT_BUFFER_SIZE >= 8192, f.line_buffering)
f.write("not yet on disk")
print(open("buffered.txt", encoding="utf-8").read() == "")     # still in the buffer
f.flush()
print(open("buffered.txt", encoding="utf-8").read())
f.close()
```

```text
TextIOWrapper BufferedWriter FileIO
True False
True
not yet on disk
```

- `FileIO` (raw) — the `read`/`write` system calls.
- `BufferedWriter`/`BufferedReader` — the buffer (usually 8–128 KB), reduces the number of system calls.
- `TextIOWrapper` — encoding, decoding and line endings.

Data reaches the disk on `flush()`, `close()` or when the buffer fills up; only `os.fsync` guarantees that it is written to the storage device.

**Universal newlines**:

```python
with open("crlf.txt", "wb") as f:
    f.write(b"a\r\nb\r\n")

with open("crlf.txt", encoding="utf-8") as f:
    print(repr(f.read()))                         # universal newlines: "\r\n" -> "\n"
with open("crlf.txt", encoding="utf-8", newline="") as f:
    print(repr(f.read()))                         # untranslated
with open("lf.txt", "w", encoding="utf-8", newline="\n") as f:
    f.write("x\ny\n")                             # always LF, even on Windows
print(open("lf.txt", "rb").read())
```

```text
'a\nb\n'
'a\r\nb\r\n'
b'x\ny\n'
```

**Memory-mapping a file** (`mmap`) lets you work with a file as `bytes` without reading it whole:

```python
import mmap
from pathlib import Path

Path("log.bin").write_bytes(b"INFO ok\nERROR disk\nINFO ok\n" * 1000)
with open("log.bin", "rb") as f, mmap.mmap(f.fileno(), 0, access=mmap.ACCESS_READ) as m:
    print(len(m), m.find(b"ERROR"), m[8:18], m.rfind(b"ERROR"))
```

```text
27000 8 b'ERROR disk' 26981
```

## Gotchas

### An unclosed file

```python
import warnings

warnings.simplefilter("always", ResourceWarning)


def leak():
    f = open("leak.txt", "w", encoding="utf-8")
    f.write("data")                    # never closed explicitly


leak()
with open("leak.txt", encoding="utf-8") as f:
    print("after leak:", f.read())
```

```text
after leak: data
snippet.py:11: ResourceWarning: unclosed file <_io.TextIOWrapper name='leak.txt' mode='w' encoding='utf-8'>
  leak()
ResourceWarning: Enable tracemalloc to get the object allocation traceback
```

In CPython the file is closed on garbage collection (reference counting), but that is an implementation detail: on PyPy or with reference cycles the data may not be written. If you enable `ResourceWarning` (`-W default` or `warnings.simplefilter`), Python warns about the unclosed file. Use `with`.

### BOM

```python
from pathlib import Path

Path("excel.csv").write_bytes("\ufeffname;city\nАнна;Москва\n".encode("utf-8"))

print(repr(Path("excel.csv").read_text(encoding="utf-8")[:6]))
print(repr(Path("excel.csv").read_text(encoding="utf-8-sig")[:6]))   # strips the BOM
```

```text
'\ufeffname;'
'name;c'
```

### Mode x for "create once"

```python
from pathlib import Path

Path("once.lock").unlink(missing_ok=True)
with open("once.lock", "x", encoding="utf-8") as f:     # "x": create, fail if it exists
    f.write("locked")
try:
    open("once.lock", "x", encoding="utf-8")
except FileExistsError as e:
    print("FileExistsError:", e.strerror)
```

```text
FileExistsError: File exists
```

### pickle runs code

```python
import pickle


class Evil:
    def __reduce__(self):                      # called on unpickling
        return (print, ("arbitrary code ran during pickle.loads!",))


payload = pickle.dumps(Evil())
pickle.loads(payload)                          # never unpickle untrusted data
```

```text
arbitrary code ran during pickle.loads!
```

### pathlib gotchas

```python
from pathlib import Path, PurePosixPath, PureWindowsPath

print(PurePosixPath("/etc") / "/tmp")            # an absolute part resets the path
print(PureWindowsPath("C:/data") / "logs" / "a.txt")
print(PurePosixPath("a/b/../c"), Path("a/b/../c").as_posix())   # ".." is not collapsed
print(Path("report.tar.gz").suffix, Path("report.tar.gz").suffixes)
```

```text
/tmp
C:\data\logs\a.txt
a/b/../c a/b/../c
.gz ['.tar', '.gz']
```

An absolute path on the right "resets" the left part — validate user input (`resolve()` and `is_relative_to(base)`), otherwise escaping the directory (path traversal) is possible.

## Trade-offs and alternatives

- **JSON or pickle**: JSON is safe and portable between languages; pickle keeps any Python objects but is unsafe and tied to class versions.
- **CSV or Parquet**: CSV is readable by humans and Excel; Parquet is typed, compressed and many times faster for analytics (pandas/polars).
- **`pathlib` or `os.path`**: `pathlib` is more convenient; `os.path`/`os.scandir` are a bit faster for walking huge trees.
- **Synchronous or asynchronous I/O**: file operations in asyncio block the event loop — use `asyncio.to_thread` or `aiofiles` ([14 · Asyncio](../14-asyncio/overview.en.md)).

## Interview questions

<details><summary>1. Why should `encoding` always be passed to `open`?</summary>

Before Python 3.15 the default encoding depended on the locale (on Windows often `cp1251`/`cp1252`), and the same code read files differently on different machines. In 3.15 UTF-8 mode is on by default (PEP 686), but an explicit `encoding="utf-8"` remains the best practice.

→ [basics](basics.en.md#encodings)

</details>

<details><summary>2. How does mode `"w"` differ from `"a"` and `"x"`?</summary>

`w` creates or truncates; `a` appends at the end; `x` creates, and if the file exists — `FileExistsError`.

→ [basics](basics.en.md#open-and-modes)

</details>

<details><summary>3. How do you read a 10 GB file?</summary>

Line by line (`for line in f`) for text or in blocks `f.read(n)` for binary data — memory does not depend on the file size. `read()` and `readlines()` load everything.

→ [advanced](advanced.en.md#large-files)

</details>

<details><summary>4. Why `newline=""` when working with `csv`?</summary>

The `csv` module handles line endings itself; without `newline=""` blank lines appear on Windows, and fields with line breaks inside quotes are read incorrectly.

→ [basics](basics.en.md#csv)

</details>

<details><summary>5. What does `with` do when working with files?</summary>

It guarantees `close()` (and therefore a buffer flush) on leaving the block, including on an exception.

→ [basics](basics.en.md#open-and-modes)

</details>

<details><summary>6. How do you write a file atomically?</summary>

Write to a temporary file in the same directory, `flush` + `os.fsync`, then `os.replace(tmp, target)` — readers see either the old or the new version.

→ [advanced](advanced.en.md#atomic-writes)

</details>

<details><summary>7. How does text mode differ from binary mode?</summary>

Text mode decodes bytes into `str` and translates line endings; binary mode (`"b"`) returns `bytes` as is.

→ [advanced](advanced.en.md#binary-files)

</details>

<details><summary>8. Why is `pickle` dangerous?</summary>

`pickle.loads` can run arbitrary code through `__reduce__`; data from an untrusted source must not be opened with it — use JSON.

→ [expert](expert.en.md#pickle-runs-code)

</details>

<details><summary>9. What layers does a file object have?</summary>

`TextIOWrapper` (decoding) → `BufferedWriter/Reader` (the buffer) → `FileIO` (system calls).

→ [expert](expert.en.md#internals)

</details>

<details><summary>10. Why does `Path("/etc") / "/tmp"` give `/tmp`?</summary>

An absolute part of a path resets everything before it; this is a common vulnerability when joining a path with user input.

→ [expert](expert.en.md#pathlib-gotchas)

</details>

<details><summary>11. What is a BOM and how do you remove it?</summary>

The byte order mark `\ufeff` at the start of a file (Excel writes it). Reading with `encoding="utf-8-sig"` removes it.

→ [expert](expert.en.md#bom)

</details>

<details><summary>12. How do you serialize a date or a dataclass to JSON?</summary>

`json.dumps(obj, default=func)` — the function turns an unsupported object into a supported one; for a dataclass — `dataclasses.asdict`.

→ [advanced](advanced.en.md#json-with-custom-types)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [C#: files and streams](../../../csharp/modules/12b-files-and-streams/overview.en.md)
- [Linux: the file system](../../../linux/overview.en.md)

## Sources

- [io: Class hierarchy](https://docs.python.org/3/library/io.html#class-hierarchy)
- [io: Text Encoding (UTF-8 mode)](https://docs.python.org/3/library/io.html#text-encoding)
- [pickle: Security warning](https://docs.python.org/3/library/pickle.html)
- [mmap](https://docs.python.org/3/library/mmap.html)
- [pathlib: PurePath](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath)
- [codecs: utf-8-sig](https://docs.python.org/3/library/codecs.html#module-encodings.utf_8_sig)
