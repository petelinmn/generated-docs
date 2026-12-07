---
title: "Агент с инструментами: экспертная теория"
lang: ru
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

# Агент с инструментами: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник

| Элемент | Значение |
|---|---|
| `tool_choice: auto` | модель решает сама (по умолчанию) |
| `tool_choice: any` | обязана вызвать какой-то инструмент |
| `tool_choice: tool` | конкретный инструмент |
| `tool_choice: none` | инструменты запрещены |
| `disable_parallel_tool_use` | не больше одного вызова за ответ |
| `strict` | вход строго по схеме |
| `tool_result.content` | строка или блоки (текст, изображения, документы) |
| `is_error` | вызов не удался |
| Server tools | web search, web fetch, code execution — выполняются на стороне Anthropic |
| `stop_reason: pause_turn` | серверный цикл приостановлен: отправить ответ обратно |

> ⚠️ Проверить: ограничения `tool_choice` при extended thinking и состав server tools зависят от модели и версии API; здесь не проверялись.

## Надёжность и безопасность

- **Идемпотентность:** повтор запроса не должен создавать второй заказ — передавайте ключ операции.
- **Таймауты** на каждый инструмент и общий бюджет на задачу.
- **Prompt injection:** результат инструмента (веб-страница, письмо) — недоверенный текст; не давайте ему расширять права.
- **Минимум прав:** инструмент делает одно дело в пределах прав текущего пользователя.
- **Аудит:** логируйте вызовы, аргументы и решения о подтверждении.
- **Секреты** не должны попадать в результаты и описания.

## Подвохи

- **Пропущенный `tool_result`** или другой `tool_use_id` — запрос отклоняется.
- **Текст перед `tool_result`** в том же сообщении не допускается: результаты идут первыми.
- **Проверка только по `content[0]`** ломается: перед `tool_use` может быть текст.
- **`max_tokens` посреди `tool_use`** даёт неполный вызов — не выполняйте его.
- **Слишком много инструментов** ухудшает выбор и занимает контекст.

> ⚠️ Проверить: требования к порядку блоков и поведение при обрезанном вызове — по документации.

## Вопросы с собеседований

<details><summary>1. Кто выполняет инструмент?</summary>

Ваш код; модель только запрашивает.

→ [основы](basics.ru.md#агент-целиком)

</details>

<details><summary>2. Что связывает вызов и результат?</summary>

`tool_use_id`.

→ [основы](basics.ru.md#один-шаг-с-инструментом)

</details>

<details><summary>3. Когда цикл заканчивается?</summary>

Когда `stop_reason` не `tool_use`.

→ [основы](basics.ru.md#один-шаг-с-инструментом)

</details>

<details><summary>4. Что важно в описании инструмента?</summary>

Назначение, когда вызывать, эффекты и поля.

→ [основы](basics.ru.md#как-описать-инструмент)

</details>

<details><summary>5. Как сообщить об ошибке инструмента?</summary>

`tool_result` с `is_error: true`.

→ [продвинутая](advanced.ru.md#несколько-вызовов-и-ошибки)

</details>

<details><summary>6. Заменяет ли схема проверку аргументов?</summary>

Нет: бизнес-правила проверяет код.

→ [продвинутая](advanced.ru.md#проверка-аргументов)

</details>

<details><summary>7. Как защитить действия, меняющие данные?</summary>

Требовать подтверждение и проверять права в коде.

→ [продвинутая](advanced.ru.md#подтверждение-опасных-действий)

</details>

<details><summary>8. Зачем лимит шагов?</summary>

Против зацикливания и расходов.

→ [продвинутая](advanced.ru.md#лимит-шагов)

</details>

<details><summary>9. Что такое идемпотентность инструмента?</summary>

Повторный вызов не меняет результат второй раз.

→ [эксперт](expert.ru.md#надёжность-и-безопасность)

</details>

<details><summary>10. Почему результат инструмента недоверенный?</summary>

В нём могут быть инструкции от посторонних.

→ [эксперт](expert.ru.md#надёжность-и-безопасность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [07 · Tool use](../../modules/07-tool-use/overview.ru.md)
- [12 · Агенты и subagents](../../modules/12-agents/overview.ru.md)
- [16 · Security и compliance](../../modules/16-security/overview.ru.md)
- [Чат с Claude](../chat-with-history/overview.ru.md)

## Источники

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Python SDK helpers](https://github.com/anthropics/anthropic-sdk-python/blob/main/helpers.md)
