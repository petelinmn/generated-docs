---
title: "Среда выполнения и сборка мусора"
lang: ru
track: compilers
kind: module
doc: overview
slug: 09-runtime-and-gc
part: 3
levels: [1, 2, 3, 4]
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Среда выполнения и сборка мусора

🌐 **Русский** · [English](overview.en.md)

## Коротко

Скомпилированная программа почти никогда не работает «голой». Рядом с ней — **среда выполнения** (runtime): код, который выделяет память под объекты, хранит информацию о типах, разворачивает исключения и, главное, освобождает память. Освобождать её вручную (`free` в C) быстро, но опасно: висячие указатели, двойное освобождение, утечки. **Сборщик мусора** (garbage collector, GC) делает это автоматически. Он считает ссылки на объект или находит всё, что **достижимо** из корней: переменных на стеке и глобальных. Модуль разбирает основные алгоритмы на моделях в Python и сверяет их с настоящим поведением CPython.

## Ключевые идеи

- Объект живой, пока он **достижим** из корней. Всё остальное — мусор, даже если на него есть ссылки из другого мусора.
- **Подсчёт ссылок** (reference counting) освобождает объект сразу, как только счётчик стал нулём, но не видит циклов.
- **Трассирующие** сборщики (tracing GC) обходят граф от корней. Mark-and-sweep помечает живое и выметает остальное, а копирующий сборщик переносит живое в новую область и заодно уплотняет память.
- **Гипотеза поколений** (generational hypothesis): большинство объектов умирает молодыми. Поэтому молодое поколение собирают часто и дёшево.
- Сборщику, работающему одновременно с программой, нужны **барьеры записи** (write barriers): иначе он может потерять живой объект.
- Сборщик выбирает между паузами, пропускной способностью и расходом памяти. Улучшить всё сразу нельзя.

## Минимальный пример

```python
import gc


class Resource:
    def __init__(self, name):
        self.name = name

    def __del__(self):
        print(f"freed {self.name}")


gc.disable()                         # only reference counting from here on
a, b = Resource("left"), Resource("right")
a.other, b.other = b, a              # a cycle: each keeps the other's count above zero
del a, b
print("after del: nothing freed")
print("collected:", gc.collect())
gc.enable()
```

```text
after del: nothing freed
freed left
freed right
collected: 2
```

После `del` объекты недостижимы, но счётчики ссылок не обнулились: объекты держат друг друга. Освободить их смог только сборщик циклов CPython. Подробно — в [основах](basics.ru.md).

## Когда использовать и когда нет

- ✅ Языки с автоматической памятью (Python, C#, Java, Go, JavaScript): понимание GC объясняет паузы, утечки и рост памяти.
- ✅ Свой язык или VM: без сборщика пользователям придётся управлять памятью вручную.
- ❌ Жёсткое реальное время и ядро ОС: паузы и непредсказуемость сборки там недопустимы, обычно используют ручное управление, арены или подсчёт ссылок.
- ❌ Когда владение можно выразить статически: Rust проверяет время жизни при компиляции, и сборщик не нужен.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | задачи среды выполнения, стек и куча, заголовок объекта, подсчёт ссылок, циклы, mark-and-sweep |
| [2. Продвинутая теория](advanced.ru.md) | копирующий сборщик, поколения и барьеры записи, сборщик CPython, слабые ссылки |
| [3. Экспертная теория](expert.ru.md) | справочник алгоритмов и сборщиков сред выполнения, трёхцветная маркировка, подвохи, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn compilers 09-runtime-and-gc level 5` |
| 6. Тесты | пока не сгенерированы — `/learn compilers 09-runtime-and-gc level 6` |

## Связанные материалы

- Пререквизиты: [генерация кода](../08-code-generation/overview.ru.md), [интерпретатор по дереву](../04-tree-walking-interpreter/overview.ru.md)
- Дальше: [JIT-компиляция](../10-jit/overview.ru.md)
- В других треках: [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md), [Go: память и GC](../../../golang/modules/15-memory-and-gc/overview.ru.md), [Python: внутреннее устройство модели данных](../../../python/modules/17-data-model-internals/overview.ru.md), [JavaScript: производительность и память](../../../javascript/modules/19-performance-and-memory/overview.ru.md), [Rust: умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md), [ОС: управление памятью](../../../operating-systems/modules/06-memory-management/overview.ru.md)
