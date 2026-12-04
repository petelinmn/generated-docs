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
updated: 2026-12-04
---

# Files and I/O: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [06 · Exceptions and context managers](../06-exceptions-and-context-managers/basics.en.md#with-and-files). The examples were run on Python 3.15.2.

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

## Common mistakes

- `open` without `with` and without `encoding`.
- Mode `"w"` instead of `"a"` — the file gets truncated.
- `f.read()` of a gigabyte file.
- Joining paths as strings (`dir + "/" + name`) instead of `pathlib`.
- `csv` without `newline=""`; numbers from CSV without conversion.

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
