---
title: "Конвейер и предсказание переходов"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 06-pipelining
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, pipeline, branch-prediction, out-of-order, speculation]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Конвейер и предсказание переходов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конвейер выполняет инструкции внахлёст: пока одна считается, следующая уже декодируется. Этому мешают зависимости по данным и переходы. Процессор борется с ними пересылкой результатов, предсказанием переходов, спекулятивным и внеочередным выполнением — поэтому скорость кода зависит от его предсказуемости.

## Ключевые идеи

- Конвейер повышает пропускную способность, а не сокращает одну инструкцию.
- Конфликты: структурные, по данным, по управлению.
- Пересылка (forwarding) убирает большинство простоев по данным.
- Неверно предсказанный переход сбрасывает конвейер.
- Внеочередное выполнение ищет независимые инструкции.
- Длинная цепочка зависимостей ограничивает скорость.

## Минимальный пример

```python
STAGES = ["IF", "ID", "EX", "MEM", "WB"]

def diagram(names):
    for i, name in enumerate(names):
        print(f"{name:<4}", "    " * i + "".join(f"{s:<4}" for s in STAGES).rstrip())

diagram(["i1", "i2", "i3"])
print("cycles:", len(STAGES) + 3 - 1, "instead of", len(STAGES) * 3)
```

```text
i1   IF  ID  EX  MEM WB
i2       IF  ID  EX  MEM WB
i3           IF  ID  EX  MEM WB
cycles: 7 instead of 15
```

## Когда применять, а когда нет

- ✅ Объяснить, почему сортировка данных ускорила цикл.
- ✅ Читать счётчики `branch-misses` и IPC.
- ❌ В интерпретируемом коде эффект часто скрыт накладными расходами.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стадии, диаграмма, конфликты по данным |
| [2. Продвинутая теория](advanced.ru.md) | предсказание переходов и его цена |
| [3. Экспертная теория](expert.ru.md) | внеочередное выполнение, спекуляция, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 06-pipelining level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 06-pipelining level 6` |

## Связанные материалы

- Пререквизиты: [03 · Процессор](../03-cpu-and-instructions/overview.ru.md)
- Дальше: [07 · Виртуальная память и ввод-вывод](../07-virtual-memory/overview.ru.md)
- Рядом: [05 · Кеши](../05-memory-hierarchy/overview.ru.md)
