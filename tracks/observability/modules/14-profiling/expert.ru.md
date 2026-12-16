---
title: "Непрерывное профилирование: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 14-profiling
part: 3
tags: [observability, profiling, cpu, memory, flame-graph]
versions: "Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Непрерывное профилирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Выборка против инструментирования

`cProfile` отслеживает каждый вызов: точные счётчики, но заметное замедление. **Сэмплирующий** профилировщик периодически снимает стеки: мало влияет на программу, но видит только частое.

## Flame graph

Ширина прямоугольника — доля сэмплов, в которых функция была в стеке; по вертикали — глубина вызовов. Порядок по горизонтали не означает время.

## On-CPU и off-CPU

CPU-профиль не покажет ожидание сети или блокировки: если запрос медленный, а процессор свободен, смотрите трассы и off-CPU (wall-clock) профили.

## Справочник

| Вид профиля | Отвечает на вопрос |
|---|---|
| CPU | где считают |
| wall-clock | где проходит время |
| allocations | где выделяют память |
| heap | что занимает память сейчас |
| locks | где ждут блокировок |

## Подвохи

### Подвох 1. Профилировать отладочную сборку

Горячие места другие: используйте релизную конфигурацию.

### Подвох 2. CPU-профиль для медленного ввода-вывода

Ожидание в нём не видно.

### Подвох 3. Микрооптимизация без профиля

Меняют то, что занимает доли процента.

## Чек-лист code review

- [ ] Сначала измерить
- [ ] Профиль снят на репрезентативной нагрузке
- [ ] Релизная сборка
- [ ] Сравнить до и после
- [ ] Накладные расходы профилировщика приемлемы
- [ ] Дампы не содержат утечек секретов наружу

## Вопросы с собеседований

**1. Что такое профиль?**

<details><summary>Ответ</summary>

Распределение расхода ресурсов по коду.

</details>

**2. Сэмплирование против трассировки вызовов?**

<details><summary>Ответ</summary>

Дешёвые стеки против точных счётчиков.

</details>

**3. Что показывает ширина на flame graph?**

<details><summary>Ответ</summary>

Долю сэмплов.

</details>

**4. Подвох: левее значит раньше?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Как найти утечку?**

<details><summary>Ответ</summary>

Сравнить снимки памяти.

</details>

**6. Что такое on-CPU профиль?**

<details><summary>Ответ</summary>

Только время работы процессора.

</details>

**7. Почему конкатенация в цикле дорога?**

<details><summary>Ответ</summary>

Новая строка на каждом шаге.

</details>

**8. Чем профили дополняют трассы?**

<details><summary>Ответ</summary>

Показывают код внутри span.

</details>

**9. Можно ли профилировать в продакшене?**

<details><summary>Ответ</summary>

Да, сэмплирующими инструментами.

</details>

**10. Что такое heap dump?**

<details><summary>Ответ</summary>

Снимок объектов в памяти.

</details>

## Шпаргалка

```text
measure first; profile a release build under real load
cProfile = exact calls, slow; sampling = cheap, approximate
flame graph width = share of samples
tracemalloc: compare snapshots
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Python: The Python profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
- [.NET: diagnostics tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/tools-overview)
- [Grafana Pyroscope](https://grafana.com/docs/pyroscope/latest/)
- [OpenTelemetry: Profiles](https://opentelemetry.io/docs/concepts/signals/profiles/)
