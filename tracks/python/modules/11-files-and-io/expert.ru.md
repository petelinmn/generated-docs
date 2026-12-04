---
title: "Файлы и ввод-вывод: экспертная теория"
lang: ru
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

# Файлы и ввод-вывод: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2.

## Справочник

| Параметр `open` | Значение по умолчанию | Назначение |
|---|---|---|
| `mode` | `"r"` | режим (`r`, `w`, `a`, `x`, `+`, `b`, `t`) |
| `buffering` | `-1` | `0` — без буфера (только `b`), `1` — построчно (только текст), `>1` — размер буфера |
| `encoding` | UTF-8 в 3.15+ (режим UTF-8), раньше — из локали | кодировка текста |
| `errors` | `"strict"` | `ignore`, `replace`, `backslashreplace`, `surrogateescape` |
| `newline` | `None` | `None` — универсальные переводы строк; `""` — без преобразования; `"\n"`/`"\r\n"` — при записи |
| `closefd`, `opener` | `True`, `None` | для работы с готовыми дескрипторами |

| Модуль | Назначение |
|---|---|
| `os`, `os.path` | низкоуровневые операции, `os.scandir`, `os.stat`, `os.environ` |
| `pathlib` | объектные пути |
| `shutil`, `tempfile`, `glob`, `fnmatch` | копирование, временные файлы, шаблоны |
| `json`, `csv`, `tomllib`, `configparser` | форматы |
| `pickle`, `shelve`, `marshal` | сериализация объектов Python |
| `gzip`, `bz2`, `lzma`, `zipfile`, `tarfile`, `zstd` (3.14+, `compression.zstd`) | сжатие и архивы |
| `mmap`, `struct`, `array` | бинарные данные |

## Внутреннее устройство

Файловый объект — стек из трёх слоёв:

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

- `FileIO` (raw) — системные вызовы `read`/`write`.
- `BufferedWriter`/`BufferedReader` — буфер (обычно 8–128 КБ), сокращает число системных вызовов.
- `TextIOWrapper` — кодирование, декодирование и переводы строк.

Данные попадают на диск при `flush()`, `close()` или заполнении буфера; гарантию записи на носитель даёт только `os.fsync`.

**Универсальные переводы строк**:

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

**Отображение файла в память** (`mmap`) позволяет работать с файлом как с `bytes` без чтения целиком:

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

## Подвохи

### Незакрытый файл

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

В CPython файл закроется при сборке мусора (подсчёт ссылок), но это деталь реализации: в PyPy или при циклических ссылках данные могут не записаться. Если включить показ `ResourceWarning` (`-W default` или `warnings.simplefilter`), Python предупредит о незакрытом файле. Используйте `with`.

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

### Режим x для «создать один раз»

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

### pickle выполняет код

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

### Подвохи pathlib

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

Абсолютный путь справа «обнуляет» левую часть — проверяйте пользовательский ввод (`resolve()` и `is_relative_to(base)`), иначе возможен выход за пределы каталога (path traversal).

## Компромиссы и альтернативы

- **JSON или pickle**: JSON безопасен и переносим между языками; pickle сохраняет любые объекты Python, но небезопасен и привязан к версиям классов.
- **CSV или Parquet**: CSV читается человеком и Excel; Parquet типизирован, сжат и в разы быстрее для аналитики (pandas/polars).
- **`pathlib` или `os.path`**: `pathlib` удобнее; `os.path`/`os.scandir` немного быстрее при обходе огромных деревьев.
- **Синхронный ввод-вывод или асинхронный**: файловые операции в asyncio блокируют цикл событий — используйте `asyncio.to_thread` или `aiofiles` ([14 · Asyncio](../14-asyncio/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Почему нужно всегда указывать `encoding` в `open`?</summary>

До Python 3.15 кодировка по умолчанию зависела от локали (на Windows — часто `cp1251`/`cp1252`), и один и тот же код по-разному читал файлы на разных машинах. В 3.15 по умолчанию включён режим UTF-8 (PEP 686), но явный `encoding="utf-8"` остаётся лучшей практикой.

→ [basics](basics.ru.md#кодировки)

</details>

<details><summary>2. Чем режим `"w"` отличается от `"a"` и `"x"`?</summary>

`w` — создать или очистить; `a` — дописывать в конец; `x` — создать, а если файл есть — `FileExistsError`.

→ [basics](basics.ru.md#open-и-режимы)

</details>

<details><summary>3. Как читать файл на 10 ГБ?</summary>

Построчно (`for line in f`) для текста или блоками `f.read(n)` для бинарных данных — память не зависит от размера файла. `read()` и `readlines()` загружают всё.

→ [advanced](advanced.ru.md#большие-файлы)

</details>

<details><summary>4. Зачем `newline=""` при работе с `csv`?</summary>

Модуль `csv` сам управляет переводами строк; без `newline=""` на Windows появятся пустые строки, а поля с переносами внутри кавычек прочитаются неправильно.

→ [basics](basics.ru.md#csv)

</details>

<details><summary>5. Что делает `with` при работе с файлами?</summary>

Гарантирует `close()` (а значит и сброс буфера) при выходе из блока, в том числе при исключении.

→ [basics](basics.ru.md#open-и-режимы)

</details>

<details><summary>6. Как атомарно записать файл?</summary>

Записать во временный файл в том же каталоге, `flush` + `os.fsync`, затем `os.replace(tmp, target)` — читатели видят либо старую, либо новую версию.

→ [advanced](advanced.ru.md#атомарная-запись)

</details>

<details><summary>7. Чем текстовый режим отличается от бинарного?</summary>

Текстовый декодирует байты в `str` и преобразует переводы строк; бинарный (`"b"`) возвращает `bytes` как есть.

→ [advanced](advanced.ru.md#бинарные-файлы)

</details>

<details><summary>8. Почему `pickle` опасен?</summary>

`pickle.loads` может выполнить произвольный код через `__reduce__`; данные из недоверенного источника им открывать нельзя — используйте JSON.

→ [expert](expert.ru.md#pickle-выполняет-код)

</details>

<details><summary>9. Какие слои у файлового объекта?</summary>

`TextIOWrapper` (декодирование) → `BufferedWriter/Reader` (буфер) → `FileIO` (системные вызовы).

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>10. Почему `Path("/etc") / "/tmp"` даёт `/tmp`?</summary>

Абсолютная часть пути сбрасывает всё, что было до неё; это частая уязвимость при склейке пути с пользовательским вводом.

→ [expert](expert.ru.md#подвохи-pathlib)

</details>

<details><summary>11. Что такое BOM и как его убрать?</summary>

Метка порядка байтов `\ufeff` в начале файла (её пишет Excel). Чтение с `encoding="utf-8-sig"` её удаляет.

→ [expert](expert.ru.md#bom)

</details>

<details><summary>12. Как сериализовать в JSON дату или dataclass?</summary>

`json.dumps(obj, default=func)` — функция превращает неподдерживаемый объект в поддерживаемый; для dataclass — `dataclasses.asdict`.

→ [advanced](advanced.ru.md#json-со-своими-типами)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [C#: файлы и потоки](../../../csharp/modules/12b-files-and-streams/overview.ru.md)
- [Linux: файловая система](../../../linux/overview.ru.md)

## Источники

- [io: Class hierarchy](https://docs.python.org/3/library/io.html#class-hierarchy)
- [io: Text Encoding (UTF-8 mode)](https://docs.python.org/3/library/io.html#text-encoding)
- [pickle: Security warning](https://docs.python.org/3/library/pickle.html)
- [mmap](https://docs.python.org/3/library/mmap.html)
- [pathlib: PurePath](https://docs.python.org/3/library/pathlib.html#pathlib.PurePath)
- [codecs: utf-8-sig](https://docs.python.org/3/library/codecs.html#module-encodings.utf_8_sig)
