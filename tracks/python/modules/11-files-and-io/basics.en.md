---
title: "Files and I/O: basics"
lang: en
track: python
kind: module
doc: basics
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-24
---

# Files and I/O: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions and context managers](../06-exceptions-and-context-managers/basics.en.md#with-and-files), [02 · Types and data structures](../02-types-and-data-structures/overview.en.md) · **Time:** ~2.5 h

## What this module is about

The shop's data so far lived in variables and vanished when the program ended. Orders must be saved to disk, handed to accounting in a table, settings read from a file. The module explains how a program works with files: opens and closes them, reads and writes text and bytes, builds paths, converts data structures to JSON and CSV and takes encodings into account.

By the end of the module the reader can:

- open files through `with` in the right mode and read them whole or line by line;
- work with paths through `pathlib.Path` and walk directories;
- save and load data in JSON, CSV and TOML;
- explain why an encoding is specified and write a file so that a failure does not leave half of the data.

## How a program works with a file

An analogy: a file is a folder in an archive. To work with it you must **open** it (take it to the desk), read it or make entries and necessarily **close** it (return it), otherwise others cannot use it, and what was entered may stay on the desk and not reach the archive. `with` is a service that guarantees the folder is returned even if an error happened on the way.

```mermaid
flowchart LR
    P["program"] -->|open| O["file object"]
    O -->|read / write| D["data: str or bytes"]
    D -->|json / csv| S["structures: dict, list"]
    O -->|close| X["disk"]
```

Definitions:

- **File object** — what `open` returns: a source or sink of data with `read`, `write`, `readline` methods.
- **Encoding** — a rule for turning characters into bytes (UTF-8, cp1251). A disk stores bytes, not letters.
- **Serialization** — turning a data structure into text or bytes for storage and back (JSON, CSV).


## open and modes

```python
from pathlib import Path

path = Path("notes.txt")

with open(path, "w", encoding="utf-8") as f:     # "w" truncates or creates
    f.write("first line\n")
    f.write("вторая строка\n")

with open(path, "a", encoding="utf-8") as f:     # "a" appends
    print("third line", file=f)

with open(path, encoding="utf-8") as f:          # "r" is the default mode
    print(f.read())
```

```text
first line
вторая строка
third line
```

| Mode | Means |
|---|---|
| `"r"` | reading (the default); no file — `FileNotFoundError` |
| `"w"` | writing: create or **truncate** |
| `"a"` | append at the end |
| `"x"` | create; if the file exists — `FileExistsError` |
| `"+"` | add reading and writing to the mode (`"r+"`, `"w+"`) |
| `"b"` | binary mode (`"rb"`, `"wb"`) — `bytes` instead of `str` |

`print(..., file=f)` writes to a file with a newline.

## Ways of reading

```python
from pathlib import Path

Path("data.txt").write_text("alpha\nbeta\ngamma\n", encoding="utf-8")

with open("data.txt", encoding="utf-8") as f:
    print(repr(f.readline()))            # one line, with "\n"
    print(f.readlines())                  # the remaining lines as a list

with open("data.txt", encoding="utf-8") as f:
    for line in f:                        # lazily, line by line — best for big files
        print(line.rstrip("\n"), end=" ")
print()
```

```text
'alpha\n'
['beta\n', 'gamma\n']
alpha beta gamma 
```

| Method | Result |
|---|---|
| `f.read()` | the whole file as one string |
| `f.readline()` | one line with `\n` |
| `f.readlines()` | a list of lines |
| `for line in f` | lazily, line by line — the best option for large files |

## pathlib

```python
from pathlib import Path

base = Path("project")
src = base / "src" / "app.py"             # "/" joins path parts
src.parent.mkdir(parents=True, exist_ok=True)
src.write_text("print('hi')\n", encoding="utf-8")

print(src.as_posix(), src.name, src.stem, src.suffix)
print(src.parent.as_posix(), src.exists(), src.is_file(), base.is_dir())
print(src.with_suffix(".txt").name, src.read_text(encoding="utf-8").strip())
print(sorted(p.as_posix() for p in base.rglob("*.py")))
```

```text
project/src/app.py app.py app .py
project/src True True True
app.txt print('hi')
['project/src/app.py']
```

| Operation | `pathlib` |
|---|---|
| Joining | `base / "src" / "app.py"` |
| Parts | `.name`, `.stem`, `.suffix`, `.parent` |
| Checks | `.exists()`, `.is_file()`, `.is_dir()` |
| Reading and writing as a whole | `.read_text()`, `.write_text()`, `.read_bytes()`, `.write_bytes()` |
| Directories | `.mkdir(parents=True, exist_ok=True)`, `.iterdir()`, `.glob()`, `.rglob()` |
| Removal | `.unlink(missing_ok=True)`, `.rmdir()` |

`pathlib` works the same on Windows and Linux; `.as_posix()` gives a path with `/`.

## Walking directories

```python
from pathlib import Path

for p in ["docs/a.md", "docs/guide/b.md", "docs/guide/c.txt", "src/main.py"]:
    Path(p).parent.mkdir(parents=True, exist_ok=True)
    Path(p).write_text("x", encoding="utf-8")

print(sorted(p.name for p in Path("docs").iterdir()))           # one level
print(sorted(p.as_posix() for p in Path(".").glob("docs/*.md")))
print(sorted(p.as_posix() for p in Path(".").rglob("*.md")))     # recursive
for root, dirs, files in Path("docs").walk():                     # 3.12+
    print(root.as_posix(), sorted(dirs), sorted(files))
```

```text
['a.md', 'guide']
['docs/a.md']
['docs/a.md', 'docs/guide/b.md']
docs ['guide'] ['a.md']
docs/guide [] ['b.md', 'c.txt']
```

## JSON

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

| Python | JSON |
|---|---|
| `dict` | an object |
| `list`, `tuple` | an array |
| `str` | a string |
| `int`, `float` | a number |
| `True`/`False`/`None` | `true`/`false`/`null` |

`ensure_ascii=False` keeps Cyrillic as is, `indent=2` formats the output. `json.dump`/`json.load` work with files, `dumps`/`loads` — with strings.

## CSV

```python
import csv

rows = [{"name": "Ann", "city": "Paris, FR", "age": 31}, {"name": "Bob", "city": "Oslo", "age": 25}]

with open("people.csv", "w", newline="", encoding="utf-8") as f:   # newline="" is required
    writer = csv.DictWriter(f, fieldnames=["name", "city", "age"])
    writer.writeheader()
    writer.writerows(rows)

print(open("people.csv", encoding="utf-8").read())
with open("people.csv", newline="", encoding="utf-8") as f:
    for row in csv.DictReader(f):
        print(row["name"], row["city"], int(row["age"]) + 1)
```

```text
name,city,age
Ann,"Paris, FR",31
Bob,Oslo,25

Ann Paris, FR 32
Bob Oslo 26
```

`DictWriter`/`DictReader` work with dicts; a comma inside a value is automatically quoted. All values are strings when read, convert numbers yourself. `newline=""` is required.

## Encodings

A file stores bytes, and text mode decodes them into `str` using an encoding. If the encoding is wrong:

```python
from pathlib import Path

Path("ru.txt").write_bytes("привет".encode("cp1251"))     # a file in a legacy encoding

try:
    Path("ru.txt").read_text(encoding="utf-8")
except UnicodeDecodeError as e:
    print("UnicodeDecodeError:", e.reason)
print(Path("ru.txt").read_text(encoding="cp1251"))
print(Path("ru.txt").read_text(encoding="utf-8", errors="replace"))
```

```text
UnicodeDecodeError: invalid continuation byte
привет
������
```

The default encoding depends on the Python version: before 3.15 it came from the system locale, in 3.15 UTF-8 mode is on by default (PEP 686). On Windows with a Russian locale:

```console
$ py -3.14 -c "import locale; print(locale.getpreferredencoding(False), open('x.txt', 'w').encoding)"
cp1251 cp1251
$ py -3.15 -c "import locale, sys; print(locale.getpreferredencoding(False), open('x.txt', 'w').encoding, sys.flags.utf8_mode)"
utf-8 utf-8 1
```

That is why you should always pass `encoding="utf-8"` — the code then behaves the same everywhere.

## Standard input and output

```python
import sys

data = sys.stdin.read()                      # everything piped in
words = data.split()
print(f"lines={data.count(chr(10))} words={len(words)}")
print("warning: empty input" if not words else "ok", file=sys.stderr)
```

```text
lines=2 words=3
ok
```

`sys.stdin`, `sys.stdout`, `sys.stderr` are file objects too. Write diagnostics to `stderr` and data to `stdout`: this makes the program easy to connect to others through a pipe.

## A scenario: exporting orders for accounting

The task: save orders to JSON (for exchange between programs) and to CSV (for a spreadsheet), read them back and make sure data was not lost.

```python
import csv
import json
import tempfile
from pathlib import Path

work = Path(tempfile.mkdtemp())
orders = [
    {"id": 1, "customer": "Анна", "total": 28.0, "paid": True},
    {"id": 2, "customer": "bob", "total": 150.0, "paid": False},
]

json_path = work / "orders.json"
json_path.write_text(json.dumps(orders, ensure_ascii=False, indent=2), encoding="utf-8")
print(json_path.read_text(encoding="utf-8").splitlines()[1:4])
loaded = json.loads(json_path.read_text(encoding="utf-8"))
print(loaded == orders, type(loaded[0]["paid"]).__name__)

csv_path = work / "orders.csv"
with open(csv_path, "w", newline="", encoding="utf-8") as f:
    w = csv.DictWriter(f, fieldnames=["id", "customer", "total", "paid"])
    w.writeheader()
    w.writerows(orders)
print(csv_path.read_text(encoding="utf-8").splitlines())
with open(csv_path, newline="", encoding="utf-8") as f:
    rows = list(csv.DictReader(f))
print(rows[0], type(rows[0]["total"]).__name__)
print(sum(float(r["total"]) for r in rows if r["paid"] == "True"))
```

```text
['  {', '    "id": 1,', '    "customer": "Анна",']
True bool
['id,customer,total,paid', '1,Анна,28.0,True', '2,bob,150.0,False']
{'id': '1', 'customer': 'Анна', 'total': '28.0', 'paid': 'True'} str
28.0
```

### Walkthrough

- A path is assembled with the `/` operator: `work / "orders.json"` is a `Path` object independent of the operating system's `\` or `/` separator. `Path` has `read_text`/`write_text` for short files; for large ones `open` and line-by-line reading are used.
- JSON keeps structure and types: after loading `loaded == orders`, and `paid` remained `bool`. `ensure_ascii=False` leaves Cyrillic readable instead of replacing it with `\u0410`.
- CSV is a flat table **without types**: after reading all values are strings, including `'28.0'` and `'True'`. So `float(...)` is needed before summing, and a boolean is compared as a string. If types matter, JSON is needed.
- `newline=""` is mandatory when working with `csv`: otherwise extra blank lines appear on Windows.
- All calls specify `encoding="utf-8"` explicitly. Without it Python takes the system's encoding (often cp1251 on Windows), and a file written on one computer cannot be read on another.

## Reading settings: TOML

For settings files the standard library reads TOML — a format with sections and types:

```python
import tomllib

cfg = tomllib.loads('''
[shop]
name = "demo"
tax = 0.2
currencies = ["EUR", "USD"]
''')
print(cfg["shop"]["tax"], cfg["shop"]["currencies"])
```

```text
0.2 ['EUR', 'USD']
```

Numbers and lists keep their types (unlike CSV). `tomllib` only reads; writing needs a third-party library. A file is read through `tomllib.load(f)` with the file opened in `"rb"` mode.

## Safe writing: a temporary file first

If the program crashes or power fails during writing, half of the data remains in the file. A reliable technique is to write the new version into a temporary file nearby and replace the old one with it in one atomic operation:

```python
import os


def write_atomic(path, text):
    tmp = path.with_suffix(path.suffix + ".tmp")
    tmp.write_text(text, encoding="utf-8")
    os.replace(tmp, path)


target = work / "report.txt"
write_atomic(target, "v1")
write_atomic(target, "v2")
print(target.read_text(), sorted(p.name for p in work.iterdir()))
```

```text
v2 ['orders.csv', 'orders.json', 'report.txt']
```

`os.replace` replaces the file as a whole: a reader sees either the old content or the new one, but not a fragment. The temporary file disappeared after the replacement.

## Errors when working with files and data

```python
import json

try:
    json.loads("{bad json}")
except json.JSONDecodeError as e:
    print("JSONDecodeError:", e.msg, "line", e.lineno)
try:
    (work / "missing.txt").read_text()
except FileNotFoundError as e:
    print("FileNotFoundError:", type(e).__name__)
try:
    json.dumps({"s": {1, 2}})
except TypeError as e:
    print("TypeError:", e)
```

```text
JSONDecodeError: Expecting property name enclosed in double quotes line 1
FileNotFoundError: FileNotFoundError
TypeError: Object of type set is not JSON serializable
```

Three frequent causes: incorrect JSON (`JSONDecodeError` knows the line and position), a missing file (`FileNotFoundError`) and a type with no JSON representation (a set, `datetime`, `Decimal`): such values are converted by hand before writing — for example `sorted(s)` or `isoformat()`.

## Relative paths and the current directory

The path `"data.txt"` without a directory counts as relative: it is counted from the **process's current directory**, not from where the script lies. If the same program is run from another folder, it looks for the file in a different place and does not find it.

```python
from pathlib import Path

print(Path("data.txt").is_absolute(), Path("data.txt").resolve().parent == Path.cwd())
base = Path(__file__).resolve().parent
print((base / "data.txt").parent.name == base.name)
```

```text
False True
True
```

`Path("data.txt")` is not absolute, and `resolve()` completes it from `Path.cwd()` — the current directory. If a file must lie next to the program, the path is built from `__file__` (the script's own file): `Path(__file__).resolve().parent / "data.txt"` does not depend on the place of launch. For user files the path usually arrives as a parameter rather than being hard-coded.

## When to use what

| Task | Format or tool | Why |
|---|---|---|
| exchange structures between programs | JSON | keeps nesting and types |
| a table for Excel and accounting | CSV | opens everywhere; no types |
| application settings | TOML | human-readable, has types |
| a short file as a whole | `Path.read_text` / `write_text` | one line |
| a large file | `open` + `for line in f` | does not load everything into memory |
| binary data (images) | `open(..., "rb")` | `bytes` without an encoding |
| a write that must not be corrupted | a temporary file + `os.replace` | atomic replacement |

Comparison with other languages: `pathlib.Path` combines what in C# is spread across `Path`, `File` and `Directory`; the JSON module corresponds to `System.Text.Json` and `JSON.parse` in JavaScript. The difference: `json.loads` returns ordinary `dict`s and `list`s rather than typed objects — checking the shape of data must be done separately.

## Try it yourself

1. What does `print(loaded[0]["paid"] is True)` print, and why would such a comparison not work from CSV?
2. What happens if `orders.csv` is opened in `"w"` mode instead of `"r"`?
3. How to write `datetime.now()` to JSON?
4. Why is the temporary file in `write_atomic` created in the same directory rather than in `/tmp`?

<details>
<summary>Answers</summary>

1. `True`: JSON stores booleans. From CSV the string `'True'` is read, so `r["paid"] is True` would give `False`; compare with a string or convert.
2. The file is emptied at once on opening: the `"w"` mode truncates content. The data disappears before the program writes anything.
3. Convert to a string: `json.dumps({"at": datetime.now().isoformat()})` or pass `default=str`.
4. `os.replace` is atomic only within one file system; a temporary file in another directory could land on another disk, and the replacement would turn into copying.

</details>

## Common mistakes

- `open` without `with` and without `encoding`.
- Mode `"w"` instead of `"a"` — the file gets truncated.
- `f.read()` of a gigabyte file.
- Joining paths as strings (`dir + "/" + name`) instead of `pathlib`.
- `csv` without `newline=""`; numbers from CSV without conversion.

## Summary

- Files are opened through `with` and the encoding is stated explicitly (`encoding="utf-8"`); the `"w"` mode empties the file.
- `pathlib.Path` builds paths with the `/` operator; short files are read through `read_text`, large ones line by line.
- JSON keeps structure and types, CSV is a flat table without types, TOML is settings with types.
- A write that must not be corrupted is done through a temporary file and `os.replace`.
- Types without a JSON representation (sets, dates) are converted by hand.

**Next:** data is now saved and read, but how to make sure the code works correctly after each change? The [next module](../12-testing-pytest/basics.en.md) introduces automated tests with pytest.

## Related materials

- [Advanced theory](advanced.en.md): binary data, temporary files, atomic writes
- [C#: files and streams](../../../csharp/modules/12b-files-and-streams/basics.en.md)

## Sources

- [Python Tutorial: Reading and Writing Files](https://docs.python.org/3/tutorial/inputoutput.html#reading-and-writing-files)
- [open()](https://docs.python.org/3/library/functions.html#open)
- [pathlib](https://docs.python.org/3/library/pathlib.html)
- [json](https://docs.python.org/3/library/json.html)
- [csv](https://docs.python.org/3/library/csv.html)
- [PEP 686: Make UTF-8 mode default](https://peps.python.org/pep-0686/)
