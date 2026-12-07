---
title: "Чат с Claude: экспертная теория"
lang: ru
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

# Чат с Claude: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник параметров

| Параметр | Назначение |
|---|---|
| `model`, `max_tokens`, `messages` | обязательные |
| `system` | инструкции: строка или список блоков |
| `stop_sequences` | свои стоп-строки |
| `temperature`, `top_p`, `top_k` | выборка; у части новых моделей ограничены |
| `thinking`, `output_config` | рассуждение, effort, формат вывода |
| `tools`, `tool_choice` | инструменты |
| `metadata.user_id` | обезличенный идентификатор пользователя |
| `stream` | стриминг |
| `service_tier` | уровень обслуживания |

> ⚠️ Проверить: допустимость параметров зависит от модели; сверяйтесь с документацией выбранной модели.

## Хранение сессий

Объекты SDK — это pydantic-модели: перед сохранением их превращают в словари.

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

В production храните сессии в БД с ключом пользователя, проверяйте владельца при загрузке, задайте срок хранения и не пишите содержимое разговоров в логи без нужды.

## Масштаб и крайние случаи

- **Два запроса в одной сессии одновременно** перепутают историю — сериализуйте по сессии.
- **Обрыв стрима:** частичный ответ не добавляйте в историю как законченный.
- **Подсчёт токенов на каждом ходу** — лишний вызов; можно оценивать по `usage` прошлого ответа и считать только у порога.
- **Rate limits:** уважайте `retry-after`, ставьте очередь.
- **Инъекции:** текст пользователя и документов не должен менять права приложения.
- **Первое сообщение после обрезки** должно быть от пользователя.

## Компромиссы

- **Полная история** точнее и дороже; **обрезка** дешевле и забывчивее.
- **Стриминг** улучшает восприятие и усложняет обработку ошибок.
- **Хранить у себя** даёт контроль, **управляемые сессии** — меньше кода.

## Вопросы с собеседований

<details><summary>1. Хранит ли Messages API историю?</summary>

Нет, вы присылаете её каждый раз.

→ [основы](basics.ru.md#два-хода-разговора)

</details>

<details><summary>2. Где задаются инструкции системе?</summary>

В параметре `system`.

→ [основы](basics.ru.md#два-хода-разговора)

</details>

<details><summary>3. Что даёт `get_final_message()`?</summary>

Полное сообщение после стрима.

→ [основы](basics.ru.md#стриминг)

</details>

<details><summary>4. Что значит `max_tokens` в `stop_reason`?</summary>

Ответ обрезан лимитом.

→ [основы](basics.ru.md#причины-остановки)

</details>

<details><summary>5. Как уложить историю в бюджет?</summary>

Считать токены и отбрасывать старые пары или суммаризировать.

→ [продвинутая](advanced.ru.md#сессия-с-бюджетом-контекста)

</details>

<details><summary>6. Что делать с вопросом после неудачного запроса?</summary>

Убрать из истории или повторить, не оставляя несогласованность.

→ [продвинутая](advanced.ru.md#ошибки-и-обрезанный-ответ)

</details>

<details><summary>7. Какие пары нельзя разрывать?</summary>

`tool_use` и `tool_result`.

→ [продвинутая](advanced.ru.md#что-делать-с-длинной-историей)

</details>

<details><summary>8. Как посчитать полный вход при кэше?</summary>

`input_tokens` + чтение + запись кэша.

→ [продвинутая](advanced.ru.md#кэширование-префикса)

</details>

<details><summary>9. Почему `json.dumps(history)` падает?</summary>

Блоки ответа — объекты pydantic.

→ [эксперт](expert.ru.md#хранение-сессий)

</details>

<details><summary>10. Чем опасны параллельные запросы в сессии?</summary>

История перемешается.

→ [эксперт](expert.ru.md#масштаб-и-крайние-случаи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Messages API](../../modules/02-messages-api/overview.ru.md)
- [05 · Prompt caching](../../modules/05-prompt-caching/overview.ru.md)
- [13 · Компактизация и длинный контекст](../../modules/13-long-context/overview.ru.md)
- [Anthropic SDK](../../libraries/anthropic-sdk/overview.ru.md)

## Источники

- [Messages API](https://platform.claude.com/docs/en/api/messages)
- [Streaming messages](https://platform.claude.com/docs/en/build-with-claude/streaming)
- [Token counting](https://platform.claude.com/docs/en/build-with-claude/token-counting)
- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Handling stop reasons](https://platform.claude.com/docs/en/build-with-claude/handling-stop-reasons)
- [Python SDK](https://github.com/anthropics/anthropic-sdk-python)
