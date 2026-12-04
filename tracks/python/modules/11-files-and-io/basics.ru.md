---
title: "Файлы и ввод-вывод: базовая теория"
lang: ru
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

# Файлы и ввод-вывод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/basics.ru.md#with-и-файлы). Примеры запускались на Python 3.15.2.

## open и режимы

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

| Режим | Значит |
|---|---|
| `"r"` | чтение (по умолчанию); файла нет — `FileNotFoundError` |
| `"w"` | запись: создать или **очистить** |
| `"a"` | дописывать в конец |
| `"x"` | создать; если файл есть — `FileExistsError` |
| `"+"` | добавить к режиму чтение и запись (`"r+"`, `"w+"`) |
| `"b"` | бинарный режим (`"rb"`, `"wb"`) — `bytes` вместо `str` |

`print(..., file=f)` пишет в файл с переводом строки.

## Способы чтения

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

| Метод | Результат |
|---|---|
| `f.read()` | весь файл одной строкой |
| `f.readline()` | одна строка с `\n` |
| `f.readlines()` | список строк |
| `for line in f` | лениво, строка за строкой — лучший вариант для больших файлов |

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

| Операция | `pathlib` |
|---|---|
| Склейка | `base / "src" / "app.py"` |
| Части | `.name`, `.stem`, `.suffix`, `.parent` |
| Проверки | `.exists()`, `.is_file()`, `.is_dir()` |
| Чтение и запись целиком | `.read_text()`, `.write_text()`, `.read_bytes()`, `.write_bytes()` |
| Каталоги | `.mkdir(parents=True, exist_ok=True)`, `.iterdir()`, `.glob()`, `.rglob()` |
| Удаление | `.unlink(missing_ok=True)`, `.rmdir()` |

`pathlib` работает одинаково на Windows и Linux; `.as_posix()` даёт путь с `/`.

## Обход каталогов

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
| `dict` | объект |
| `list`, `tuple` | массив |
| `str` | строка |
| `int`, `float` | число |
| `True`/`False`/`None` | `true`/`false`/`null` |

`ensure_ascii=False` сохраняет кириллицу как есть, `indent=2` — форматирует. `json.dump`/`json.load` работают с файлами, `dumps`/`loads` — со строками.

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

`DictWriter`/`DictReader` работают со словарями; запятая внутри значения автоматически взята в кавычки. Все значения при чтении — строки, числа преобразуйте сами. `newline=""` обязателен.

## Кодировки

Файл хранит байты, а текстовый режим декодирует их в `str` по кодировке. Если кодировка не та:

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

Кодировка по умолчанию зависит от версии Python: до 3.15 она бралась из локали системы, в 3.15 по умолчанию включён режим UTF-8 (PEP 686). На Windows с русской локалью:

```console
$ py -3.14 -c "import locale; print(locale.getpreferredencoding(False), open('x.txt', 'w').encoding)"
cp1251 cp1251
$ py -3.15 -c "import locale, sys; print(locale.getpreferredencoding(False), open('x.txt', 'w').encoding, sys.flags.utf8_mode)"
utf-8 utf-8 1
```

Поэтому всегда указывайте `encoding="utf-8"` — код будет вести себя одинаково везде.

## Стандартный ввод и вывод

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

`sys.stdin`, `sys.stdout`, `sys.stderr` — тоже файловые объекты. Диагностику пишите в `stderr`, данные — в `stdout`: так программу удобно соединять с другими через конвейер.

## Частые ошибки

- `open` без `with` и без `encoding`.
- Режим `"w"` вместо `"a"` — файл очищается.
- `f.read()` гигабайтного файла.
- Склейка путей строками (`dir + "/" + name`) вместо `pathlib`.
- `csv` без `newline=""`; числа из CSV без преобразования.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): бинарные данные, временные файлы, атомарная запись
- [C#: файлы и потоки](../../../csharp/modules/12b-files-and-streams/basics.ru.md)

## Источники

- [Python Tutorial: Reading and Writing Files](https://docs.python.org/3/tutorial/inputoutput.html#reading-and-writing-files)
- [open()](https://docs.python.org/3/library/functions.html#open)
- [pathlib](https://docs.python.org/3/library/pathlib.html)
- [json](https://docs.python.org/3/library/json.html)
- [csv](https://docs.python.org/3/library/csv.html)
- [PEP 686: Make UTF-8 mode default](https://peps.python.org/pep-0686/)
