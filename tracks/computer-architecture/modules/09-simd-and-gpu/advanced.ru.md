---
title: "SIMD и GPU: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 09-simd-and-gpu
part: 3
tags: [computer-science, computer-architecture, simd, vectorization, gpu, data-parallelism]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# SIMD и GPU: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Маски вместо ветвлений

Все дорожки выполняют оба действия, а маска выбирает результат.

```python
values = [3, -1, 4, -5]
mask = [v < 0 for v in values]                        # all lanes evaluate the condition
negated = [-v for v in values]                        # all lanes compute the branch
result = [n if m else v for v, n, m in zip(values, negated, mask)]    # blend
print(mask, result)
```

```text
[False, True, False, True] [3, 1, 4, 5]
```

## Модель GPU

Программа-ядро (kernel) запускается для каждого элемента; потоки объединены в группы, которым нужна общая инструкция.

```python
def launch(kernel, size, group):
    for start in range(0, size, group):              # groups are independent
        for local in range(group):
            if start + local < size:
                kernel(start + local)                 # every thread runs the same code

data = [1, 2, 3, 4, 5]
out = [0] * len(data)

def square(i):
    out[i] = data[i] ** 2

launch(square, len(data), group=4)
print(out)
```

```text
[1, 4, 9, 16, 25]
```

## Расхождение потоков

Если внутри группы потоки идут по разным ветвям, ветви выполняются по очереди.

```python
def utilization(flags):
    useful = work = 0
    for taken in (True, False):                       # both paths run one after another
        active = [f == taken for f in flags]
        if any(active):
            useful += sum(active)
            work += len(flags)
    return useful / work

print(utilization([True] * 32), utilization([True, False] * 16))
```

```text
1.0 0.5
```

## Когда выносить на GPU

Числа в модели условны, но вывод общий: на малых объёмах запуск и перенос дороже вычислений.

```python
def seconds(n, cpu_ns=1.0, gpu_ns=0.01, transfer_ns_per_item=0.5, launch_us=10):
    cpu = n * cpu_ns * 1e-9
    gpu = launch_us * 1e-6 + n * (gpu_ns + transfer_ns_per_item) * 1e-9
    return cpu, gpu

for n in (1_000, 100_000, 10_000_000):
    cpu, gpu = seconds(n)
    print(n, "gpu" if gpu < cpu else "cpu")
```

```text
1000 cpu
100000 gpu
10000000 gpu
```

## Лучшие практики

- Хранить данные плотно и по полям.
- Сначала использовать готовые библиотеки.
- Минимизировать переносы между CPU и GPU.

## Частые ошибки

- ❌ Копировать на GPU на каждом шаге → ✅ держать данные там.
- ❌ Зависимость между соседними итерациями → ✅ переформулировать алгоритм.

## Сравнение с другими треками

Потоки дают параллелизм по задачам, SIMD и GPU — по данным; их комбинируют.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Многоядерность](../08-multicore-and-memory-models/overview.ru.md)

## Источники

- [NVIDIA: CUDA C++ Programming Guide](https://docs.nvidia.com/cuda/cuda-c-programming-guide/index.html)
- [NumPy: Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
