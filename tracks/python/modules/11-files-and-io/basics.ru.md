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
updated: 2026-12-24
---

# Файлы и ввод-вывод: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Исключения и контекстные менеджеры](../06-exceptions-and-context-managers/basics.ru.md#with-и-файлы), [02 · Типы и структуры данных](../02-types-and-data-structures/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Данные магазина до сих пор жили в переменных и исчезали при завершении программы. Заказы нужно сохранять на диск, отдавать бухгалтерии в таблице, читать настройки из файла. Модуль объясняет, как программа работает с файлами: открывает и закрывает их, читает и пишет текст и байты, строит пути, преобразует структуры данных в JSON и CSV и учитывает кодировки.

К концу модуля читатель умеет:

- открывать файлы через `with` в нужном режиме и читать их целиком или построчно;
- работать с путями через `pathlib.Path` и обходить каталоги;
- сохранять и загружать данные в JSON, CSV и TOML;
- объяснять, зачем указывать кодировку, и записывать файл так, чтобы сбой не оставил половину данных.

## Как программа работает с файлом

Аналогия: файл — папка в архиве. Чтобы с ней работать, нужно её **открыть** (взять на стол), прочитать или внести записи и обязательно **закрыть** (вернуть), иначе другие не смогут ею пользоваться, а внесённое может остаться на столе и не попасть в архив. `with` — служба, которая гарантированно возвращает папку, даже если по дороге случилась ошибка.

```mermaid
flowchart LR
    P["программа"] -->|open| O["файловый объект"]
    O -->|read / write| D["данные: str или bytes"]
    D -->|json / csv| S["структуры: dict, list"]
    O -->|close| X["диск"]
```

Определения:

- **Файловый объект** — то, что возвращает `open`: источник или приёмник данных с методами `read`, `write`, `readline`.
- **Кодировка (encoding)** — правило превращения символов в байты (UTF-8, cp1251). Диск хранит байты, а не буквы.
- **Сериализация** — превращение структуры данных в текст или байты для хранения и обратно (JSON, CSV).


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

## Сценарий: выгрузка заказов для бухгалтерии

Задача: сохранить заказы в JSON (для обмена между программами), в CSV (для таблицы), прочитать обратно и убедиться, что данные не потерялись.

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

### Разбор

- Путь собирается оператором `/`: `work / "orders.json"` — объект `Path`, независимый от разделителя `\` или `/` операционной системы. У `Path` есть `read_text`/`write_text` для коротких файлов; для больших используют `open` и построчное чтение.
- JSON сохраняет структуру и типы: после загрузки `loaded == orders`, а `paid` остался `bool`. `ensure_ascii=False` оставляет кириллицу читаемой, а не заменяет её на `\u0410`.
- CSV — плоская таблица **без типов**: после чтения все значения — строки, в том числе `'28.0'` и `'True'`. Поэтому перед суммированием нужно `float(...)`, а булево сравнивать как строку. Если типы важны, нужен JSON.
- `newline=""` при работе с `csv` обязателен: иначе на Windows появятся лишние пустые строки.
- Во всех вызовах явно указано `encoding="utf-8"`. Без этого Python возьмёт кодировку системы (на Windows часто cp1251), и файл, записанный на одном компьютере, не прочитается на другом.

## Чтение настроек: TOML

Для файлов настроек стандартная библиотека читает TOML — формат с разделами и типами:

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

Числа и списки сохраняют типы (в отличие от CSV). `tomllib` только читает; для записи нужна сторонняя библиотека. Файл читают через `tomllib.load(f)` с файлом, открытым в режиме `"rb"`.

## Безопасная запись: сначала временный файл

Если программа упадёт или отключится питание в момент записи, в файле останется половина данных. Надёжный приём — записать новый вариант во временный файл рядом и подменить им старый одной атомарной операцией:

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

`os.replace` заменяет файл целиком: читатель увидит либо старое содержимое, либо новое, но не обрывок. Временный файл исчез после замены.

## Ошибки при работе с файлами и данными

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

Три частые причины: некорректный JSON (`JSONDecodeError` знает строку и позицию), отсутствующий файл (`FileNotFoundError`) и тип, у которого нет JSON-представления (множество, `datetime`, `Decimal`): такие значения перед записью преобразуют вручную — например, `sorted(s)` или `isoformat()`.

## Относительные пути и текущий каталог

Путь `"data.txt"` без каталога считается относительным: он отсчитывается от **текущего каталога процесса**, а не от места, где лежит скрипт. Если запустить ту же программу из другой папки, она будет искать файл в другом месте и не найдёт его.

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

`Path("data.txt")` не абсолютный, а `resolve()` достраивает его от `Path.cwd()` — текущего каталога. Если файл должен лежать рядом с программой, путь строят от `__file__` (файл самого скрипта): `Path(__file__).resolve().parent / "data.txt"` не зависит от места запуска. Для пользовательских файлов путь обычно приходит параметром, а не зашит в код.

## Когда что использовать

| Задача | Формат или инструмент | Почему |
|---|---|---|
| обмен структурами между программами | JSON | сохраняет вложенность и типы |
| таблица для Excel и бухгалтерии | CSV | открывается везде; типов нет |
| настройки приложения | TOML | читается человеком, есть типы |
| короткий файл целиком | `Path.read_text` / `write_text` | одна строка |
| большой файл | `open` + `for line in f` | не грузит всё в память |
| бинарные данные (картинки) | `open(..., "rb")` | `bytes` без кодировки |
| запись, которую нельзя испортить | временный файл + `os.replace` | атомарная подмена |

Сравнение с другими языками: `pathlib.Path` объединяет то, что в C# разнесено по `Path`, `File` и `Directory`; JSON-модуль соответствует `System.Text.Json` и `JSON.parse` в JavaScript. Отличие: `json.loads` возвращает обычные `dict` и `list`, а не типизированные объекты — проверку формы данных нужно делать отдельно.

## Попробуйте сами

1. Что напечатает `print(loaded[0]["paid"] is True)` и почему из CSV такое сравнение не сработало бы?
2. Что произойдёт, если открыть `orders.csv` в режиме `"w"` вместо `"r"`?
3. Как записать `datetime.now()` в JSON?
4. Зачем в `write_atomic` временный файл создаётся в том же каталоге, а не в `/tmp`?

<details>
<summary>Ответы</summary>

1. `True`: JSON хранит булевы значения. Из CSV читается строка `'True'`, поэтому `r["paid"] is True` дало бы `False`; нужно сравнивать со строкой или преобразовывать.
2. Файл будет очищен сразу при открытии: режим `"w"` обрезает содержимое. Данные пропадут до того, как программа что-либо запишет.
3. Преобразовать в строку: `json.dumps({"at": datetime.now().isoformat()})` или передать `default=str`.
4. `os.replace` атомарна только в пределах одной файловой системы; временный файл в другом каталоге мог бы оказаться на другом диске, и замена превратилась бы в копирование.

</details>

## Частые ошибки

- `open` без `with` и без `encoding`.
- Режим `"w"` вместо `"a"` — файл очищается.
- `f.read()` гигабайтного файла.
- Склейка путей строками (`dir + "/" + name`) вместо `pathlib`.
- `csv` без `newline=""`; числа из CSV без преобразования.

## Итоги

- Файлы открывают через `with` и явно указывают кодировку (`encoding="utf-8"`); режим `"w"` очищает файл.
- `pathlib.Path` строит пути оператором `/`; короткие файлы читают через `read_text`, большие — построчно.
- JSON сохраняет структуру и типы, CSV — плоская таблица без типов, TOML — настройки с типами.
- Запись, которую нельзя испортить, делают через временный файл и `os.replace`.
- Типы без JSON-представления (множества, даты) преобразуют вручную.

**Дальше:** данные теперь сохраняются и читаются, но как убедиться, что код работает правильно после каждого изменения? [Следующий модуль](../12-testing-pytest/basics.ru.md) вводит автоматические тесты с pytest.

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
