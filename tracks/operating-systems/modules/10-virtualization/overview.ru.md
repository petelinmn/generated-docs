---
title: "Виртуализация и контейнеры"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 10-virtualization
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Виртуализация и контейнеры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Виртуализация создаёт иллюзию отдельного компьютера. Гипервизор запускает виртуальные машины со своими ядрами и перехватывает привилегированные действия при поддержке процессора. Контейнеры легче: это процессы общего ядра, изолированные пространствами имён и ограниченные cgroups.

## Ключевые идеи

- Гипервизор типа 1 работает на железе, типа 2 — поверх ОС.
- Большинство инструкций гостя выполняются напрямую.
- Память переводится дважды.
- Namespaces ограничивают то, что процесс видит.
- cgroups ограничивают то, сколько он потребляет.
- Контейнер изолирован слабее виртуальной машины.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Выбор между VM и контейнерами.
- ✅ Понимание лимитов в Docker и Kubernetes.
- ❌ Недоверенный код в обычном контейнере — слабая защита.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виртуальные машины и контейнеры |
| [2. Продвинутая теория](advanced.ru.md) | аппаратная поддержка, namespaces, cgroups, слои |
| [3. Экспертная теория](expert.ru.md) | справочник, изоляция, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 10-virtualization level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 10-virtualization level 6` |

## Связанные материалы

- Пререквизиты: [01 · Что делает ОС](../01-os-structure/overview.ru.md), [07 · Виртуальная память](../07-virtual-memory/overview.ru.md)
- Дальше: [11 · Защита и безопасность ОС](../11-security/overview.ru.md)
- Практика: [Docker](../../../docker/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md)
