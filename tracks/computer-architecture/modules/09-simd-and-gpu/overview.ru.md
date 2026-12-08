---
title: "SIMD и GPU"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 09-simd-and-gpu
part: 3
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD и GPU

🌐 **Русский** · [English](overview.en.md)

## Коротко

SIMD выполняет одну инструкцию сразу над несколькими элементами, а GPU доводит эту идею до тысяч потоков. Выигрыш большой там, где над массивом данных делается одно и то же без сложных зависимостей. Цена — требования к укладке данных, ветвлениям и пересылке между CPU и GPU.

## Ключевые идеи

- Параллелизм по данным: одна операция, много элементов.
- Ширина регистра определяет число дорожек.
- Ветвления заменяются масками.
- GPU выполняет потоки группами по одной инструкции.
- Пересылка данных может съесть весь выигрыш.
- Зависимости между элементами мешают векторизации.

## Минимальный пример

```python
def simd_add(a, b, width=4):
    result, instructions = [], 0
    for i in range(0, len(a), width):
        result += [x + y for x, y in zip(a[i:i + width], b[i:i + width])]   # one instruction, many lanes
        instructions += 1
    return result, instructions

a, b = list(range(8)), [10] * 8
print(simd_add(a, b, 1)[1], simd_add(a, b, 4)[1], simd_add(a, b, 4)[0])
```

```text
8 2 [10, 11, 12, 13, 14, 15, 16, 17]
```

## Когда применять, а когда нет

- ✅ Обработка изображений, звука, линейная алгебра, ML.
- ✅ Простые операции над большими массивами.
- ❌ Мелкие задачи, ветвистая логика, обход указателей.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | дорожки, ширина, хвост цикла |
| [2. Продвинутая теория](advanced.ru.md) | маски, модель GPU, стоимость переноса |
| [3. Экспертная теория](expert.ru.md) | наборы инструкций, редукция, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 09-simd-and-gpu level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 09-simd-and-gpu level 6` |

## Связанные материалы

- Пререквизиты: [05 · Кеши](../05-memory-hierarchy/overview.ru.md), [06 · Конвейер](../06-pipelining/overview.ru.md)
- Дальше: [10 · Измерение производительности и аппаратные уязвимости](../10-performance-and-security/overview.ru.md)
- Применение: [LLM](../../../llm/overview.ru.md)
