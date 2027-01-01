---
title: "Промпт-инжиниринг"
lang: ru
track: llm
kind: module
doc: overview
slug: 02-prompt-engineering
part: 1
levels: [1, 2, 3, 4]
tags: [llm,prompt-engineering,few-shot,system-prompt,structured-output,prompt-injection,evals]
versions: "Python 3.12+ (checked on 3.15); no provider specifics"
status: draft
updated: 2026-12-03
---

# Промпт-инжиниринг

🌐 **Русский** · [English](overview.en.md)

> Промпт — это интерфейс к модели: чем яснее роль, задача, формат и примеры, тем предсказуемее результат; качество промпта измеряют, а не угадывают.

## Коротко

**Промпт-инжиниринг** — это проектирование входа модели: инструкций, контекста, примеров и формата ответа. Хороший промпт ясен, конкретен, отделяет данные от инструкций и проверяется на наборе случаев. Это не «магические заклинания», а инженерия: гипотеза, правка, измерение.

## Ключевые идеи

- **Ясность важнее хитрости:** пишите так, как объясняли бы задачу новому сотруднику.
- **Роль и контекст:** кто отвечает, для кого и зачем.
- **Примеры (few-shot)** показывают формат лучше описания.
- **Формат ответа задаётся явно:** JSON, список, одно слово.
- **Данные отделяются от инструкций:** разделители и теги.
- **Рассуждение по шагам** помогает на сложных задачах.
- **Промпт тестируют:** набор случаев и метрика, а не одно удачное впечатление.

## Минимальный пример

```python
from string import Template

PROMPT = Template(
    "You are a $role.\n"
    "Task: $task\n"
    "Answer in $fmt.\n"
    "If the answer is not in the text, reply exactly: UNKNOWN.\n"
    "<text>\n$text\n</text>"
)

print(PROMPT.substitute(role="support analyst", task="classify the ticket as bug, question or request",
                        fmt="one word", text="The export button crashes the app."))
try:
    PROMPT.substitute(role="analyst")
except KeyError as e:
    print("missing field:", e)
```

```text
You are a support analyst.
Task: classify the ticket as bug, question or request
Answer in one word.
If the answer is not in the text, reply exactly: UNKNOWN.
<text>
The export button crashes the app.
</text>
missing field: 'task'
```

Шаблон фиксирует роль, задачу, формат, правило на случай отсутствия ответа и тег для данных. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Ответ нестабилен по формату | уточнить формат, добавить примеры |
| Нужны данные, которых нет у модели | дать их в контексте, а не просить вспомнить |
| Задача решается кодом | не использовать модель |
| Нужна гарантия формата | структурированный вывод и проверка кодом ([модуль 03](../03-llm-apis/overview.ru.md)) |

- ❌ Не добавляйте угрозы и капс «на всякий случай»: измеряйте эффект.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структура промпта, роль, формат, few-shot |
| [2. Продвинутая теория](advanced.ru.md) | рассуждение, разделители, итерации, оценка |
| [3. Экспертная теория](expert.ru.md) | справочник приёмов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 02-prompt-engineering level 5` |
| 6. Тесты | пока не созданы — `/learn llm 02-prompt-engineering level 6` |

## Связанные материалы

- Раньше: [01 · Как работают LLM](../01-how-llms-work/overview.ru.md)
- Дальше: [03 · Работа с API](../03-llm-apis/overview.ru.md)
- В треке Claude: [Промпт-инжиниринг для Claude](../../../claude/modules/03-prompt-engineering/overview.ru.md)
- [02 · Промпты и структурированный ответ (.NET AI)](../../../dotnet-ai/modules/02-prompts-and-structured-output/overview.ru.md)
