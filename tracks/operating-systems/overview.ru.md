---
title: "Операционные системы"
lang: ru
track: operating-systems
kind: track
doc: overview
slug: operating-systems
tags: [computer-science, operating-systems, processes, virtual-memory]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Операционные системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Операционная система распределяет процессор, память и устройства между программами и изолирует их друг от друга. Этот трек разбирает принципы: процессы и потоки, планирование, синхронизацию, виртуальную память и файловые системы. Практическая работа с конкретной системой вынесена в трек [Linux](../linux/overview.ru.md), а здесь — почему всё устроено именно так.

**Пререквизиты:** базовое программирование; полезны первые модули [архитектуры компьютера](../computer-architecture/overview.ru.md).

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.12+ |
| Менеджер проектов | [uv](https://docs.astral.sh/uv/) |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |
| Запустить один пример | `uv run python examples/ex01_name.py` |

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Что делает операционная система](modules/01-os-structure/overview.ru.md) — ядро и пространство пользователя, системные вызовы, монолитное ядро и микроядро
- [02 · Процессы и потоки](modules/02-processes-and-threads/overview.ru.md) — адресное пространство, fork и exec, переключение контекста, зелёные потоки
- [03 · Планирование процессора](modules/03-cpu-scheduling/overview.ru.md) — FCFS, SJF, round-robin, приоритеты, MLFQ, планировщик Linux
- [04 · Синхронизация](modules/04-synchronization/overview.ru.md) — гонки, мьютексы, семафоры, условные переменные, производитель — потребитель

### Часть 2. Продвинутые темы

- [05 · Взаимные блокировки](modules/05-deadlocks/overview.ru.md) — условия Коффмана, предотвращение, обнаружение, алгоритм банкира
- [06 · Управление памятью](modules/06-memory-management/overview.ru.md) — сегментация, страницы, фрагментация, аллокаторы
- [07 · Виртуальная память](modules/07-virtual-memory/overview.ru.md) — подкачка по требованию, замещение страниц, thrashing, copy-on-write, mmap
- [08 · Файловые системы](modules/08-file-systems/overview.ru.md) — inode, каталоги, журналирование, кеш страниц, fsync

### Часть 3. Темы для опытных

- [09 · Ввод-вывод и асинхронность](modules/09-io-and-async/overview.ru.md) — блокирующий и неблокирующий I/O, epoll, io_uring, IOCP
- [10 · Виртуализация и контейнеры](modules/10-virtualization/overview.ru.md) — гипервизоры, аппаратная поддержка, namespaces и cgroups
- [11 · Защита и безопасность ОС](modules/11-security/overview.ru.md) — модели доступа, привилегии, изоляция, защита памяти

## Связанные треки

- [Linux](../linux/overview.ru.md) — практика на конкретной операционной системе
- [Docker](../docker/overview.ru.md) — контейнеры построены на механизмах ядра
- [Архитектура компьютера](../computer-architecture/overview.ru.md) — аппаратная основа: прерывания, MMU, атомарные операции
- [Устройство баз данных](../databases-internals/overview.ru.md) — страницы, WAL, MVCC, репликация, шардирование изнутри
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [Внутреннее устройство .NET](../dotnet-internals/overview.ru.md)
- [Go: конкурентность](../go-concurrency/overview.ru.md)
- [Rust: системное программирование](../rust-systems/overview.ru.md)
- [07 · Процессы и сигналы (Rust CLI)](../rust-cli/modules/07-processes-and-signals/overview.ru.md)

## Источники

- [Operating Systems: Three Easy Pieces](https://pages.cs.wisc.edu/~remzi/OSTEP/)
- [sched(7)](https://man7.org/linux/man-pages/man7/sched.7.html)
- [Linux kernel: memory management](https://docs.kernel.org/mm/index.html)
