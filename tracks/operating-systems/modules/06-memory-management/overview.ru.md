---
title: "Управление памятью"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 06-memory-management
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Управление памятью

🌐 **Русский** · [English](overview.en.md)

## Коротко

Память нужно выдавать и возвращать так, чтобы она не дробилась и не терялась. ОС распределяет страницы между процессами, а аллокатор внутри процесса режет их на мелкие блоки. Разные стратегии — списки свободных блоков, арены, слэбы, система близнецов — по-разному платят за скорость и фрагментацию.

## Ключевые идеи

- Внешняя фрагментация: свободно много, но кусками.
- Внутренняя: выдано больше, чем нужно.
- Страницы устраняют внешнюю фрагментацию физической памяти.
- Соседние свободные блоки склеивают.
- Специализированные аллокаторы быстрее общих.
- Сборщик мусора не спасает от логических утечек.

## Минимальный пример

```python
def allocate(holes, size, strategy):
    fits = [(length, start) for start, length in holes.items() if length >= size]
    if not fits:
        return None
    if strategy == "first":
        start = min(s for _, s in fits)
    elif strategy == "best":
        start = min(fits)[1]
    else:                                    # worst
        start = max(fits)[1]
    length = holes.pop(start)
    if length > size:
        holes[start + size] = length - size
    return start

for strategy in ("first", "best", "worst"):
    print(strategy, allocate({0: 100, 200: 30, 300: 500}, 20, strategy))
```

```text
first 0
best 200
worst 300
```

## Когда применять, а когда нет

- ✅ Анализ роста памяти и утечек.
- ✅ Системное и высокопроизводительное программирование.
- ❌ Свой аллокатор без измерений почти никогда не нужен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | выделение, стратегии, фрагментация |
| [2. Продвинутая теория](advanced.ru.md) | склейка, арены, слэбы, близнецы |
| [3. Экспертная теория](expert.ru.md) | CPython и аллокаторы, утечки, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 06-memory-management level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 06-memory-management level 6` |

## Связанные материалы

- Пререквизиты: [02 · Процессы](../02-processes-and-threads/overview.ru.md)
- Дальше: [07 · Виртуальная память](../07-virtual-memory/overview.ru.md)
- Аппаратная сторона: [виртуальная память](../../../computer-architecture/modules/07-virtual-memory/overview.ru.md)
- В других треках: [среда выполнения и сборка мусора](../../../compilers/modules/09-runtime-and-gc/overview.ru.md) — как языки управляют кучей поверх ОС
