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
updated: 2026-12-08
---

# Что делает операционная система: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Два режима

Привилегированные операции в пользовательском режиме вызывают исключение. Системный вызов переключает режим и передаёт управление по адресу, заданному ядром.

```python
class CPU:
    mode = "user"

    def privileged(self, what):
        if self.mode != "kernel":
            return f"fault: {what} is not allowed in user mode"
        return f"{what} done"

    def trap(self, what):                   # the only way into the kernel
        self.mode = "kernel"
        try:
            return self.privileged(what)
        finally:
            self.mode = "user"

cpu = CPU()
print(cpu.privileged("disable interrupts"))
print(cpu.trap("disable interrupts"), "/", cpu.mode)
```

```text
fault: disable interrupts is not allowed in user mode
disable interrupts done / user
```

## Проверки в ядре

Модель: ядро не доверяет вызывающему и само проверяет права.

```python
class Kernel:
    def __init__(self):
        self.files = {"/etc/motd": ("root", b"welcome"), "/etc/shadow": ("root", b"secret")}
        self.public = {"/etc/motd"}

    def syscall(self, user, name, path):
        if name != "read":
            return "ENOSYS"
        if path not in self.files:
            return "ENOENT"
        owner, data = self.files[path]
        if user != owner and path not in self.public:      # the kernel checks, not the caller
            return "EACCES"
        return data

k = Kernel()
print(k.syscall("ann", "read", "/etc/motd"), k.syscall("ann", "read", "/etc/shadow"))
print(k.syscall("root", "read", "/etc/shadow"), k.syscall("ann", "reboot", ""))
```

```text
b'welcome' EACCES
b'secret' ENOSYS
```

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

```python
def boundary_crossings(design, operations):
    per_operation = {"monolithic": 1, "microkernel": 4}      # app->kernel vs app->kernel->server->kernel->app
    return per_operation[design] * operations

print(boundary_crossings("monolithic", 1000), boundary_crossings("microkernel", 1000))
```

```text
1000 4000
```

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
