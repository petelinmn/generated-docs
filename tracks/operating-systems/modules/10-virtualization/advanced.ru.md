---
title: "Виртуализация и контейнеры: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуализация и контейнеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Аппаратная поддержка

Intel VT-x и AMD-V добавляют режим для гостя с перехватом, а EPT/NPT — второй уровень таблиц страниц.

```python
guest_table = {0: 5, 1: 9}                # guest virtual page -> guest physical page
host_table = {5: 40, 9: 12}               # guest physical page -> host physical page

def translate(page):
    return host_table[guest_table[page]]  # hardware walks both tables

print(translate(0), translate(1))
```

```text
40 12
```

При промахе TLB обход двух четырёхуровневых таблиц требует заметно больше обращений к памяти:

```python
def walk_references(guest_levels, host_levels):
    return (guest_levels + 1) * (host_levels + 1) - 1

print(walk_references(4, 0), walk_references(4, 4))
```

```text
4 24
```

## Паравиртуализация

Гостю дают драйверы, знающие о гипервизоре (например, virtio): меньше эмуляции и перехватов.

## Слои образа

Образ — стопка слоёв только для чтения плюс тонкий слой записи.

```python
from collections import ChainMap

base = {"/bin/sh": "shell", "/etc/os": "debian"}
app = {"/app/main.py": "print()"}
writable = {}
fs = ChainMap(writable, app, base)           # lower layers are read-only

fs["/etc/os"] = "patched"                    # copy-on-write into the top layer
print(fs["/etc/os"], base["/etc/os"], list(writable))
```

```text
patched debian ['/etc/os']
```

## Квоты CPU

Квота исчерпана — процесс ждёт следующего периода.

```python
def wall_time(cpu_ms, quota_ms, period_ms=100):
    full, rest = divmod(cpu_ms, quota_ms)
    if rest == 0:
        full, rest = full - 1, quota_ms
    return full * period_ms + rest

print(wall_time(50, 100), wall_time(150, 100), wall_time(150, 50))
```

```text
50 150 250
```

## Лучшие практики

- Запускать контейнеры без root и с минимальными capabilities.
- Задавать лимиты памяти и CPU.
- Для недоверенного кода — VM или песочницы с отдельным ядром.

## Частые ошибки

- ❌ `--privileged` «чтобы заработало» → ✅ выдавать конкретные права.
- ❌ Монтировать сокет Docker в контейнер → ✅ это фактически root на хосте.

## Сравнение с другими треками

Docker Desktop на Windows и macOS запускает Linux-контейнеры внутри виртуальной машины.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Виртуальная память](../../../computer-architecture/modules/07-virtual-memory/overview.ru.md)

## Источники

- [Linux kernel: Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [Linux kernel: Overlay Filesystem](https://docs.kernel.org/filesystems/overlayfs.html)
- [Linux kernel: KVM](https://docs.kernel.org/virt/kvm/index.html)
