---
title: "Агентные фреймворки: экспертная теория"
lang: ru
track: llm
kind: library
doc: expert
slug: agent-frameworks
part: 2
tags: [agents, agent-framework, tool-use, state-machine, human-in-the-loop]
versions: "Python 3.12+"
status: draft
updated: 2026-12-07
---

# Агентные фреймворки: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Критерии выбора

| Вопрос | Почему важен |
|---|---|
| Видно ли точный промпт и вызовы? | без этого нельзя отладить |
| Где хранится состояние? | восстановление и данные пользователей |
| Привязка к провайдеру? | возможность смены модели |
| Можно ли тестировать без модели? | CI без ключей |
| Стабильность API? | стоимость обновлений |
| Язык команды? | поддержка |

## Требования к production

1. Лимиты на шаги, время и деньги.
2. Идемпотентные инструменты с побочными эффектами.
3. Журнал каждого вызова модели и инструмента.
4. Минимальные права и изоляция выполнения.
5. Набор задач для регрессии после смены модели или версии фреймворка.

## Подвохи

- Абстракция прячет промпты, а проблема часто именно в них.
- Повторы фреймворка складываются с повторами SDK.
- Состояние старой версии может не загрузиться новой.
- Больше агентов — не значит лучше: контекст теряется на передачах.
- Паузу на подтверждение нужно проверять на стороне сервера, а не в интерфейсе.

## Компромиссы

**Свой цикл** — полный контроль и мало зависимостей, но всё остальное пишется вручную. **Фреймворк** — готовые механизмы ценой абстракций и обновлений. **Движок workflow** (например, Temporal) даёт надёжное выполнение долгих процессов, где вызов модели — лишь один из шагов.

## Вопросы с собеседований

<details><summary>1. Из чего состоит агентный цикл?</summary>

Модель, инструмент, результат, повтор, лимит.

→ [основы](basics.ru.md#цикл-целиком)

</details>

<details><summary>2. Зачем checkpoint?</summary>

Возобновить после сбоя или паузы.

→ [основы](basics.ru.md#что-добавляет-фреймворк)

</details>

<details><summary>3. Как сделать подтверждение человеком?</summary>

Сохранить состояние с ожидающим вызовом и продолжить после решения.

→ [продвинутая](advanced.ru.md#пауза-и-возобновление)

</details>

<details><summary>4. Чем граф лучше свободного агента?</summary>

Предсказуем и тестируем.

→ [продвинутая](advanced.ru.md#граф-вместо-свободного-выбора)

</details>

<details><summary>5. Цена нескольких агентов?</summary>

Больше вызовов, потери контекста, точки отказа.

→ [продвинутая](advanced.ru.md#несколько-агентов)

</details>

<details><summary>6. Первый вопрос при выборе фреймворка?</summary>

Видно ли, что отправляется модели.

→ [эксперт](expert.ru.md#критерии-выбора)

</details>

<details><summary>7. Почему инструменты должны быть идемпотентны?</summary>

Повторы и возобновления вызывают их снова.

→ [эксперт](expert.ru.md#требования-к-production)

</details>

<details><summary>8. Чем опасны вложенные повторы?</summary>

Умножают запросы и действия.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>9. Где проверять подтверждение?</summary>

На сервере.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Когда движок workflow вместо агентного фреймворка?</summary>

Для долгих надёжных процессов с одним из шагов — моделью.

→ [эксперт](expert.ru.md#компромиссы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [08 · Агенты](../../modules/08-agents/overview.ru.md)
- [05 · Tool use](../../modules/05-tool-use/overview.ru.md)
- [Агент с инструментами](../../recipes/agent-with-tools/overview.ru.md)
- [Claude Agent SDK](../../../claude/libraries/agent-sdk/overview.ru.md)

## Источники

- [Building effective agents](https://www.anthropic.com/engineering/building-effective-agents)
- [LangGraph](https://docs.langchain.com/oss/python/langgraph/overview)
- [Pydantic AI](https://ai.pydantic.dev/)
- [OpenAI Agents SDK](https://openai.github.io/openai-agents-python/)
- [Claude Agent SDK](https://platform.claude.com/docs/en/agent-sdk/overview)
- [Microsoft Agent Framework](https://learn.microsoft.com/en-us/agent-framework/overview/agent-framework-overview)
