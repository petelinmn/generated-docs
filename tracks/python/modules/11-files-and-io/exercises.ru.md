---
title: "Упражнения: Файлы и ввод-вывод"
lang: ru
track: python
kind: module
doc: exercises
slug: 11-files-and-io
part: 2
tags: [files,io,pathlib,json,csv,encoding,serialization]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Упражнения: Файлы и ввод-вывод

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Статистика файла

**Задача:** функция `stats(path)` возвращает число строк, слов и символов текстового файла, читая его построчно.

**Ожидаемый результат:** `{'lines': 3, 'words': 7, 'chars': 34}`.

<details><summary>Подсказка</summary>

`for line in f`, счётчики увеличиваются в цикле.

</details>

<details><summary>Решение</summary>

```python
from pathlib import Path


def stats(path: Path) -> dict[str, int]:
    lines = words = chars = 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            lines += 1
            words += len(line.split())
            chars += len(line)
    return {"lines": lines, "words": words, "chars": chars}


Path("poem.txt").write_text("roses are red\nviolets are blue\nhi\n", encoding="utf-8")
print(stats(Path("poem.txt")))
```

```text
{'lines': 3, 'words': 7, 'chars': 34}
```

</details>

## 2. 🟡 CSV → JSON

**Задача:** преобразуйте CSV с заказами в JSON: суммы по клиентам, числа — как числа, результат отсортирован по убыванию суммы; функции работают с файловыми объектами, тест — через `io.StringIO`.

**Ожидаемый результат:** `[{"customer": "bob", "total": 45.5}, {"customer": "ann", "total": 30.0}]`.

<details><summary>Подсказка</summary>

`csv.DictReader(f)`, `defaultdict(float)`, `json.dump(..., out)`.

</details>

<details><summary>Решение</summary>

```python
import csv
import io
import json
from collections import defaultdict
from typing import TextIO


def totals(src: TextIO, out: TextIO) -> None:
    sums: defaultdict[str, float] = defaultdict(float)
    for row in csv.DictReader(src):
        sums[row["customer"]] += float(row["amount"])
    result = [{"customer": c, "total": t} for c, t in sorted(sums.items(), key=lambda kv: -kv[1])]
    json.dump(result, out)


src = io.StringIO("customer,amount\nann,10\nbob,40.5\nann,20\nbob,5\n")
out = io.StringIO()
totals(src, out)
print(out.getvalue())
```

```text
[{"customer": "bob", "total": 45.5}, {"customer": "ann", "total": 30.0}]
```

</details>

## 3. 🟡 Поиск дубликатов

**Задача:** найдите файлы с одинаковым содержимым в дереве каталогов: группировка по размеру, затем по SHA-256 (чтение блоками).

**Ожидаемый результат:** `[['a/one.txt', 'b/copy.txt']]`.

<details><summary>Подсказка</summary>

`defaultdict(list)` по `stat().st_size`, затем `hashlib.file_digest`.

</details>

<details><summary>Решение</summary>

```python
import hashlib
from collections import defaultdict
from pathlib import Path


def duplicates(root: Path) -> list[list[str]]:
    by_size: defaultdict[int, list[Path]] = defaultdict(list)
    for p in root.rglob("*"):
        if p.is_file():
            by_size[p.stat().st_size].append(p)
    groups = []
    for same_size in by_size.values():
        if len(same_size) < 2:
            continue
        by_hash: defaultdict[str, list[str]] = defaultdict(list)
        for p in same_size:
            with open(p, "rb") as f:
                by_hash[hashlib.file_digest(f, "sha256").hexdigest()].append(p.relative_to(root).as_posix())
        groups += [sorted(g) for g in by_hash.values() if len(g) > 1]
    return sorted(groups)


for name, text in {"a/one.txt": "same", "b/copy.txt": "same", "b/other.txt": "diff", "c/x.txt": "longer text"}.items():
    path = Path("tree") / name
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(text, encoding="utf-8")
print(duplicates(Path("tree")))
```

```text
[['a/one.txt', 'b/copy.txt']]
```

</details>

## 4. 🔴 Безопасное сохранение состояния

**Задача:** класс `JsonStore(path)`: `load()` возвращает словарь (пустой, если файла нет), `save(data)` пишет атомарно; путь к ключу в `get_file(name)` не должен выходить за пределы каталога хранилища.

**Ожидаемый результат:** `{}`, `{'runs': 1}`, `{'runs': 2}`, `ValueError: unsafe name: '../etc/passwd'`.

<details><summary>Подсказка</summary>

`os.replace`; для проверки — `(base / name).resolve().is_relative_to(base.resolve())`.

</details>

<details><summary>Решение</summary>

```python
import json
import os
import tempfile
from pathlib import Path


class JsonStore:
    def __init__(self, base: Path) -> None:
        self.base = base
        base.mkdir(parents=True, exist_ok=True)
        self.path = base / "state.json"

    def load(self) -> dict:
        try:
            return json.loads(self.path.read_text(encoding="utf-8"))
        except FileNotFoundError:
            return {}

    def save(self, data: dict) -> None:
        fd, tmp = tempfile.mkstemp(dir=self.base, suffix=".tmp")
        try:
            with os.fdopen(fd, "w", encoding="utf-8") as f:
                json.dump(data, f)
            os.replace(tmp, self.path)
        except BaseException:
            os.unlink(tmp)
            raise

    def get_file(self, name: str) -> Path:
        target = (self.base / name).resolve()
        if not target.is_relative_to(self.base.resolve()):
            raise ValueError(f"unsafe name: {name!r}")
        return target


store = JsonStore(Path("store"))
print(store.load())
for _ in range(2):
    data = store.load()
    data["runs"] = data.get("runs", 0) + 1
    store.save(data)
    print(store.load())
try:
    store.get_file("../etc/passwd")
except ValueError as e:
    print("ValueError:", e)
```

```text
{}
{'runs': 1}
{'runs': 2}
ValueError: unsafe name: '../etc/passwd'
```

</details>
