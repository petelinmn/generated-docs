---
title: "Что делает операционная система: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Что делает операционная система: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Два режима

Привилегированные операции в пользовательском режиме вызывают исключение. Системный вызов переключает режим и передаёт управление по адресу, заданному ядром.

```mermaid
sequenceDiagram
    participant P as Программа (пользовательский режим)
    participant K as Ядро (режим ядра)
    P->>P: выключить прерывания напрямую
    Note over P: процессор вызывает исключение: команда запрещена
    P->>K: системный вызов (ловушка)
    Note over K: режим переключён, адрес входа задан ядром
    K->>K: проверить и выполнить
    K-->>P: результат, режим снова пользовательский
```

## Проверки в ядре

Ядро не доверяет вызывающему и само проверяет права при каждом вызове.

| Вызов | Что проверяет ядро | Результат |
|---|---|---|
| `ann` читает `/etc/motd` | файл есть, читать разрешено всем | данные |
| `ann` читает `/etc/shadow` | файл принадлежит `root`, права нет | `EACCES` |
| `root` читает `/etc/shadow` | владелец | данные |
| `ann` вызывает неизвестную операцию | такого вызова нет | `ENOSYS` |
| чтение несуществующего пути | файла нет | `ENOENT` |

## Буферизация

Тысяча записей по байту — тысяча переходов в ядро. Буфер в процессе объединяет их.

```python
import io

class Device(io.RawIOBase):
    calls = 0
    def writable(self):
        return True
    def write(self, data):
        Device.calls += 1                  # stands for one system call
        return len(data)

raw = Device()
for _ in range(1000):
    raw.write(b"x")
unbuffered = Device.calls

Device.calls = 0
with io.BufferedWriter(Device(), buffer_size=256) as buffered:
    for _ in range(1000):
        buffered.write(b"x")
print(unbuffered, Device.calls)
```

```text
1000 4
```

## Устройство ядра

Монолитное ядро (Linux) держит драйверы и файловые системы внутри себя. Микроядро выносит их в процессы: надёжнее изоляция, но больше переходов.

```mermaid
flowchart LR
    subgraph M["Монолитное ядро: 1 переход в ядро на операцию"]
        A1["программа"] --> K1["ядро: файловая система и драйвер"]
    end
    subgraph U["Микроядро: 4 перехода"]
        A2["программа"] --> K2["ядро"] --> S["процесс-сервер"] --> K3["ядро"] --> A3["программа"]
    end
```

На 1000 операций это 1000 переходов против 4000.

## Лучшие практики

- Объединять мелкие операции ввода-вывода.
- Запускать программы с минимальными правами.
- Смотреть системные вызовы при отладке (`strace`, Process Monitor).

## Частые ошибки

- ❌ Считать вызов функции библиотеки системным вызовом → ✅ многие работают целиком в пользовательском режиме.
- ❌ Работать под root «чтобы не мешало» → ✅ выдавать нужные права.

## Сравнение с другими треками

Windows и Linux дают разные наборы вызовов; Python и .NET скрывают различия.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Режимы процессора](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md)

## Источники

- [Python: io](https://docs.python.org/3/library/io.html)
- [OSTEP: Limited Direct Execution](https://pages.cs.wisc.edu/~remzi/OSTEP/cpu-mechanisms.pdf)
- [Linux man-pages: syscalls(2)](https://man7.org/linux/man-pages/man2/syscalls.2.html)
