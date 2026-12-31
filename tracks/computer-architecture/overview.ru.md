---
title: "Архитектура компьютера"
lang: ru
track: computer-architecture
kind: track
doc: overview
slug: computer-architecture
tags: [computer-science, computer-architecture, cpu, memory-hierarchy]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-28
---

# Архитектура компьютера

🌐 **Русский** · [English](overview.en.md)

## Коротко

Архитектура компьютера объясняет, что на самом деле происходит под вашим кодом: как числа и текст превращаются в биты, как процессор выполняет инструкции и почему доступ к памяти часто важнее числа операций. Эти знания помогают понимать производительность, переполнения, погрешности `float` и ошибки конкурентности.

**Пререквизиты:** базовое программирование на любом языке.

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

- [01 · Представление данных](modules/01-data-representation/overview.ru.md) — системы счисления, дополнительный код, IEEE 754, порядок байтов, Unicode и UTF-8
- [02 · Цифровая логика](modules/02-digital-logic/overview.ru.md) — вентили, комбинационные схемы, сумматор, триггеры, регистры
- [03 · Процессор и система команд](modules/03-cpu-and-instructions/overview.ru.md) — цикл выборки и выполнения, регистры, RISC и CISC, x86-64, ARM64, RISC-V
- [04 · Ассемблер и вызовы функций](modules/04-assembly-and-calls/overview.ru.md) — стек, кадры, соглашения о вызовах, во что компилируются ветвления и циклы

### Часть 2. Продвинутые темы

- [05 · Иерархия памяти и кеши](modules/05-memory-hierarchy/overview.ru.md) — кеш-линии, ассоциативность, локальность, промахи, ложное разделение
- [06 · Конвейер и предсказание переходов](modules/06-pipelining/overview.ru.md) — стадии, конфликты, предсказатель, спекулятивное и внеочередное выполнение
- [07 · Виртуальная память и ввод-вывод](modules/07-virtual-memory/overview.ru.md) — MMU, таблицы страниц, TLB, прерывания, DMA

### Часть 3. Темы для опытных

- [08 · Многоядерность и модели памяти](modules/08-multicore-and-memory-models/overview.ru.md) — когерентность кешей, переупорядочивание, барьеры, атомарные операции
- [09 · SIMD и GPU](modules/09-simd-and-gpu/overview.ru.md) — векторные инструкции, модель выполнения GPU, когда это окупается
- [10 · Измерение производительности и аппаратные уязвимости](modules/10-performance-and-security/overview.ru.md) — счётчики производительности, профилирование, Spectre и Meltdown

## Связанные треки

- [Операционные системы](../operating-systems/overview.ru.md) — ОС управляет процессором и памятью, описанными здесь
- [Компиляторы](../compilers/overview.ru.md) — кто превращает код в инструкции
- [Rust](../rust/overview.ru.md) — язык, где устройство памяти видно явно
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [Rust: системное программирование](../rust-systems/overview.ru.md)
- [Rust: встраиваемые системы](../rust-embedded/overview.ru.md)

## Источники

- [RISC-V specifications](https://riscv.org/specifications/ratified/)
- [Intel 64 and IA-32 manuals](https://www.intel.com/content/www/us/en/developer/articles/technical/intel-sdm.html)
- [Python: floating-point arithmetic](https://docs.python.org/3/tutorial/floatingpoint.html)
