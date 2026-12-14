---
title: "Exercises: files and paths"
lang: en
track: application-security
kind: module
doc: exercises
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: files and paths

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 A path inside the root

**Task:** write `safe_path(name)` for the root `/srv/files`; leaving it gives `None`. Treat paths as strings with `posixpath`.

**Expected result:**

```text
/srv/files/a.txt
None
None
None
```

<details><summary>Hint</summary>

`normpath` after `join`, then compare with the root and the separator.

</details>

<details><summary>Solution</summary>

```python
import posixpath

ROOT = "/srv/files"

def safe_path(name):
    full = posixpath.normpath(posixpath.join(ROOT, name))
    return full if full.startswith(ROOT + "/") else None

for name in ["a.txt", "../secret", "/etc/passwd", "../files-old/x"]:
    print(safe_path(name))
```

For a real file system use `Path.resolve()` so that links are resolved too.

</details>

## 2. 🟡 Type by signature

**Task:** detect `png`, `jpg` or `pdf` from the first bytes, otherwise `None`.

**Expected result:**

```text
png jpg pdf None
```

<details><summary>Hint</summary>

`bytes.startswith`.

</details>

<details><summary>Solution</summary>

```python
SIGNATURES = {b"\x89PNG\r\n\x1a\n": "png", b"\xff\xd8\xff": "jpg", b"%PDF-": "pdf"}

def detect(data):
    return next((kind for magic, kind in SIGNATURES.items() if data.startswith(magic)), None)

print(detect(b"\x89PNG\r\n\x1a\n..."), detect(b"\xff\xd8\xff\xe0"), detect(b"%PDF-1.7"), detect(b"<?php"))
```

A signature stops crude deception, but a file can be a valid image and something else at once.

</details>

## 3. 🟡 Checking an archive

**Task:** before extracting a ZIP reject entries that leave the directory and a total volume over 1000 bytes.

**Expected result:**

```text
ok
bad path: ../x
too big
```

<details><summary>Hint</summary>

`ZipInfo.filename` and `ZipInfo.file_size`.

</details>

<details><summary>Solution</summary>

```python
import io, posixpath, zipfile

def check(data, limit=1000):
    total = 0
    with zipfile.ZipFile(io.BytesIO(data)) as z:
        for info in z.infolist():
            name = posixpath.normpath(info.filename)
            if name.startswith(("..", "/")):
                return f"bad path: {info.filename}"
            total += info.file_size
    return "ok" if total <= limit else "too big"

def make(name, size):
    b = io.BytesIO()
    with zipfile.ZipFile(b, "w") as z:
        z.writestr(name, "x" * size)
    return b.getvalue()

print(check(make("a.txt", 10)))
print(check(make("../x", 1)))
print(check(make("big", 5000)))
```

`file_size` comes from the header; during extraction still count the real bytes.

</details>

## 4. 🔴 Unpacking with a count

**Task:** read a stream in blocks and stop once more than the limit has been read.

**Expected result:**

```text
800
limit exceeded
```

<details><summary>Hint</summary>

`iter(lambda: stream.read(n), b"")`.

</details>

<details><summary>Solution</summary>

```python
import io

def copy_limited(src, limit, block=64):
    total = 0
    for chunk in iter(lambda: src.read(block), b""):
        total += len(chunk)
        if total > limit:
            raise ValueError("limit exceeded")
    return total

print(copy_limited(io.BytesIO(b"x" * 800), 1000))
try:
    copy_limited(io.BytesIO(b"x" * 5000), 1000)
except ValueError as e:
    print(e)
```

A check inside the loop stops the work at once, without waiting for the end of the stream.

</details>
