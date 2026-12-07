---
title: "Chat with Claude: expert"
lang: en
track: claude
kind: recipe
doc: expert
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Chat with Claude: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Parameter reference

| Parameter | Purpose |
|---|---|
| `model`, `max_tokens`, `messages` | required |
| `system` | instructions: a string or a list of blocks |
| `stop_sequences` | your own stop strings |
| `temperature`, `top_p`, `top_k` | sampling; restricted on some newer models |
| `thinking`, `output_config` | reasoning, effort, output format |
| `tools`, `tool_choice` | tools |
| `metadata.user_id` | an anonymised user identifier |
| `stream` | streaming |
| `service_tier` | service tier |

> ⚠️ Check: which parameters are accepted depends on the model; check the documentation of the chosen model.

## Storing sessions

SDK objects are pydantic models: turn them into dicts before saving.

```python
import json
from fake import FakeAPI, message, text

api = FakeAPI(message([text("saved")]))
reply = api.client().messages.create(model="claude-sonnet-5-5", max_tokens=100,
                                     messages=[{"role": "user", "content": "hi"}])
history = [{"role": "user", "content": "hi"}, {"role": "assistant", "content": reply.content}]

try:
    json.dumps(history)
except TypeError as e:
    print("TypeError:", e)

plain = [history[0], {"role": "assistant", "content": [b.model_dump(exclude_none=True) for b in reply.content]}]
print(json.dumps(plain))
```

```text
TypeError: Object of type TextBlock is not JSON serializable
[{"role": "user", "content": "hi"}, {"role": "assistant", "content": [{"text": "saved", "type": "text"}]}]
```

In production keep sessions in a database keyed by user, check ownership on load, set a retention period and do not write conversation content to logs needlessly.

## Scale and edge cases

- **Two simultaneous requests in one session** garble the history — serialise per session.
- **A broken stream:** do not append a partial reply as if complete.
- **Counting tokens every turn** is an extra call; estimate from the previous `usage` and count only near the threshold.
- **Rate limits:** honour `retry-after`, queue requests.
- **Injections:** user and document text must not change the application's permissions.
- **The first message after trimming** should come from the user.

## Trade-offs

- **A full history** is more accurate and costlier; **trimming** is cheaper and forgetful.
- **Streaming** improves perceived speed and complicates error handling.
- **Storing yourself** gives control, **managed sessions** mean less code.

## Interview questions

<details><summary>1. Does the Messages API store history?</summary>

No, you send it every time.

→ [basics](basics.en.md#two-turns-of-a-conversation)

</details>

<details><summary>2. Where are system instructions given?</summary>

In the `system` parameter.

→ [basics](basics.en.md#two-turns-of-a-conversation)

</details>

<details><summary>3. What does `get_final_message()` give?</summary>

The complete message after the stream.

→ [basics](basics.en.md#streaming)

</details>

<details><summary>4. What does a `max_tokens` stop reason mean?</summary>

The reply was cut by the limit.

→ [basics](basics.en.md#stop-reasons)

</details>

<details><summary>5. How to fit history into a budget?</summary>

Count tokens and drop old pairs or summarise.

→ [advanced](advanced.en.md#a-session-with-a-context-budget)

</details>

<details><summary>6. What to do with the question after a failed call?</summary>

Remove it or retry, leaving no inconsistency.

→ [advanced](advanced.en.md#errors-and-a-truncated-reply)

</details>

<details><summary>7. Which pairs must not be split?</summary>

`tool_use` and `tool_result`.

→ [advanced](advanced.en.md#what-to-do-with-a-long-history)

</details>

<details><summary>8. How to compute total input with caching?</summary>

`input_tokens` + cache read + cache write.

→ [advanced](advanced.en.md#caching-the-prefix)

</details>

<details><summary>9. Why does `json.dumps(history)` fail?</summary>

Reply blocks are pydantic objects.

→ [expert](expert.en.md#storing-sessions)

</details>

<details><summary>10. Why are parallel requests in a session dangerous?</summary>

The history gets interleaved.

→ [expert](expert.en.md#scale-and-edge-cases)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Messages API](../../modules/02-messages-api/overview.en.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.en.md)
- [13 · Compaction and long context](../../modules/13-long-context/overview.en.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.en.md)

## Sources

- [Messages API](https://platform.claude.com/docs/en/api/messages)
- [Streaming messages](https://platform.claude.com/docs/en/build-with-claude/streaming)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Handling stop reasons](https://platform.claude.com/docs/en/build-with-claude/handling-stop-reasons)
- [Python SDK](https://github.com/anthropics/anthropic-sdk-python)
