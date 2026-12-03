---
title: "Упражнения: работа с API LLM"
lang: ru
track: llm
kind: module
doc: exercises
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Упражнения: работа с API LLM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Опирайтесь на [продвинутую теорию](advanced.ru.md).

## 1. 🟢 Ключ из окружения

**Задача:** напишите `get_key(env)`, который читает `LLM_API_KEY` и выбрасывает `RuntimeError`, если ключа нет.

**Ожидаемый результат:** сообщение `LLM_API_KEY is not set` и значение `k`.

<details><summary>Подсказка</summary>

Принимайте словарь окружения параметром, чтобы функцию было просто тестировать.

</details>

<details><summary>Решение</summary>

```python
import os

def get_key(env=os.environ):
    key = env.get("LLM_API_KEY")
    if not key:
        raise RuntimeError("LLM_API_KEY is not set")
    return key

try: get_key({})
except RuntimeError as e: print(e)             # LLM_API_KEY is not set
print(get_key({"LLM_API_KEY": "k"}))           # k
```

</details>

## 2. 🟢 История диалога

**Задача:** напишите `append_turn(history, user, answer)`, возвращающую новую историю.

**Ожидаемый результат:** после двух ходов 4 сообщения, последнее — `ok`.

<details><summary>Подсказка</summary>

Не изменяйте исходный список: верните новый.

</details>

<details><summary>Решение</summary>

```python
def append_turn(history, user, answer):
    return history + [{"role": "user", "content": user}, {"role": "assistant", "content": answer}]

h = []
h = append_turn(h, "hi", "hello"); h = append_turn(h, "bye", "ok")
print(len(h), h[-1]["content"])   # 4 ok
```

</details>

## 3. 🟡 Какие ошибки повторять

**Задача:** реализуйте `should_retry(status)`: повторять 429 и 5xx.

**Ожидаемый результат:** для 400, 401, 429, 500, 503 — `False, False, True, True, True`.

<details><summary>Подсказка</summary>

Диапазон 5xx — `500 <= status < 600`.

</details>

<details><summary>Решение</summary>

```python
def should_retry(status):
    return status == 429 or 500 <= status < 600

print([should_retry(s) for s in (400, 401, 429, 500, 503)])   # [False, False, True, True, True]
```

</details>

## 4. 🔴 Экспоненциальная задержка с пределом

**Задача:** реализуйте `backoff(n, base, cap)` без случайности: `min(cap, base * 2**n)`; добавьте полный джиттер как отдельную функцию и объясните, почему сумма «ждём и случайность» лучше чистой экспоненты.

**Ожидаемый результат:** для `n=0..6`, `base=1`, `cap=30` — `1, 2, 4, 8, 16, 30, 30`.

<details><summary>Подсказка</summary>

Джиттер — `random.uniform(0, backoff(n))`; зерно передавайте параметром.

</details>

<details><summary>Решение</summary>

```python
def backoff(n, base=1.0, cap=30.0):
    return min(cap, base * 2 ** n)

print([backoff(n) for n in range(7)])   # [1.0, 2.0, 4.0, 8.0, 16.0, 30.0, 30.0]
```

Случайность размазывает повторы многих клиентов по времени, чистая экспонента заставляет их повторять синхронно.

</details>
