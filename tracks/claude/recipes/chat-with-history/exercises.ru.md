---
title: "Упражнения: Чат с Claude"
lang: ru
track: claude
kind: recipe
doc: exercises
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Упражнения: Чат с Claude

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Счётчик расхода

**Задача:** накопите входные и выходные токены за два хода.

**Ожидаемый результат:** `40 20`.

<details><summary>Подсказка</summary>

`reply.usage`.

</details>

<details><summary>Решение</summary>

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("a")]), message([text("b")]))
client, total_in, total_out = api.client(), 0, 0
for question in ("one", "two"):
    r = client.messages.create(model="claude-sonnet-5-5", max_tokens=100,
                               messages=[{"role": "user", "content": question}])
    total_in += r.usage.input_tokens
    total_out += r.usage.output_tokens
print(total_in, total_out)
```

```text
40 20
```

</details>

## 2. Собрать стрим

**Задача:** соберите текст из `text_stream` и сравните с финальным сообщением.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

`"".join`.

</details>

<details><summary>Решение</summary>

```python
from fake import FakeAPI, message, text

api = FakeAPI(message([text("one two three")]))
with api.client().messages.stream(model="claude-sonnet-5-5", max_tokens=100,
                                  messages=[{"role": "user", "content": "count"}]) as s:
    joined = "".join(s.text_stream)
    final = s.get_final_message()
print(joined == final.content[0].text)
```

```text
True
```

</details>

## 3. Обрезка по числу ходов

**Задача:** напишите функцию, оставляющую последние `n` пар и новый вопрос.

**Ожидаемый результат:** первым идёт сообщение пользователя.

<details><summary>Подсказка</summary>

срез с конца.

</details>

<details><summary>Решение</summary>

```python
def trim(history, n):
    return history[-(2 * n + 1):]

h = [{"role": r, "content": str(i)} for i, r in enumerate(["user", "assistant"] * 3 + ["user"])]
kept = trim(h, 1)
print([m["role"] for m in kept], [m["content"] for m in kept])
```

```text
['user', 'assistant', 'user'] ['4', '5', '6']
```

</details>
