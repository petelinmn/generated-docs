---
title: "LLM в production: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# LLM в production: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Запасные модели

Если основная модель недоступна или медленная, переключайтесь на запасную (другую модель или провайдера). Повторы с задержкой ([модуль 03](../03-llm-apis/advanced.ru.md#повторы-и-лимиты)) идут сначала, запасной вариант — когда они исчерпаны:

```python
def call_with_fallback(models, request):
    errors = []
    for name, fn in models:
        try:
            return name, fn(request)
        except Exception as e:
            errors.append(f"{name}: {type(e).__name__}")
    raise RuntimeError("all models failed: " + "; ".join(errors))

def primary(_):
    raise TimeoutError()

def backup(r):
    return f"answer to {r}"

print(call_with_fallback([("primary", primary), ("backup", backup)], "q"))
try:
    call_with_fallback([("primary", primary)], "q")
except RuntimeError as e:
    print(e)
```

```text
('backup', 'answer to q')
all models failed: primary: TimeoutError
```

Если упали все модели, исключение собирает причины. Запасная модель может отвечать иначе: прогоните на ней свой eval ([модуль 10](../10-evals/overview.ru.md)).

## Защитные механизмы

Проверяйте вход (длина, формат, недопустимое содержимое) и выход (формат, запрещённое, длина). Персональные данные редактируют до отправки провайдеру, если политика этого требует:

```python
import re

EMAIL = re.compile(r"[\w.+-]+@[\w-]+\.[\w.]+")

def redact(text):
    return EMAIL.sub("[email]", text)

def check_output(text, max_len=200, banned=("password",)):
    problems = []
    if len(text) > max_len:
        problems.append("too long")
    if any(w in text.lower() for w in banned):
        problems.append("banned word")
    return problems

print(redact("Write to ann@example.com or bob.smith@corp.org"))
print(check_output("Your password is 123"))
print(check_output("All good"))
```

```text
Write to [email] or [email]
['banned word']
[]
```

Простые правила ловят только очевидное: от инъекций и утечек они не защитят целиком. Нужны минимальные права инструментов и подтверждение опасных действий ([модуль 05](../05-tool-use/advanced.ru.md#безопасность)); отдельная тема безопасности — модуль 16 трека.

## Выкладка

- Eval в CI блокирует регрессии.
- Постепенная выкладка (малая доля трафика), сравнение метрик.
- Возможность откатить промпт и модель.
- Версионирование промптов вместе с кодом.
- Мониторинг качества на живых данных; найденные ошибки пополняют датасет.

## Ограничения скорости

Лимиты провайдера по запросам и токенам требуют очередей и ограничения параллелизма на вашей стороне; следите за ответами 429 и заголовками ограничений.

## Лучшие практики

- Бюджеты и лимиты по пользователю и по запросу.
- Таймауты на всё.
- Перцентили и алерты на хвост.
- Запасной вариант проверен eval'ом.

## Частые ошибки

- ❌ Запасной вариант без проверки качества → ✅ eval на запасной модели.
- ❌ Бесконечные повторы → ✅ предел.
- ❌ Алерты только на среднее → ✅ на p95 и ошибки.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [OWASP Top 10 for LLM Applications](https://owasp.org/www-project-top-10-for-large-language-model-applications/)
