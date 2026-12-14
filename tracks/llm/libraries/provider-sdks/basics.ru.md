---
title: "SDK провайдеров: базовая теория"
lang: ru
track: llm
kind: library
doc: basics
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# SDK провайдеров: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Транспорт из `fakes.py` подставляет настоящим клиентам заготовленные HTTP-ответы. `MODEL` обозначает имя модели OpenAI: возьмите актуальное из документации.

## Установка и ключи

```bash
uv add anthropic openai
export ANTHROPIC_API_KEY=...      # never commit keys
export OPENAI_API_KEY=...
```

## Один запрос в двух SDK

```python
from fakes import LOG, claude, claude_reply, gpt, gpt_reply

a = claude(claude_reply("Hello from Claude"))
r = a.messages.create(model="claude-sonnet-5-5", max_tokens=100, system="Be brief.",
                      messages=[{"role": "user", "content": "Hi"}])
print(r.content[0].text, r.stop_reason, r.usage.input_tokens, r.usage.output_tokens)

o = gpt(gpt_reply("Hello from GPT"))
r = o.responses.create(model="MODEL", instructions="Be brief.", input="Hi")
print(r.output_text, r.status, r.usage.input_tokens, r.usage.output_tokens)

for path, body in LOG:
    print(path, sorted(body))
```

```text
Hello from Claude end_turn 12 5
Hello from GPT completed 12 5
/v1/messages ['max_tokens', 'messages', 'model', 'system']
/v1/responses ['input', 'instructions', 'model']
```

| Смысл | Anthropic Messages | OpenAI Responses |
|---|---|---|
| Инструкции | `system` | `instructions` |
| Вход | `messages` | `input` |
| Лимит ответа | `max_tokens`, обязателен | `max_output_tokens`, необязателен |
| Текст ответа | блоки `content` | `output_text` |
| Конец генерации | `stop_reason` | `status` |

## Chat Completions

Многие провайдеры и локальные серверы повторяют более ранний формат OpenAI:

```python
from fakes import gpt

reply = (200, {"id": "c1", "object": "chat.completion", "created": 0, "model": "MODEL",
               "choices": [{"index": 0, "finish_reason": "stop", "message": {"role": "assistant", "content": "hi"}}],
               "usage": {"prompt_tokens": 3, "completion_tokens": 1, "total_tokens": 4}})
r = gpt(reply).chat.completions.create(model="MODEL", messages=[
    {"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}])
print(r.choices[0].message.content, r.choices[0].finish_reason, r.usage.prompt_tokens)
```

```text
hi stop 3
```

Совместимость обычно неполная: проверяйте параметры, инструменты и структурированный вывод у конкретного сервера.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Работа с API](../../modules/03-llm-apis/overview.ru.md)
- [15 · LLM в production](../../modules/15-production/overview.ru.md)
- [Anthropic SDK](../../../claude/libraries/anthropic-sdk/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)

## Источники

- [Anthropic Python SDK](https://github.com/anthropics/anthropic-sdk-python)
- [OpenAI Python SDK](https://github.com/openai/openai-python)
- [Anthropic API errors](https://platform.claude.com/docs/en/api/errors)
- [OpenAI error codes](https://platform.openai.com/docs/guides/error-codes)
- [OpenAI Responses API](https://platform.openai.com/docs/api-reference/responses)
