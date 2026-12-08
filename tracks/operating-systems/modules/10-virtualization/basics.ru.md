---
title: "Виртуализация и контейнеры: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуализация и контейнеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы и режимы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Один физический сервер делят многие системы: изолированно, с переносом между машинами и быстрым развёртыванием.

## Виртуальная машина

Гость думает, что работает на железе. Обычные инструкции выполняются напрямую, а привилегированные передают управление гипервизору (VM exit).

```python
class Hypervisor:
    def __init__(self):
        self.virtual_cr3 = {}                          # per-guest copy of privileged state
        self.exits = 0

    def run(self, guest, instructions):
        for op, arg in instructions:
            if op in ("load_cr3", "halt"):             # privileged: trap and emulate
                self.exits += 1
                if op == "load_cr3":
                    self.virtual_cr3[guest] = arg
            # everything else runs directly on the CPU
        return self.exits

h = Hypervisor()
program = [("add", 1), ("load_cr3", 100), ("add", 2), ("halt", None)]
print(h.run("vm1", program), h.virtual_cr3)
```

```text
2 {'vm1': 100}
```

## Контейнер: что видно

Пространство имён PID даёт процессу собственную нумерацию.

```python
class PidNamespace:
    def __init__(self):
        self.next, self.inside = 1, {}

    def spawn(self, host_pid):
        self.inside[self.next] = host_pid
        self.next += 1
        return self.next - 1

a, b = PidNamespace(), PidNamespace()
print(a.spawn(4021), a.spawn(4022), b.spawn(5100))
print(a.inside, b.inside)
```

```text
1 2 1
{1: 4021, 2: 4022} {1: 5100}
```

## Контейнер: сколько можно

```python
class CGroup:
    def __init__(self, memory_max, cpu_quota, period=100_000):
        self.memory_max, self.used = memory_max, 0
        self.cpus = cpu_quota / period

    def charge(self, size):
        if self.used + size > self.memory_max:
            return "OOM"
        self.used += size
        return "ok"

g = CGroup(memory_max=100, cpu_quota=50_000)
print(g.charge(60), g.charge(60), g.cpus)
```

```text
ok OOM 0.5
```

## Ошибки новичка

- ❌ Считать контейнер маленькой VM → ✅ у него общее с хостом ядро.
- ❌ Не задавать лимиты → ✅ один контейнер может занять всё.
- ❌ Хранить данные в верхнем слое → ✅ использовать тома.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Linux](../../../linux/overview.ru.md)

## Источники

- [Linux man-pages: namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [Docker: What is Docker?](https://docs.docker.com/get-started/docker-overview/)
