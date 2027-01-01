---
title: "09 · Файлы: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Файлы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Устройство `.npy`

```python
import numpy as np

np.save("a.npy", np.arange(6, dtype=np.int16).reshape(2, 3))
with open("a.npy", "rb") as file:
    print(np.lib.format.read_magic(file))
    print(np.lib.format.read_array_header_1_0(file))
    print(file.tell(), len(file.read()))
```

```text
(1, 0)
((2, 3), False, dtype('int16'))
128 12
```

Файл начинается с подписи `\x93NUMPY` и версии формата, дальше — длина заголовка и сам заголовок: текст словаря Python с полями `descr`, `fortran_order`, `shape`. Он дополнен пробелами, чтобы данные начинались с позиции, кратной 64: так их удобно отображать в память. После 128 байт заголовка идут 12 байт данных: 6 чисел по 2 байта.

`.npz` — обычный ZIP с файлами `имя.npy` внутри, его открывает любой архиватор.

## Справочник

| Функция | Назначение | Важные параметры |
|---|---|---|
| `save`, `load` | один массив | `allow_pickle`, `mmap_mode` |
| `savez`, `savez_compressed` | архив | имена — именованные аргументы |
| `loadtxt` | ровный текст | `dtype`, `delimiter`, `skiprows`, `usecols`, `max_rows`, `converters`, `quotechar`, `ndmin`, `unpack` |
| `genfromtxt` | текст с пропусками | `names`, `missing_values`, `filling_values`, `skip_header`, `skip_footer` |
| `savetxt` | запись текста | `fmt`, `delimiter`, `header`, `footer`, `comments` |
| `fromfile`, `tofile` | сырые байты | `dtype`, `count`, `offset` |
| `frombuffer`, `tobytes` | байты в памяти | `dtype`, `count`, `offset` |
| `memmap`, `lib.format.open_memmap` | отображение файла | `mode`, `shape`, `offset` |
| `fromregex` | разбор по регулярному выражению | `regexp`, `dtype` |
| `array2string`, `set_printoptions` | вид при печати | `precision`, `suppress`, `threshold` |

## Безопасность: pickle

```python
import numpy as np

mixed = np.array([{"name": "tea"}, None], dtype=object)
np.save("mixed.npy", mixed)
try:
    np.load("mixed.npy")
except ValueError as error:
    print(error)
try:
    np.save("safe.npy", mixed, allow_pickle=False)
except ValueError as error:
    print(error)
```

```text
Object arrays cannot be loaded when allow_pickle=False
Object arrays cannot be saved when allow_pickle=False
```

Массив объектов хранится через `pickle`, а он при чтении может выполнить произвольный код. Поэтому `load` по умолчанию отказывает. `allow_pickle=True` допустим только для своих файлов. При записи полезно ставить `allow_pickle=False`: ошибка появится сразу, а не у читателя.

## Надёжная запись

```python
import os
from pathlib import Path

import numpy as np

def save_atomic(path, array):
    path = Path(path)
    temporary = path.with_suffix(".tmp")
    with open(temporary, "wb") as file:            # a file object: no extension is added
        np.save(file, array)
        file.flush()
        os.fsync(file.fileno())
    os.replace(temporary, path)                    # the reader sees the old or the new file

save_atomic("stock.npy", np.array([5, 0, 7]))
print(np.load("stock.npy"), Path("stock.tmp").exists())
```

```text
[5 0 7] False
```

Если программа упадёт посередине, останется прежний файл. Временный файл обязан лежать на том же диске, иначе замена не атомарна.

## Подвохи

```python
from io import StringIO
from pathlib import Path

import numpy as np

np.save("report", np.arange(3))                    # the extension is added
print(Path("report.npy").exists(), Path("report").exists())

print(np.loadtxt(StringIO("1 2 3")).shape, np.loadtxt(StringIO("1 2 3"), ndmin=2).shape)
print(np.loadtxt(StringIO("9007199254740993")).astype(np.int64))
print(np.loadtxt(StringIO("9007199254740993"), dtype=np.int64))

np.savez("two.npz", np.arange(2), np.arange(3))
with np.load("two.npz") as archive:
    print(archive.files)
```

```text
True False
(3,) (1, 3)
9007199254740992
9007199254740993
['arr_0', 'arr_1']
```

- `save` добавляет `.npy` к имени без расширения.
- Одна строка текста даёт ряд, а не таблицу: код, ожидающий две оси, ломается на файле из одной записи. Помогает `ndmin=2`.
- Без `dtype` большие номера проходят через `float64` и теряют последнюю цифру.
- Безымянные массивы получают имена `arr_0`, `arr_1`.

## Вопросы с собеседований

<details>
<summary>Чем `.npy` лучше CSV?</summary>


Сохраняет тип и форму, точен, компактнее, читается без разбора текста и отображается в память.


</details>

<details>
<summary>Чем `.npz` отличается от `.npy`?</summary>


Это ZIP-архив нескольких `.npy`. Читается лениво, по имени; отображение в память не поддерживается.


</details>

<details>
<summary>Почему опасен `allow_pickle=True`?</summary>


Чтение pickle может выполнить чужой код.


</details>

<details>
<summary>Как обработать файл в 200 ГБ на машине с 16 ГБ памяти?</summary>


Открыть через `mmap_mode="r"` и обходить частями, накапливая итог. Либо Dask, Zarr.


</details>

<details>
<summary>`loadtxt` или `genfromtxt`?</summary>


`loadtxt` быстрее и строже, `genfromtxt` заполняет пропуски. Для больших таблиц — pandas.


</details>

<details>
<summary>Почему прочитанные из файла числа выглядят как мусор?</summary>


Неверный `dtype` или порядок байтов в `fromfile`: в сыром файле описания нет.


</details>

<details>
<summary>Почему массив из `frombuffer` нельзя изменить?</summary>


Он смотрит на неизменяемые `bytes`. Нужна `.copy()` или `bytearray`.


</details>

<details>
<summary>Когда `memmap` не помогает?</summary>


Когда всё равно нужны все данные многократно, доступ случайный или диск медленный.


</details>

<details>
<summary>Сохранит ли `np.save` срез `a[:, ::2]` корректно?</summary>


Да: запишутся только элементы среза подряд, исходный массив в файл не попадёт.


</details>

<details>
<summary>Как хранить метаданные: единицы, дату, подписи осей?</summary>


В `.npz` отдельным массивом строк или JSON рядом. Если метаданных много — HDF5, Zarr, NetCDF.


</details>

## Чек-лист code review

- Нет `allow_pickle=True` для внешних файлов.
- Архивы открыты через `with`.
- Для идентификаторов в тексте задан `dtype`.
- `loadtxt` для возможной одной строки — с `ndmin=2`.
- Сырые форматы читаются с явным порядком байтов: `"<i2"`.
- Важные файлы пишутся через временный и `os.replace`.

## Связанные материалы

- [06 · Типы данных](../06-dtypes/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [numpy.lib.format](https://numpy.org/doc/stable/reference/generated/numpy.lib.format.html)
- [numpy.load](https://numpy.org/doc/stable/reference/generated/numpy.load.html)
- [numpy.loadtxt](https://numpy.org/doc/stable/reference/generated/numpy.loadtxt.html)
- [pickle: предупреждение о безопасности](https://docs.python.org/3/library/pickle.html)
