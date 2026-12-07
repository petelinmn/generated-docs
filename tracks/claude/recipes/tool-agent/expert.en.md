---
title: "An agent with tools: expert"
lang: en
track: claude
kind: recipe
doc: expert
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# An agent with tools: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

| Element | Meaning |
|---|---|
| `tool_choice: auto` | the model decides (default) |
| `tool_choice: any` | it must call some tool |
| `tool_choice: tool` | a specific tool |
| `tool_choice: none` | tools forbidden |
| `disable_parallel_tool_use` | at most one call per reply |
| `strict` | input strictly by schema |
| `tool_result.content` | a string or blocks (text, images, documents) |
| `is_error` | the call failed |
| Server tools | web search, web fetch, code execution, run on Anthropic's side |
| `stop_reason: pause_turn` | the server loop paused: send the reply back |

> ⚠️ Check: `tool_choice` restrictions with extended thinking and the set of server tools depend on the model and API version; not checked here.

## Reliability and security

- **Idempotency:** a retried request must not create a second order — pass an operation key.
- **Timeouts** per tool and a total budget per task.
- **Prompt injection:** a tool result (a web page, an email) is untrusted text; do not let it widen permissions.
- **Least privilege:** a tool does one thing within the current user's rights.
- **Auditing:** log calls, arguments and approval decisions.
- **Secrets** must not appear in results or descriptions.

## Gotchas

- **A missing `tool_result`** or a wrong `tool_use_id` gets the request rejected.
- **Text before a `tool_result`** in the same message is not allowed: results come first.
- **Looking only at `content[0]`** breaks: text may precede a `tool_use`.
- **`max_tokens` in the middle of a `tool_use`** yields an incomplete call — do not execute it.
- **Too many tools** worsen selection and use context.

> ⚠️ Check: the block order requirement and the truncated-call behaviour follow the documentation.

## Interview questions

<details><summary>1. Who executes a tool?</summary>

Your code; the model only requests.

→ [basics](basics.en.md#the-whole-agent)

</details>

<details><summary>2. What links a call to its result?</summary>

`tool_use_id`.

→ [basics](basics.en.md#one-tool-step)

</details>

<details><summary>3. When does the loop end?</summary>

When `stop_reason` is not `tool_use`.

→ [basics](basics.en.md#one-tool-step)

</details>

<details><summary>4. What matters in a tool description?</summary>

Purpose, when to call, effects and fields.

→ [basics](basics.en.md#how-to-describe-a-tool)

</details>

<details><summary>5. How to report a tool error?</summary>

A `tool_result` with `is_error: true`.

→ [advanced](advanced.en.md#several-calls-and-errors)

</details>

<details><summary>6. Does the schema replace validation?</summary>

No: code checks business rules.

→ [advanced](advanced.en.md#argument-validation)

</details>

<details><summary>7. How to protect data-changing actions?</summary>

Require confirmation and check rights in code.

→ [advanced](advanced.en.md#confirming-dangerous-actions)

</details>

<details><summary>8. Why a step limit?</summary>

Against loops and cost.

→ [advanced](advanced.en.md#the-step-limit)

</details>

<details><summary>9. What is tool idempotency?</summary>

A repeated call does not apply the change twice.

→ [expert](expert.en.md#reliability-and-security)

</details>

<details><summary>10. Why is a tool result untrusted?</summary>

It may carry instructions from outsiders.

→ [expert](expert.en.md#reliability-and-security)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [07 · Tool use](../../modules/07-tool-use/overview.en.md)
- [12 · Agents and subagents](../../modules/12-agents/overview.en.md)
- [16 · Security and compliance](../../modules/16-security/overview.en.md)
- [Chat with Claude](../chat-with-history/overview.en.md)

## Sources

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Python SDK helpers](https://github.com/anthropics/anthropic-sdk-python/blob/main/helpers.md)
