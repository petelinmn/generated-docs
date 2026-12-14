---
title: "SIMD и GPU: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD и GPU: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**SIMT.** У NVIDIA потоки выполняются группами по 32 (warp), у AMD — по 32 или 64 (wavefront). Задержки памяти GPU скрывает не предсказанием, а переключением между группами.

**Редукция деревом** превращает `n` последовательных сложений в `log n` параллельных шагов.

```python
def parallel_sum(values):
    steps = 0
    while len(values) > 1:
        values = [sum(values[i:i + 2]) for i in range(0, len(values), 2)]    # independent pairs
        steps += 1
    return values[0], steps

print(parallel_sum(list(range(1024))))
```

```text
(523776, 10)
```

## Справочник

| Набор инструкций | Ширина | Где |
|---|---|---|
| SSE2 | 128 бит | базовый для x86-64 |
| AVX2 | 256 бит | большинство современных x86 |
| AVX-512 | 512 бит | часть серверных и настольных x86 |
| NEON | 128 бит | ARM64 |
| SVE | 128–2048 бит, шаг 128 | часть ARM-серверов |

| | CPU | GPU |
|---|---|---|
| ядра | немного сложных | тысячи простых исполнительных блоков |
| цель | малая задержка | высокая пропускная способность |
| ветвления | предсказываются | дорогое расхождение |
| память | большая, с кешами | своя, с высокой пропускной способностью |

## Подвохи

### Зависимость по цепочке

```python
def add_prefix(a, width):
    a = a[:]
    for i in range(0, len(a) - 1, width):
        chunk = a[i:i + width]                         # all lanes read before anyone writes
        for j, v in enumerate(chunk):
            if i + j + 1 < len(a):
                a[i + j + 1] += v
    return a

print(add_prefix([1, 1, 1, 1, 1], 1))
print(add_prefix([1, 1, 1, 1, 1], 4))
```

```text
[1, 2, 3, 4, 5]
[1, 2, 2, 2, 2]
```

Векторное выполнение читает старые значения и даёт другой ответ — поэтому компилятор такой цикл не векторизует.

### Порядок суммирования

```python
xs = [1e16, 1.0, -1e16, 1.0]
sequential = 0.0
for x in xs:
    sequential += x
lanes = [0.0, 0.0]
for i, x in enumerate(xs):
    lanes[i % 2] += x
print(sequential, lanes[0] + lanes[1])
```

```text
1.0 2.0
```

Две дорожки складывают в другом порядке и получают другой результат.

### Одинарная точность

```python
import struct

def f32(x):
    return struct.unpack("f", struct.pack("f", x))[0]       # round to single precision

total = 0.0
for _ in range(100_000):
    total = f32(total + f32(0.1))
print(round(total, 2), round(sum([0.1] * 100_000), 2))
```

```text
9998.56 10000.0
```

### Понижение частоты

На некоторых процессорах интенсивное использование широких векторов снижает частоту, и выигрыш меньше ожидаемого.

## Компромиссы и альтернативы

- **Интринсики или автовекторизация:** первые дают контроль, но не переносимы.
- **Точность или скорость:** `float32` и `float16` вдвое-вчетверо уплотняют данные, теряя разряды.
- **GPU или CPU:** зависит от объёма, ветвистости и стоимости переноса.

## Вопросы с собеседований

**1. Что такое SIMD?**

<details><summary>Ответ</summary>

Одна инструкция над несколькими данными.

</details>

**2. Сколько float32 в регистре AVX2?**

<details><summary>Ответ</summary>

8\.

</details>

**3. Что мешает автовекторизации?**

<details><summary>Ответ</summary>

Зависимости, возможное пересечение массивов, вызовы функций, сложные выходы из цикла.

</details>

**4. Что такое расхождение на GPU?**

<details><summary>Ответ</summary>

Потоки группы идут разными путями, и пути выполняются по очереди.

</details>

**5. Почему матричное умножение любит GPU?**

<details><summary>Ответ</summary>

Много независимых одинаковых операций на единицу перенесённых данных.

</details>

**6. Что такое редукция?**

<details><summary>Ответ</summary>

Свёртка массива в одно значение ассоциативной операцией.

</details>

**7. SoA или AoS для SIMD?**

<details><summary>Ответ</summary>

Структура массивов: значения одного поля лежат подряд.

</details>

**8. Как проверить поддержку набора инструкций?**

<details><summary>Ответ</summary>

Запросить возможности процессора во время выполнения.

</details>

**9. Что даёт NumPy?**

<details><summary>Ответ</summary>

Операции над массивами в скомпилированном коде, частично векторизованные.

</details>

**10. Почему маленькая задача на GPU медленнее?**

<details><summary>Ответ</summary>

Запуск и копирование дороже самих вычислений.

</details>

## Шпаргалка

| Признак задачи | Куда |
|---|---|
| мало данных, ветвления | CPU, скаляр |
| большой однородный массив | SIMD |
| огромные матрицы | GPU |
| независимые разные задачи | потоки |

## Связанные материалы

- [Нейросети и LLM](../../../llm/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [NVIDIA: CUDA C++ Programming Guide](https://docs.nvidia.com/cuda/cuda-c-programming-guide/index.html)
- [.NET: Use SIMD-accelerated types](https://learn.microsoft.com/en-us/dotnet/standard/simd)
- [Linux kernel: Scalable Vector Extension on AArch64](https://docs.kernel.org/arch/arm64/sve.html)
