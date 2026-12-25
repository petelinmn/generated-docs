---
title: "Что делает операционная система: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Что делает операционная система: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** базовое программирование · **Время:** ~1 ч

## О чём этот модуль

Этот модуль открывает трек и вводит главную идею: программа не работает с устройствами напрямую, она просит об этом ядро. К концу модуля читатель умеет:

- объяснить, что такое ядро, пользовательское пространство и системный вызов;
- работать с файловыми дескрипторами через `os.open`, `os.read`, `os.write`, `os.dup2`;
- отличать код возврата процесса и ошибку системного вызова.

## Модель: ядро как привратник

**Операционная система** (operating system, ОС) делит процессор, память и устройства между программами и изолирует их друг от друга. Её главная часть — **ядро** (kernel): код с полным доступом к железу. Обычные программы работают в **пользовательском пространстве** (user space), где прямой доступ к устройствам закрыт. Аналогия — банк: клиент не заходит в хранилище сам, а просит операциониста. Просьба к ядру называется **системным вызовом** (system call, syscall): `open`, `read`, `write`, `close`, `fork` и другие. Результат — число (например, номер файла) или код ошибки (`errno`), который язык превращает в исключение.

```mermaid
flowchart LR
  P["program (user space)"] -->|"syscall: open, read, write"| K["kernel"]
  K --> D["disk, network, memory"]
  K -->|"result or errno"| P
```

## Подготовка

Нужен Docker для запуска Linux-контейнера `python:3.13-slim`: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. Остальные примеры выполняются обычным Python 3.12 или новее.

## Зачем это нужно

Без ОС каждая программа сама управляла бы диском и сетью, а одна ошибка роняла бы всю машину.

## Системные вызовы

Открыть, прочитать, записать, закрыть — всё это просьбы к ядру. Модуль `os` даёт к ним почти прямой доступ.

```python
import os, tempfile

fd, path = tempfile.mkstemp()              # open
written = os.write(fd, b"hello\n")         # write
os.lseek(fd, 0, os.SEEK_SET)               # seek
data = os.read(fd, 100)                    # read
os.close(fd)                               # close
os.remove(path)                            # unlink
print(written, data)
```

```text
6 b'hello\n'
```

## Ошибки

Ядро возвращает код ошибки, а язык превращает его в исключение.

```python
import errno

try:
    open("no-such-file.txt")
except OSError as e:
    print(type(e).__name__, e.errno == errno.ENOENT)
```

```text
FileNotFoundError True
```

## Процессы и коды завершения

```python
import os, subprocess, sys

child = subprocess.run([sys.executable, "-c", "import os; print(os.getpid())"], capture_output=True, text=True)
print(int(child.stdout) != os.getpid(), child.returncode)
```

```text
True 0
```

```python
import subprocess, sys

result = subprocess.run([sys.executable, "-c", "raise SystemExit(3)"])
print(result.returncode)
```

```text
3
```

## Ошибки новичка

- ❌ Не закрывать дескрипторы → ✅ `with`.
- ❌ Глотать `OSError` → ✅ различать причины.
- ❌ Проверить существование, потом открыть → ✅ открывать и обрабатывать ошибку.

## Сценарий: файловые дескрипторы — это числа, выданные ядром

Программа открывает файлы системным вызовом `open`, смотрит выданные номера, закрывает один, перенаправляет стандартный вывод вызовом `dup2` и читает из закрытого дескриптора. Запуск — внутри контейнера Linux (`python:3.13-slim`), потому что на Windows поведение дескрипторов отличается.

`app.py`:

```python
import os
import sys

a = os.open("/tmp/a.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
b = os.open("/tmp/b.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
print("descriptors:", a, b)

os.close(a)
c = os.open("/tmp/c.txt", os.O_CREAT | os.O_WRONLY | os.O_TRUNC)
print("lowest free number is reused:", c == a)

# redirect: make descriptor 1 (stdout) point to the file of descriptor b
sys.stdout.flush()
saved = os.dup(1)
os.dup2(b, 1)
print("this line goes to the file")
sys.stdout.flush()  # Python buffers output: flush before and after switching
os.dup2(saved, 1)
os.close(saved)

for fd in (b, c):
    os.close(fd)
print(repr(open("/tmp/b.txt").read()))

try:
    os.read(a, 10)
except OSError as e:
    print("closed descriptor:", e.errno, e.strerror)
```

```text
descriptors: 3 4
lowest free number is reused: True
'this line goes to the file\n'
closed descriptor: 9 Bad file descriptor
```

### Разбор

- Дескрипторы 0, 1 и 2 — стандартные ввод, вывод и ошибки — уже открыты, поэтому первый `open` получил номер 3, второй — 4: ядро выдаёт **наименьший свободный** номер.
- После `close(a)` следующий `open` снова вернул номер `a` (`True`): номера переиспользуются. Из-за этого забытый `close` ведёт к утечке номеров, а двойной `close` может закрыть чужой файл.
- `dup2(b, 1)` сделал дескриптор 1 копией дескриптора `b`: обычный `print` записал строку не на экран, а в файл `/tmp/b.txt` (последняя строка вывода показывает содержимое файла). Так оболочка реализует `> файл`: программа об этом не знает. Вызовы `sys.stdout.flush()` до и после подмены обязательны: Python сначала копит вывод в своём буфере, и без сброса строки оказались бы не там, куда указывал дескриптор в момент `print`.
- Чтение из закрытого дескриптора ядро отвергает кодом `EBADF` (9, «Bad file descriptor»), а Python превращает код в исключение `OSError`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| прочитать файл | `open()` и `with`: библиотека делает системные вызовы за вас | ручные `os.read` без нужды |
| перенаправить вывод процесса | `dup2` или `subprocess` с `stdout=` | глобальная подмена `sys.stdout` |
| проверить, существует ли файл, затем открыть | открыть и обработать `FileNotFoundError` | проверка перед открытием: между ними файл может измениться |
| запустить другую программу | `subprocess.run`, код возврата | `os.system` со строкой |
| изоляция программ друг от друга | процессы ОС | потоки внутри одного процесса |

Сравнение с аналогами: Системные вызовы одинаковы по смыслу в Linux, macOS и Windows, но называются и ведут себя по-разному: в Linux всё файл с дескриптором, в Windows используются дескрипторы-«хэндлы». Практика работы с конкретной системой — в треке [Linux](../../../linux/overview.ru.md); контейнеры ([Docker](../../../docker/overview.ru.md)) делят одно ядро, а виртуальные машины имеют своё (модуль 10). Разбор того, как язык скрывает системные вызовы, — в треках [Python](../../../python/overview.ru.md) и [Go](../../../golang/overview.ru.md).

## Попробуйте сами

1. Какой номер получит первый `os.open` в обычной программе и почему?
2. Что произойдёт, если вызвать `os.read` на закрытом дескрипторе?
3. Зачем сбрасывать буфер `sys.stdout.flush()` при подмене дескриптора 1?

<details>
<summary>Ответы</summary>

1. Номер 3: 0, 1 и 2 заняты стандартными потоками, а ядро выдаёт наименьший свободный номер (сценарий).
2. Ядро вернёт ошибку `EBADF` (9), Python бросит `OSError` (сценарий).
3. Python копит вывод в своём буфере, и без сброса строки уйдут не туда, куда указывал дескриптор при `print` (сценарий).

</details>

## Итоги

- ОС делит ресурсы между программами и изолирует их; ядро — единственный код с полным доступом к устройствам.
- Программа обращается к ядру системными вызовами, результат — значение или `errno`.
- Файловый дескриптор — число; ядро выдаёт наименьший свободный номер, а `dup2` подменяет цель номера.
- Библиотеки языка (буферы, исключения) скрывают системные вызовы, но не отменяют их.
- Код возврата процесса сообщает родителю, чем закончилась работа.

**Дальше:** как ядро запускает программы и чем процесс отличается от потока — в [модуле 02](../02-processes-and-threads/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Python: os — File Descriptor Operations](https://docs.python.org/3/library/os.html#file-descriptor-operations)
- [OSTEP: Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/intro.pdf)
