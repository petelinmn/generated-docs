---
title: "Измерение производительности и аппаратные уязвимости: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Измерение производительности и аппаратные уязвимости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Предыдущие модули показали, из чего складывается скорость: кеши ([модуль 05](../05-memory-hierarchy/basics.ru.md)), конвейер ([модуль 06](../06-pipelining/basics.ru.md)), ядра и векторы ([модуль 08](../08-multicore-and-memory-models/basics.ru.md), [модуль 09](../09-simd-and-gpu/basics.ru.md)). Этот модуль объясняет, как проверить это на конкретной программе, и показывает обратную сторону оптимизаций — зависимость времени от секрета. К концу модуля читатель умеет:

- написать надёжный бенчмарк и прочитать его результат;
- найти узкое место профилировщиком и измерить память;
- объяснить, как время работы выдаёт секрет и почему оптимизации процессора создают уязвимости.

## Модель: врач, а не гадалка

**Измерение** — основа оптимизации: интуиция о том, где программа тратит время, обычно ошибается. **Бенчмарк** (benchmark) — повторяемый замер времени участка кода; **профилировщик** (profiler) показывает, в каких функциях время проходит и сколько раз их вызывали. Аналогия: врач не лечит «на глаз», а сначала делает анализы. Шум в измерениях создают другие процессы, кеши и частота процессора, поэтому замер повторяют и берут минимум или медиану. Есть и обратная сторона скорости: если время работы зависит от секретных данных, наблюдатель получает **побочный канал** (side channel) — способ узнать секрет по косвенному признаку. Оптимизации процессора (кеши, предсказание переходов, спекулятивное выполнение — вычисления «наперёд», до выяснения нужны ли они) также создают такие каналы: через время доступа к кешу можно узнать, к чему обращался чужой код (классы уязвимостей Spectre и Meltdown).

> ⚠️ Проверить: утверждение об уязвимостях Spectre и Meltdown дано по документации ядра Linux и не воспроизводилось в этом материале.

```mermaid
flowchart LR
  M["замер<br/>benchmark"] --> P["профиль<br/>где время?"] --> O["правка<br/>узкого места"] --> M
```

## Подготовка

Нужен Python 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек. Времена зависят от машины, поэтому сравнения выполняются в виде отношений, а не абсолютных секунд.

## Зачем это нужно

Интуиция о том, где программа тратит время, обычно ошибается. Измерение дёшево, а неверная оптимизация дорога.

## Бенчмарк

`timeit` повторяет код много раз. Минимум из нескольких повторов меньше зависит от помех.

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

## Профилировщик

Показывает, в каких функциях проходит время и сколько раз их вызывали.

```python
import cProfile, pstats

def parse(n):
    return [str(i) for i in range(n)]

def validate(items):
    return sum(1 for x in items if x.isdigit())

def main():
    return validate(parse(50_000))

profiler = cProfile.Profile()
profiler.enable()
main()
profiler.disable()
names = {func[2] for func in pstats.Stats(profiler).stats}
print({"parse", "validate", "main"} <= names)
```

```text
True
```

## Память

```python
import tracemalloc

tracemalloc.start()
data = [bytes(1000) for _ in range(1000)]
current, peak = tracemalloc.get_traced_memory()
tracemalloc.stop()
print(current > 900_000, peak >= current)
```

```text
True True
```

## Ошибки новичка

- ❌ Один запуск как измерение → ✅ повторы и разброс.
- ❌ Сравнивать на разных машинах → ✅ одинаковые условия.
- ❌ Мерить с отладчиком или трассировкой → ✅ они искажают время.

## Сценарий: измерить, найти узкое место и увидеть утечку по времени

Четыре опыта в одном скрипте: бенчмарк поиска элемента в списке и в множестве (`timeit`, минимум из пяти повторов); профилировщик (`cProfile`) на цепочке функций `parse` → `validate`; учёт выделенной памяти (`tracemalloc`); сравнение секрета «с выходом по первому несовпадению», считающее шаги. Времена в секундах различаются от запуска к запуску, поэтому скрипт печатает только устойчивые величины: сравнения, число вызовов и порядок функций.

`app.py`:

```python
import cProfile, io, pstats, timeit, tracemalloc

# 1. Benchmark: take the minimum of several repeats, it is the least disturbed run
setup = "data = list(range(10_000)); as_set = set(data)"
slow = min(timeit.repeat("9_999 in data", setup, number=200, repeat=5))
fast = min(timeit.repeat("9_999 in as_set", setup, number=200, repeat=5))
print("list is >20x slower than set:", slow > 20 * fast)

# 2. Profiler: functions sorted by their own time (the order is stable, seconds vary)
def parse(n):
    return [str(i) for i in range(n)]

def validate(items):
    return sum(1 for x in items if x.isdigit())

def main():
    return validate(parse(200_000))

profiler = cProfile.Profile()
profiler.enable()
main()
profiler.disable()
stream = io.StringIO()
stats = pstats.Stats(profiler, stream=stream).sort_stats("tottime")
rows = sorted(stats.stats.items(), key=lambda kv: -kv[1][2])
for (file, line, name), (cc, nc, tt, ct, _) in rows[:3]:
    print(f"{name:<45} calls={nc}")

# 3. Memory: tracemalloc counts allocations made by Python
tracemalloc.start()
data = [bytes(1000) for _ in range(1000)]
current, peak = tracemalloc.get_traced_memory()
tracemalloc.stop()
print("about 1 MB allocated:", 900_000 < current < 1_200_000, "| peak >= current:", peak >= current)

# 4. A timing leak: early-exit comparison reveals how many leading characters match
def leaky_equal(a, b):
    steps = 0
    for x, y in zip(a, b):
        steps += 1
        if x != y:
            return False, steps
    return len(a) == len(b), steps

secret = "s3cr3t-token"
for guess in ("aaaaaaaaaaaa", "s3aaaaaaaaaa", "s3cr3taaaaaa", "s3cr3t-token"):
    print(guess, leaky_equal(secret, guess))
```

```text
list is >20x slower than set: True
<genexpr>                                     calls=200001
<method 'isdigit' of 'str' objects>           calls=200000
parse                                         calls=1
about 1 MB allocated: True | peak >= current: True
aaaaaaaaaaaa (False, 1)
s3aaaaaaaaaa (False, 3)
s3cr3taaaaaa (False, 7)
s3cr3t-token (True, 12)
```

### Разбор

- Поиск последнего элемента в списке из 10 000 чисел в 20 с лишним раз медленнее, чем в множестве: список просматривается подряд, множество ищет по хешу ([анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)). Из повторов берётся минимум: остальные значения искажены помехами (другие процессы, кеши, прерывания).
- Профилировщик показывает по числу вызовов и собственному времени, где работает программа: генератор внутри `validate` (200001 вызов) и метод `isdigit` (200000 вызовов) в сумме занимают больше времени, чем `parse`, вызванная один раз. Оптимизировать нужно то, что занимает время, а не то, что кажется сложным.
- Выделенная память: `current` около мегабайта для тысячи объектов `bytes` по 1000 байт: `tracemalloc` считает выделения Python и показывает пик (`peak`).
- Сравнение с выходом по первому несовпадению возвращает число сделанных шагов: 1 при полном несовпадении, 3 при двух совпавших символах, 7 при шести, 12 при совпадении. Измеряя время ответа, посторонний узнаёт, сколько символов угадано, и подбирает секрет по одному символу. Это пример побочного канала (side channel): секрет утекает через время, а не через результат.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сравнить два способа решения | повторные замеры, минимум или медиана | один запуск и вывод по нему |
| найти, что тормозит | профилировщик на реальных данных | гадать по исходному коду |
| утечка памяти или рост потребления | `tracemalloc`, снимки до и после | смотреть на размер процесса в диспетчере |
| сравнить секрет (токен, пароль) | сравнение за постоянное время (`hmac.compare_digest`) | оператор `==` с выходом по первому несовпадению |
| микрооптимизация | только после замера доли функции в общем времени | оптимизация участка, дающего 1 % времени |

Сравнение с аналогами: Измерения в Python (`timeit`, `cProfile`) работают на уровне функций; профилировщики выборочного типа (`perf` в [Linux](../../../linux/overview.ru.md), встроенные в [Go](../../../golang/overview.ru.md) и [Rust](../../../rust/overview.ru.md)) показывают и счётчики процессора: промахи кеша, ошибки предсказания переходов из модулей 05 и 06. В продакшене то же делают метрики и трассировка ([наблюдаемость](../../../observability/overview.ru.md)). Асимптотический анализ ([сложность](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)) говорит, как время растёт с размером данных, замер — какова константа на данной машине; нужны оба. Сравнение секретов за постоянное время и защита от побочных каналов подробно разобраны в [криптографии](../../../cryptography/overview.ru.md) и [безопасности приложений](../../../application-security/overview.ru.md).

## Попробуйте сами

1. Замените `9_999` на `0` в бенчмарке (первый элемент списка). Останется ли список в 20 раз медленнее?
2. Поставьте `bytes(2000)` вместо `bytes(1000)` в части о памяти. Как изменится `current`?
3. Замените `leaky_equal` на `hmac.compare_digest(secret, guess)`. Что выдаёт функция и чем это полезно?

<details>
<summary>Ответы</summary>

1. Нет: первый элемент списка найден сразу, отношение времён порядка единицы (в пробном запуске 0,84), и условие «в 20 раз» не выполняется. Скорость поиска в списке зависит от положения элемента: замерять нужно типичные и худшие данные.
2. Около двух мегабайт: в пробном запуске `current` оказался 2041800 байт, то есть тысяча объектов по 2000 байт плюс небольшие накладные расходы. Память растёт пропорционально размеру объектов.
3. `hmac.compare_digest` возвращает только `True` или `False`, а время сравнения не зависит от числа совпавших символов: по времени ответа нельзя узнать, насколько близка догадка. Функция не печатает шаги, потому что их у неё нет — в этом и защита.

</details>

## Итоги

- Оптимизируют по измерениям: бенчмарк для сравнения вариантов, профилировщик для поиска узкого места, `tracemalloc` для памяти.
- Из повторов замера берут минимум или медиану: единичный запуск искажён помехами.
- Результат зависит от данных: разные размеры и положение элементов дают разное время.
- Время работы, зависящее от секрета, — побочный канал: сравнение секретов делают за постоянное время.
- Оптимизации процессора (кеши, спекуляция) создают собственные побочные каналы: скорость и безопасность связаны.

**Дальше:** этим завершается трек об архитектуре компьютера; следующий шаг — [операционные системы](../../../operating-systems/overview.ru.md), которые управляют этим оборудованием, и [сети](../../../networks/overview.ru.md), которые связывают машины.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Анализ сложности](../../../algorithms/modules/01-complexity-analysis/overview.ru.md)

## Источники

- [Python: timeit](https://docs.python.org/3/library/timeit.html)
- [Python: The Python Profilers](https://docs.python.org/3/library/profile.html)
- [Python: tracemalloc](https://docs.python.org/3/library/tracemalloc.html)
