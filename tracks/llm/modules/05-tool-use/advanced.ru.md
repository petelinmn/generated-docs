---
title: "Tool use: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-03
---

# Tool use: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Предел шагов

Модель может бесконечно вызывать инструменты. Цикл всегда ограничивают числом шагов (и по возможности временем и стоимостью):

```python
def agent(model, max_steps):
    for step in range(1, max_steps + 1):
        if model(step) == "final":
            return f"finished at step {step}"
    raise RuntimeError(f"step limit {max_steps} reached")

print(agent(lambda s: "final" if s == 2 else "tool", 5))
try:
    agent(lambda s: "tool", 3)   # a model that never stops calling tools
except RuntimeError as e:
    print(e)
```

```text
finished at step 2
step limit 3 reached
```

## Проверка аргументов

Аргументы формирует модель, а на неё влияют и данные из контекста. Проверяйте типы, диапазоны и права так же, как для пользовательского ввода. Не подставляйте аргументы в SQL или команды оболочки напрямую.

## Безопасность

- Давайте инструментам минимум прав.
- Опасные действия (удаление, платёж, отправка) подтверждает человек.
- Результаты инструментов — недоверенные данные: в них может быть **инъекция промпта** ([модуль 02](../02-prompt-engineering/advanced.ru.md#разделение-данных-и-инструкций)).
- Логируйте вызовы.

## Несколько вызовов

Модель может запросить несколько независимых вызовов сразу; их можно выполнять параллельно и вернуть все результаты вместе (детали зависят от провайдера).

## Лучшие практики

- Мало инструментов с чёткими границами.
- Понятные имена и описания.
- Краткие результаты: большие ответы съедают окно ([модуль 01](../01-how-llms-work/basics.ru.md#окно-контекста)).
- Тесты с заглушкой модели.

## Частые ошибки

- ❌ Нет предела шагов → ✅ предел.
- ❌ Доверять аргументам → ✅ проверять.
- ❌ Огромные результаты в контекст → ✅ сокращать.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
