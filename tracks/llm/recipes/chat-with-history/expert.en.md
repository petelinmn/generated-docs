---
title: "A chatbot with history: expert"
lang: en
track: llm
kind: recipe
doc: expert
slug: chat-with-history
part: 1
tags: [chat, conversation-history, context-window, streaming, sqlite]
versions: "Python 3.12+, SmolLM2 tokenizer"
status: draft
updated: 2026-12-07
---

# A chatbot with history: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Parallel requests in one session

```python
import asyncio
from collections import defaultdict

locks = defaultdict(asyncio.Lock)


async def turn(session, history, question, delay, lock):
    async def body():
        history.append(question)
        await asyncio.sleep(delay)              # the model call
        history.append("re:" + question)
    if lock:
        async with locks[session]:
            await body()
    else:
        await body()


async def main(lock):
    history = []
    await asyncio.gather(turn("s", history, "a", 0.02, lock), turn("s", history, "b", 0.01, lock))
    return history


print("without lock:", asyncio.run(main(False)))
locks.clear()
print("with lock:   ", asyncio.run(main(True)))
```

```text
without lock: ['a', 'b', 're:b', 're:a']
with lock:    ['a', 're:a', 'b', 're:b']
```

Without a lock the turns interleaved and a reply landed after another question. With several instances use a distributed lock or check a session version on write.

## Memory strategies

| Strategy | Pros | Cons |
|---|---|---|
| Full history | accuracy | cost and latency grow |
| Sliding window | simple | forgets the start |
| Summary plus window | keeps the gist cheaply | an extra call, distortion |
| Facts in a database | precise fields | needs extraction |
| Search over past messages | large memory | may retrieve the wrong thing |

## Production

- Limits on input length and request rate per user.
- Retention period and deletion on request.
- Do not write conversation content to ordinary logs.
- Timeout and stream cancellation when the client leaves.
- Metrics: tokens, cost, time to first token.
- Moderation and injection defences suited to the task.

## Gotchas

- Cutting between a tool call and its result breaks the request.
- A frequently changing system prompt (for example with the current time first) defeats prefix caching.
- Counting by characters errs badly across languages.
- A reply cut by the limit must be marked, not passed off as complete.
- A retry after a timeout may store a turn twice.

## Interview questions

<details><summary>1. Where does chat memory live?</summary>

In your application.

→ [basics](basics.en.md#history)

</details>

<details><summary>2. What to append when streaming?</summary>

Only the finished reply.

→ [basics](basics.en.md#streaming)

</details>

<details><summary>3. Where must user input not go?</summary>

Into `system`.

→ [basics](basics.en.md#roles)

</details>

<details><summary>4. What to count tokens with?</summary>

The target model's tokenizer or API.

→ [advanced](advanced.en.md#a-token-budget)

</details>

<details><summary>5. The downside of summarising?</summary>

Distortion and an extra call.

→ [advanced](advanced.en.md#summarising-the-old-part)

</details>

<details><summary>6. Why filter by owner?</summary>

Not to hand out someone else's session.

→ [advanced](advanced.en.md#storing-sessions)

</details>

<details><summary>7. What happens without a session lock?</summary>

Turns interleave.

→ [expert](expert.en.md#parallel-requests-in-one-session)

</details>

<details><summary>8. What to limit per user?</summary>

Request rate and size.

→ [expert](expert.en.md#production)

</details>

<details><summary>9. Why is a timestamp at the top of the system prompt harmful?</summary>

The prefix changes and the cache misses.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. How to avoid storing a turn twice?</summary>

A request id with a uniqueness constraint.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Working with APIs](../../modules/03-llm-apis/overview.en.md)
- [12 · Context engineering](../../modules/12-context-engineering/overview.en.md)
- [Provider SDKs](../../libraries/provider-sdks/overview.en.md)
- [Chat with Claude](../../../claude/recipes/chat-with-history/overview.en.md)

## Sources

- [OpenAI conversation state](https://platform.openai.com/docs/guides/conversation-state)
- [Anthropic Messages API](https://platform.claude.com/docs/en/api/messages)
- [Chat templates](https://huggingface.co/docs/transformers/chat_templating)
- [Python sqlite3](https://docs.python.org/3/library/sqlite3.html)
