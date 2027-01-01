---
title: "09 · Файлы: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 09 · Файлы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Сжатие

```python
from pathlib import Path

import numpy as np

rng = np.random.default_rng(1)
data = {"stock": rng.integers(0, 5, size=1_000_000), "noise": rng.random(1_000_000)}
for name, values in data.items():
    np.savez("plain.npz", values)
    np.savez_compressed("packed.npz", values)
    plain, packed = (Path(f).stat().st_size for f in ("plain.npz", "packed.npz"))
    print(f"{name}: {plain / 1e6:.1f} MB -> {packed / 1e6:.1f} MB")
```

```text
stock: 8.0 MB -> 0.6 MB
noise: 8.0 MB -> 7.5 MB
```

Остатки из небольших чисел сжались во много раз, случайные дроби — почти нет. Сжатие замедляет запись и чтение. Часто выгоднее сначала выбрать узкий [тип](../06-dtypes/overview.ru.md): `int8` сразу уменьшает остатки в восемь раз.

## Файл больше памяти: `memmap`

Отображение файла в память (memory mapping): операционная система подгружает страницы файла по мере обращения к ним.

```python
import numpy as np

log = np.lib.format.open_memmap("log.npy", mode="w+", dtype=np.float32, shape=(1_000_000, 4))
log[:, 0] = np.arange(1_000_000)
log[500_000] = [1, 2, 3, 4]
log.flush()
del log

view = np.load("log.npy", mmap_mode="r")
print(type(view).__name__, view.shape, f"{view.nbytes / 1e6:.0f} MB in the file")
print(view[499_999:500_002, 0])
try:
    view[0, 0] = 5
except ValueError as error:
    print(error)
```

```text
memmap (1000000, 4) 16 MB in the file
[4.99999e+05 1.00000e+00 5.00001e+05]
assignment destination is read-only
```

- `open_memmap` создаёт файл `.npy` нужного размера и даёт писать частями.
- `np.load(..., mmap_mode="r")` открывает мгновенно; прочитаны только затронутые строки.
- Срез остаётся отображением. Сумма по всему массиву прочитает весь файл, но не потребует столько же памяти.

| Режим | Действие |
|---|---|
| `"r"` | только чтение |
| `"r+"` | чтение и запись в файл |
| `"c"` | изменения остаются в памяти |
| `"w+"` | создать или перезаписать (`np.memmap`, `open_memmap`) |

Архив `.npz` так открыть нельзя: `mmap_mode` для него не действует.

## Пропуски в тексте

```python
from io import StringIO

import numpy as np

text = "day,tea,cup\n1,3,\n2,,7\n"
try:
    np.loadtxt(StringIO(text), delimiter=",", skiprows=1)
except ValueError as error:
    print(str(error)[:60])
table = np.genfromtxt(StringIO(text), delimiter=",", names=True)
print(table.dtype.names, table["tea"], np.nanmean(table["cup"]))
print(np.genfromtxt(StringIO(text), delimiter=",", skip_header=1, filling_values=0))
```

```text
could not convert string '' to float64 at row 0, column 3.
('day', 'tea', 'cup') [ 3. nan] 7.0
[[1. 3. 0.]
 [2. 0. 7.]]
```

`genfromtxt` ставит `nan` на пустое место, `names=True` берёт имена из заголовка и возвращает структурный массив. Функция медленнее `loadtxt`. Для больших CSV быстрее всего `pandas.read_csv(...).to_numpy()`.

## Двоичные данные приборов

```python
import numpy as np

samples = np.array([1, 2, 3, 4], dtype="<i2")
samples.tofile("signal.raw")
print(np.fromfile("signal.raw", dtype="<i2"))
print(np.fromfile("signal.raw", dtype=">i2"))

packet = b"\x01\x00\x02\x00\x03\x00"
numbers = np.frombuffer(packet, dtype="<u2", offset=2)
print(numbers, numbers.flags.writeable)
```

```text
[1 2 3 4]
[ 256  512  768 1024]
[2 3] False
```

Файл без заголовка не знает ни типа, ни формы, ни порядка байтов: при неверном порядке получились 256, 512… без ошибки. `frombuffer` не копирует байты сообщения, поэтому массив над `bytes` только для чтения.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `tofile` для хранения | нет типа и формы | `np.save` |
| сжатие шума | время без выигрыша | `savez` |
| `memmap` и случайные строки на диске HDD | очень медленно | читать подряд частями |
| запись поверх рабочего файла | после сбоя — половина файла | временный файл и замена |

## Связанные материалы

- [06 · Типы данных](../06-dtypes/overview.ru.md)
- [pandas](../../../pandas/overview.ru.md)

## Источники

- [numpy.load](https://numpy.org/doc/stable/reference/generated/numpy.load.html)
- [numpy.memmap](https://numpy.org/doc/stable/reference/generated/numpy.memmap.html)
- [numpy.genfromtxt](https://numpy.org/doc/stable/reference/generated/numpy.genfromtxt.html)
- [numpy.fromfile](https://numpy.org/doc/stable/reference/generated/numpy.fromfile.html)
