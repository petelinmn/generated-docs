---
title: "Упражнения: Инференс и сервинг моделей"
lang: ru
track: llm
kind: module
doc: exercises
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (документация stable, декабрь 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Упражнения: Инференс и сервинг моделей

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Задержка ответа

**Задача:** посчитать задержку по TTFT 0,5 с, TPOT 20 мс и 201 выходному токену.

**Ожидаемый результат:** 4,5 с.

<details><summary>Подсказка</summary>

Первый токен входит в TTFT.

</details>

<details><summary>Решение</summary>

```python
def latency(ttft: float, tpot: float, output_tokens: int) -> float:
    return ttft + tpot * (output_tokens - 1)


print(latency(0.5, 0.02, 201))  # 4.5
```

</details>

## 2. 🟡 Сколько запросов помещается

**Задача:** по свободной памяти, байтам на токен и длине найти число одновременных запросов.

**Ожидаемый результат:** для 24 ГиБ, 131072 байт и 8192 токенов — 24.

<details><summary>Подсказка</summary>

Целочисленное деление.

</details>

<details><summary>Решение</summary>

```python
def max_requests(free_gib: int, bytes_per_token: int, tokens: int) -> int:
    return free_gib * 2**30 // (bytes_per_token * tokens)


print(max_requests(24, 131072, 8192))  # 24
```

Это нижняя оценка: кэш блоками и разная длина запросов позволяют больше.

</details>

## 3. 🔴 Симулятор с очередью

**Задача:** для непрерывного батчинга посчитать шаг, на котором завершился каждый запрос.

**Ожидаемый результат:** для длин `[3, 1, 1]` и батча 2 — `[3, 1, 2]`.

<details><summary>Подсказка</summary>

Храните пары «номер, остаток».

</details>

<details><summary>Решение</summary>

```python
def finish_steps(lengths: list[int], batch: int) -> list[int]:
    queue, running, done, step = list(enumerate(lengths)), [], [0] * len(lengths), 0
    while queue or running:
        while queue and len(running) < batch:
            running.append(queue.pop(0))
        step += 1
        running = [(i, left - 1) for i, left in running]
        for i, left in running:
            if left == 0:
                done[i] = step
        running = [(i, left) for i, left in running if left]
    return done


print(finish_steps([3, 1, 1], 2))  # [3, 1, 2]
```

</details>
