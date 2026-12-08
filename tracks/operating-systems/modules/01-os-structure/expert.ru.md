---
title: "Что делает операционная система: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Что делает операционная система: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Путь вызова.** Библиотечная обёртка кладёт номер вызова и аргументы в регистры, выполняет инструкцию `syscall` (x86-64) или `svc` (ARM64); ядро сохраняет состояние, выбирает обработчик по номеру, проверяет аргументы и возвращает результат.

**Три причины входа в ядро:** системный вызов, исключение (деление на ноль, page fault) и прерывание от устройства.

**vDSO:** некоторые вызовы Linux, например чтение времени, выполняются без перехода в ядро через отображённый в процесс код.

## Справочник

| Область | POSIX | Windows API |
|---|---|---|
| процессы | `fork`, `execve`, `waitpid` | `CreateProcess`, `WaitForSingleObject` |
| файлы | `open`, `read`, `write`, `close` | `CreateFile`, `ReadFile`, `WriteFile`, `CloseHandle` |
| память | `mmap`, `munmap` | `VirtualAlloc`, `MapViewOfFile` |
| сеть | `socket`, `connect`, `send` | Winsock |

| Тип ядра | Что внутри | Примеры |
|---|---|---|
| монолитное (с модулями) | почти всё | Linux |
| микроядро | планирование, IPC, память | seL4, QNX |
| гибридное | компромисс | Windows NT, XNU |

## Подвохи

### Записано меньше, чем просили

```python
import io

class Slow(io.RawIOBase):
    def writable(self):
        return True
    def write(self, data):
        return min(len(data), 3)              # accepts only part of the data

def write_all(stream, data):
    view, calls = memoryview(data), 0
    while view:
        n = stream.write(view)
        view, calls = view[n:], calls + 1
    return calls

print(Slow().write(b"abcdefgh"), write_all(Slow(), b"abcdefgh"))
```

```text
3 3
```

### Записано — ещё не на диске

```python
import os, tempfile

fd, path = tempfile.mkstemp()
os.close(fd)
f = open(path, "w")
f.write("important")
print(os.path.getsize(path))          # still in the process buffer
f.flush()
print(os.path.getsize(path))          # now the kernel has it
f.close()
os.remove(path)
```

```text
0
9
```

`flush` отдаёт данные ядру, но на накопитель их гарантирует только `os.fsync`.

### Проверка и использование раздельно

Между `os.path.exists` и `open` файл могут удалить или подменить (TOCTOU). Надёжно только действие с обработкой ошибки.

### Прерванный вызов

Сигнал может прервать блокирующий вызов с `EINTR`; Python с 3.5 повторяет большинство вызовов сам (PEP 475), а код на C обязан делать это явно.

## Компромиссы и альтернативы

- **Безопасность или скорость:** каждая граница стоит времени.
- **Монолит или микроядро:** производительность против изоляции отказов.
- **Буфер или немедленная запись:** скорость против риска потери данных.

## Вопросы с собеседований

**1. Зачем нужен режим ядра?**

<details><summary>Ответ</summary>

Чтобы только доверенный код управлял оборудованием.

</details>

**2. Что такое системный вызов?**

<details><summary>Ответ</summary>

Запрос программы к ядру с переходом в привилегированный режим.

</details>

**3. Чем отличается от обычного вызова функции?**

<details><summary>Ответ</summary>

Смена режима, проверки и фиксированная точка входа — дороже.

</details>

**4. Что такое файловый дескриптор?**

<details><summary>Ответ</summary>

Номер в таблице открытых объектов процесса.

</details>

**5. Что такое `strace`?**

<details><summary>Ответ</summary>

Инструмент, показывающий системные вызовы процесса.

</details>

**6. Почему `printf` может не появиться при падении?**

<details><summary>Ответ</summary>

Он остался в буфере процесса.

</details>

**7. Что делает `fsync`?**

<details><summary>Ответ</summary>

Просит записать данные файла на накопитель.

</details>

**8. Что такое микроядро?**

<details><summary>Ответ</summary>

Ядро с минимумом функций, остальное — серверы в пространстве пользователя.

</details>

**9. Как контейнер использует ядро?**

<details><summary>Ответ</summary>

Делит ядро хоста и изолируется его механизмами.

</details>

**10. Что такое TOCTOU?**

<details><summary>Ответ</summary>

Гонка между проверкой и использованием ресурса.

</details>

## Шпаргалка

| Действие | Python |
|---|---|
| дескриптор | `os.open`, `os.read` |
| буферизованный файл | `open` |
| на диск | `flush` + `os.fsync` |
| новый процесс | `subprocess.run` |

## Связанные материалы

- [Прерывания](../../../computer-architecture/modules/07-virtual-memory/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux man-pages: intro to system calls](https://man7.org/linux/man-pages/man2/intro.2.html)
- [Linux man-pages: vdso(7)](https://man7.org/linux/man-pages/man7/vdso.7.html)
- [PEP 475: Retry system calls failing with EINTR](https://peps.python.org/pep-0475/)
