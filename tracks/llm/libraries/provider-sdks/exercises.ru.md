---
title: "Упражнения: SDK провайдеров"
lang: ru
track: llm
kind: library
doc: exercises
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Упражнения: SDK провайдеров

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Единый учёт расхода

**Задача:** сложите `usage` из ответов двух форматов.

**Ожидаемый результат:** `(22, 8)`.

<details><summary>Подсказка</summary>

берите то имя поля, которое есть.

</details>

<details><summary>Решение</summary>

```python
def tokens(usage):
    return (usage.get("input_tokens", usage.get("prompt_tokens", 0)),
            usage.get("output_tokens", usage.get("completion_tokens", 0)))

total = [sum(x) for x in zip(tokens({"input_tokens": 12, "output_tokens": 5}),
                             tokens({"prompt_tokens": 10, "completion_tokens": 3}))]
print(tuple(total))
```

```text
(22, 8)
```

</details>

## 2. Запасной провайдер

**Задача:** вызовите второй адаптер, если первый бросил исключение соединения.

**Ожидаемый результат:** `backup`.

<details><summary>Подсказка</summary>

перехватывайте только временные ошибки.

</details>

<details><summary>Решение</summary>

```python
def primary(prompt):
    raise ConnectionError("down")

def backup(prompt):
    return "backup"

def ask(prompt, providers=(primary, backup)):
    for provider in providers:
        try:
            return provider(prompt)
        except ConnectionError:
            continue
    raise RuntimeError("all providers failed")

print(ask("hi"))
```

```text
backup
```

</details>

## 3. Экспоненциальная задержка

**Задача:** посчитайте задержки для 4 попыток с базой 0.5 и пределом 3 секунды.

**Ожидаемый результат:** `[0.5, 1.0, 2.0, 3]`.

<details><summary>Подсказка</summary>

`min(cap, base * 2**i)`.

</details>

<details><summary>Решение</summary>

```python
print([min(3, 0.5 * 2**i) for i in range(4)])
```

```text
[0.5, 1.0, 2.0, 3]
```

</details>
