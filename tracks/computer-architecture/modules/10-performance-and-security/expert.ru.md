---
title: "Измерение производительности и аппаратные уязвимости: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 10-performance-and-security
part: 3
tags: [computer-science, computer-architecture, profiling, benchmarking, spectre, side-channel]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Измерение производительности и аппаратные уязвимости: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Flush+Reload.** Атакующий вытесняет строки общей памяти, даёт жертве поработать и измеряет, какая строка читается быстро — значит, её трогали.

**Spectre v1.** Предсказатель обучают считать проверку границ истинной; затем спекулятивно читается чужой байт и кодируется в кеш. Ниже — упрощённая модель на Python, не настоящая атака.

```python
import random

SECRET = b"K3Y"
public = bytes(16)
memory = public + SECRET
cache = set()

def victim(index, speculate):
    if index < len(public):                    # the bounds check
        return
    if speculate:                              # the CPU guessed "in bounds" and ran ahead
        cache.add(memory[index])               # touches a line chosen by the secret byte

def attacker(index):
    cache.clear()                              # flush
    victim(index, speculate=True)
    return next(v for v in range(256) if v in cache)      # reload: which line is fast?

print(bytes(attacker(len(public) + i) for i in range(len(SECRET))))
```

```text
b'K3Y'
```

**Meltdown** использовал то, что на уязвимых процессорах проверка прав доступа действовала позже спекулятивного чтения, позволяя читать память ядра. Защита — разделение таблиц страниц ядра и пользователя (KPTI).

## Справочник

| Уязвимость | CVE | Суть | Основные меры |
|---|---|---|---|
| Spectre v1 | CVE-2017-5753 | обход проверки границ | барьеры, маскирование индекса |
| Spectre v2 | CVE-2017-5715 | подмена цели косвенного перехода | retpoline, IBRS, IBPB |
| Meltdown | CVE-2017-5754 | чтение памяти ядра | KPTI |
| Rowhammer | — | переворот битов соседних строк DRAM | ECC, обновление строк |

| Инструмент | Что показывает |
|---|---|
| `cProfile` | функции Python |
| `tracemalloc` | выделения памяти |
| `perf stat` | аппаратные счётчики |
| `perf record` | выборки стеков |
| flame graph | где тратится время по стекам |

## Подвохи

### Компилятор выкинул работу

```python
import dis, io

buffer = io.StringIO()
dis.dis("2 * 3 * 7", file=buffer)
print("42" in buffer.getvalue(), "BINARY_OP" in buffer.getvalue())
```

```text
True False
```

Константное выражение вычислено заранее: бенчмарк мерит не то, что кажется.

### Скоординированное упущение

```python
def measured(stall_at, stall_ms, interval=10, n=100):
    closed_loop = [stall_ms if i == stall_at else 1 for i in range(n)]     # waits, then sends the next
    open_loop = closed_loop[:]
    for k in range(1, stall_ms // interval):
        if stall_at + k < n:
            open_loop[stall_at + k] = stall_ms - k * interval              # requests that should have been sent
    return sum(x > 100 for x in closed_loop), sum(x > 100 for x in open_loop)

print(measured(50, 400))
```

```text
(1, 30)
```

Генератор, ждущий ответа перед следующим запросом, не отправляет запросы во время зависания и приукрашивает задержки.

### Защита маскированием

```python
def safe_index(index, size):
    mask = -(index < size)            # all ones or zero, with no branch to mispredict
    return index & mask

print(safe_index(3, 16), safe_index(19, 16))
```

```text
3 0
```

Идея: индекс вне границ обнуляется без перехода. В настоящем коде это делают примитивы компилятора и ядра.

### Меры стоят производительности

Отключать их ради скорости допустимо только там, где весь исполняемый код доверен; на общих хостах — нет.

## Компромиссы и альтернативы

- **Инструментирование или выборки:** первое точно считает вызовы и искажает время, вторые дёшевы и статистичны.
- **Микробенчмарк или нагрузочный тест:** первый изолирует эффект, второй показывает систему.
- **Безопасность или скорость:** изоляция от спекуляции небесплатна.

## Вопросы с собеседований

**1. С чего начинать оптимизацию?**

<details><summary>Ответ</summary>

С измерения и цели.

</details>

**2. Почему p99 важнее среднего?**

<details><summary>Ответ</summary>

Он описывает опыт самых медленных запросов, а их много при большом трафике.

</details>

**3. Что такое IPC и о чём говорит низкий?**

<details><summary>Ответ</summary>

Инструкции за такт; низкий — ожидание памяти или зависимости.

</details>

**4. Что такое flame graph?**

<details><summary>Ответ</summary>

Визуализация агрегированных стеков, ширина — доля времени.

</details>

**5. Что такое побочный канал?**

<details><summary>Ответ</summary>

Утечка через время, кеш, энергию, а не через интерфейс.

</details>

**6. Чем Spectre отличается от Meltdown?**

<details><summary>Ответ</summary>

Spectre заставляет жертву спекулятивно обратиться к своим данным, Meltdown читает защищённую память из кода атакующего.

</details>

**7. Как сравнивать секреты?**

<details><summary>Ответ</summary>

Функциями постоянного времени, например `hmac.compare_digest`.

</details>

**8. Почему браузеры снизили точность таймеров?**

<details><summary>Ответ</summary>

Чтобы затруднить измерение кеша из скриптов.

</details>

**9. Что такое прогрев?**

<details><summary>Ответ</summary>

Период заполнения кешей и компиляции JIT перед стабильной работой.

</details>

**10. Как проверить регрессию производительности?**

<details><summary>Ответ</summary>

Повторяемые бенчмарки в CI с порогом и сравнением распределений.

</details>

## Шпаргалка

| Вопрос | Инструмент |
|---|---|
| что быстрее | `timeit` |
| где время | профилировщик |
| почему медленно | `perf stat` |
| куда память | `tracemalloc` |
| как под нагрузкой | нагрузочный тест |

## Связанные материалы

- [Типичные криптоатаки](../../../cryptography/modules/11-attacks-and-pitfalls/overview.ru.md)
- [Безопасность ОС](../../../operating-systems/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: Spectre side channels](https://docs.kernel.org/admin-guide/hw-vuln/spectre.html)
- [Meltdown and Spectre](https://meltdownattack.com/)
- [Python: hmac.compare_digest](https://docs.python.org/3/library/hmac.html#hmac.compare_digest)
