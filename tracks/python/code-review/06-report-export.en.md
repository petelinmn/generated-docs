---
title: "06 · Exporting a report to a file"
lang: en
track: python
kind: code-review
doc: task
slug: 06-report-export
part: 2
tags: [code-review]
versions: "Python 3.12+"
status: draft
updated: 2026-12-16
---


# 06 · Exporting a report to a file 🟡

🌐 [Русский](06-report-export.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A user downloads a report and chooses the file name. Requirements:

- The file is created only inside the `base` folder.
- `rows` may be a generator (rows are read from a database).
- The function returns the number of rows written.
- Another process must not see a half-written file; on error the old report stays intact.

## Code

`report_export.py`:

```python
import os
from collections.abc import Iterable


def export_report(base: str, name: str, rows: Iterable[list[str]]) -> int:
    path = os.path.join(base, name)
    if not path.startswith(base):
        raise ValueError("invalid name")

    with open(path, "w", encoding="utf-8") as file:
        for row in rows:
            file.write(";".join(row) + "\n")

    return len(list(rows))
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker and 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 7 · blocker · path traversal**

`os.path.join` keeps `..`: `reports/../evil.csv` starts with `reports`. The user writes a file anywhere; an absolute name discards `base` altogether. Normalise the path (`resolve()`) and check `is_relative_to`.

**PR comment:** "Blocker: `../` escapes the reports folder"

</details>

<details><summary>Problem 2</summary>

**Line 10 · important · writing straight into the final file**

Mode `"w"` truncates the file at once. A reader sees half a report, and if the generator fails the old report is already gone. Write to a temporary file in the same folder and rename it with `os.replace`.

**PR comment:** "Write to a temp file and `os.replace`"

</details>

<details><summary>Problem 3</summary>

**Line 12 · important · values are not escaped**

A delimiter, quote or line break inside a value breaks the columns. Use `csv.writer(..., delimiter=";")`.

**PR comment:** "Without `csv.writer` values with `;` shift columns"

</details>

<details><summary>Problem 4</summary>

**Line 14 · important · the generator is already exhausted**

`rows` was consumed by the loop and the second pass is empty: for a generator the function always returns `0`. Count rows while writing.

**PR comment:** "For a generator this is always 0, count in the loop"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 10.** `with` is enough here: the file is closed even on an exception. No separate `try/finally` for `close()` is needed.

</details>

<details><summary>Comments that do not count</summary>

If the report is opened in Excel, values starting with `=`, `+`, `-`, `@` may run as formulas (CSV injection): ask who will open the file.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/report_export.py](code/fixed/report_export.py), [code/tests/test_report_export.py](code/tests/test_report_export.py).

```bash
cd tracks/python/code-review/code
python -m pytest tests/test_report_export.py
```

</details>

<details><summary>Related materials</summary>

- [Files and I/O](../modules/11-files-and-io/overview.en.md)
- [Iterators and generators](../modules/07-iterators-and-generators/overview.en.md)

</details>

<details><summary>Sources</summary>

- [pathlib.PurePath.is_relative_to](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath.is_relative_to)
- [os.replace](https://docs.python.org/3/library/os.html#os.replace)

</details>
