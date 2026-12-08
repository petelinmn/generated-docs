---
title: "Измерение производительности и аппаратные уязвимости"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 10-performance-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Измерение производительности и аппаратные уязвимости

🌐 **Русский** · [English](overview.en.md)

## Коротко

Производительность измеряют, а не угадывают: профилировщик показывает, где тратится время, а аппаратные счётчики — почему. Те же микроархитектурные эффекты, что ускоряют код, создают побочные каналы: по времени доступа к кешу можно узнать чужие данные, как в атаках Spectre и Meltdown.

## Ключевые идеи

- Сначала измерить, потом менять.
- Смотреть на распределение, а не только на среднее.
- Профиль показывает место, счётчики — причину.
- Выигрыш ограничен долей ускоряемой части.
- Спекуляция оставляет следы в кеше.
- Секреты не должны влиять на время и адреса.

## Минимальный пример

```python
import timeit

setup = "data = list(range(10_000)); as_set = set(data)"
slow = min(timeit.repeat("9_999 in data", setup, number=200, repeat=5))
fast = min(timeit.repeat("9_999 in as_set", setup, number=200, repeat=5))
print(slow > 20 * fast)
```

```text
True
```

## Когда применять, а когда нет

- ✅ Перед любой оптимизацией и после неё.
- ✅ При работе с секретами и недоверенным кодом.
- ❌ Не микрооптимизировать код вне горячих участков.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | бенчмарки и профилирование |
| [2. Продвинутая теория](advanced.ru.md) | статистика, счётчики, методика |
| [3. Экспертная теория](expert.ru.md) | побочные каналы, Spectre, Meltdown, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 10-performance-and-security level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 10-performance-and-security level 6` |

## Связанные материалы

- Пререквизиты: [05 · Кеши](../05-memory-hierarchy/overview.ru.md), [06 · Конвейер](../06-pipelining/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- Практика: [производительность в Python](../../../python/modules/18-performance/overview.ru.md), [побочные каналы в криптографии](../../../cryptography/modules/11-attacks-and-pitfalls/overview.ru.md)
- защита на уровне ОС: права и изоляция: [Защита и безопасность ОС](../../../operating-systems/modules/11-security/overview.ru.md)
