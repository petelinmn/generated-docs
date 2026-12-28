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
updated: 2026-12-28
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

```mermaid
sequenceDiagram
    participant G as Гость vm1
    participant CPU as Процессор
    participant H as Гипервизор
    G->>CPU: add 1 (выполняется напрямую)
    G->>H: load_cr3 100: VM exit
    H->>H: сохранить виртуальный CR3 гостя
    H-->>G: продолжить
    G->>CPU: add 2 (напрямую)
    G->>H: halt: VM exit
```

Из четырёх инструкций две привилегированные — два выхода в гипервизор.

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
