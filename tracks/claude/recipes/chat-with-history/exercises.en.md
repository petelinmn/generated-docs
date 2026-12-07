---
title: "Exercises: Chat with Claude"
lang: en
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

# Exercises: Chat with Claude

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A usage counter

**Task:** accumulate input and output tokens over two turns.

**Expected result:** `40 20`.

<details><summary>Hint</summary>

`reply.usage`.

</details>

<details><summary>Solution</summary>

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

## 2. Assemble a stream

**Task:** join the text from `text_stream` and compare with the final message.

**Expected result:** `True`.

<details><summary>Hint</summary>

`"".join`.

</details>

<details><summary>Solution</summary>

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

## 3. Trim by turn count

**Task:** write a function keeping the last `n` pairs and the new question.

**Expected result:** a user message comes first.

<details><summary>Hint</summary>

slice from the end.

</details>

<details><summary>Solution</summary>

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
