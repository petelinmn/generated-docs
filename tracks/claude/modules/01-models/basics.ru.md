---
title: "Семейство Claude и выбор модели: базовая теория"
lang: ru
track: claude
kind: module
doc: basics
slug: 01-models
part: 1
tags: [claude, model-selection, context-window, model-ids]
versions: "Claude 5.5 family; 2026-11"
status: draft
updated: 2026-12-24
---

# Семейство Claude и выбор модели: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая теория** · [2. Продвинутая теория](advanced.ru.md) · [3. Экспертная теория](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/examples/) · [6. Тесты](code/tests/)

**Пререквизиты:** [LLM](../../../llm/overview.ru.md) · **Время:** ~45 мин

**Уровень 5:** [запускаемые примеры](code/examples/) — routing и eval matrix без сетевых запросов.

## О чём этот модуль

Любой запрос к Claude начинается с выбора модели: слабая потребует лишних итераций, чрезмерно мощная удорожит частые простые задачи. Модуль объясняет семейство Claude 5.5, два способа начать выбор (от эффективности и от возможностей), окно контекста, параметр усилия (effort) и идентификаторы моделей; сквозной сценарий на Python собирает запрос к Messages API без сетевых вызовов, проверяет идентификатор, уровень усилия и вместимость окна. Опирается на общее понятие языковой модели, токена и контекстного окна из трека [«LLM»](../../../llm/overview.ru.md); сам вызов API подробно разобран в [модуле 02](../02-messages-api/basics.ru.md).

К концу модуля читатель умеет:

- назвать четыре профиля моделей семейства и их типичные задачи;
- выбрать стратегию «от эффективности» или «от возможностей»;
- задать `output_config.effort` и проверить допустимое значение;
- оценить, помещается ли запрос в окно контекста;
- не хранить идентификаторы моделей в коде россыпью.

## Зачем это нужно

Один и тот же текстовый запрос можно отправить разным моделям Claude, но цена ошибки выбора растёт вместе с объёмом работы: слабая модель может требовать больше итераций, а избыточно мощная — увеличивать стоимость задач с высокой частотой. Базовый выбор сводится к четырём переменным: capability, latency, cost и effort.

## Семейство Claude 5.5

Для текущей линии family опубликованы четыре основных профиля:

| Модель | API ID | Основной профиль | Типичный стартовый сценарий |
|---|---|---|---|
| Claude Fable 5.2 | `claude-fable-5-2` | Максимальная capability | Самые сложные reasoning-задачи и долгие agentic-сессии |
| Claude Opus 5.5 | `claude-opus-5-5` | Агентное программирование и длительная knowledge work | Сложная разработка, рефакторинг, автономные агенты |
| Claude Sonnet 5.5 | `claude-sonnet-5-5` | Баланс скорости и capability | Повседневный код, анализ, контент и tools |
| Claude Haiku 5.5 | `claude-haiku-5-5` | Наименьшая latency и cost | Классификация, извлечение, routing и subagents |

Все они поддерживают текстовый и image-ввод, text-output, мультиязычность, vision и tool use. На официальной странице моделей должны сверяться актуальные ID, данные о retirements и partner-platform endpoints.

## Два способа начать

При **efficiency-first** начинают с Haiku, тестируют качество на реальном наборе и повышают модель только при обнаруженном capability-gap.

При **capability-first** начинают с Opus для сложного agentic coding или enterprise work, оценивают качество и затем снижают effort или переходят к более дешёвой модели там, где это не ухудшает evals. Для самых сложных reasoning-задач, где даже xhigh/max effort не достигает результата, рассматривают Fable.

Если задача пока не определена, Anthropic рекомендует начинать с Opus 5.5. Sonnet 5.5 — разумная отправная точка, когда важны скорость и capability для повседневных coding-, analysis-, content- и agentic-workloads.

## Контекст и effort

Контекстное окно включает system prompt, все сообщения, tools, tool results, изображения и документы. Те же компоненты используются при thinking и учитываются в лимите. Текущие 1M-модели 5.5 имеют стандартное 1M входное окно и до 128K синхронного output; отдельный beta-header для включения контекста не нужен.

Effort задаётся для Messages API через `output_config.effort`. Он меняет объём и thoroughness ответа с одним model ID:

```python
effort = "medium"

request = {
    "model": "claude-opus-5-5",
    "max_tokens": 4096,
    "messages": [{"role": "user", "content": "Назови компромисс двух подходов"}],
    "output_config": {"effort": effort},
}

print(request["model"], request["output_config"]["effort"])
```

Вывод:

```text
claude-opus-5-5 medium
```

По умолчанию Opus 5.5 и Haiku 5.5 используют `medium`, остальные основные модели — `high`; точные defaults проверяются на странице каждой модели.

## Model ID и snapshot

Используйте:

| Термин | Значение |
|---|---|
| API model ID | ID для Claude API: например, `claude-opus-5-5` |
| Alias | Удобный указатель на snapshot для поколений до 4.6 |
| Pinned model ID | Идентификатор закреплённой версии модели; веса и конфигурация этого ID фиксированы |
| Deployment name | Имя развёртывания на Microsoft Foundry, которое отправляется вместо native ID |
| Inference profile | ID развёртывания/маршрутизации на partner platform, например Bedrock |

Датeless ID для поколений 4.6+ является каноническим pinned ID, а короткий alias старой модели может указывать на последний датированный snapshot. Поведение serving-инфраструктуры может влиять на наблюдаемые ответы, даже когда веса закреплённого ID не меняются. ID и lifecycle зависят от provider.

## Ошибки новичка

- ❌ Выбирать Fable для всех задач → ✅ сначала реализовать workflow и измерить типовую стоимость и качество.
- ❌ Считать 1M максимально полезным для любого запроса → ✅ курировать context; лишний контекст может ухудшить recall.
- ❌ Менять модель по субъективному впечатлению → ✅ фиксировать промпты, ответы, score и latency в eval-наборе.
- ❌ Жёстко зашивать partner-specific ID → ✅ хранить provider и model/deployment в отдельной конфигурации.

## Аналогия: выбор транспорта

В магазин за хлебом едут на велосипеде, на дальнюю дорогу берут поезд, а груз на другой континент везёт самолёт. Дорогой транспорт на короткий путь не окупается, а дешёвый на дальний не доедет. Усилие (effort) — это скорость и тщательность поездки на одном и том же транспорте: можно ехать спокойно или выжимать максимум.

```mermaid
flowchart TD
  T[task] --> Q{workload known?}
  Q -->|simple: classify, extract, route| H[Haiku 5.5]
  Q -->|everyday code, analysis| S[Sonnet 5.5]
  Q -->|complex agentic coding| O[Opus 5.5]
  Q -->|hardest reasoning| F[Fable 5.2]
  H --> E[check on an eval set, then move up only if needed]
```

## Сценарий: маршрутизатор моделей и проверка запроса

Словарь `MODELS` содержит идентификаторы и профили из этого модуля. Функция `choose` реализует два способа начать выбор, `build_request` собирает тело запроса Messages API и проверяет идентификатор и уровень усилия, а `fits` проверяет, что вход и максимальный ответ помещаются в окно. Сетевых вызовов нет; идентификаторы и значения по умолчанию нужно сверять с официальной страницей моделей. Скрипт `route.py` использует только стандартную библиотеку (Python 3.13):

```python
# Model profiles from the module text; IDs must be verified against the official models page.
MODELS = {
    "claude-haiku-5-5":  {"profile": "fast and cheap", "default_effort": "medium"},
    "claude-sonnet-5-5": {"profile": "balanced", "default_effort": "high"},
    "claude-opus-5-5":   {"profile": "agentic coding and knowledge work", "default_effort": "medium"},
    "claude-fable-5-2":  {"profile": "maximum capability", "default_effort": "high"},
}
EFFORTS = {"low", "medium", "high", "xhigh", "max"}
WINDOW = 1_000_000          # standard input window of the 1M-context 5.5 models (module text)

def choose(task: str, capability_first: bool) -> str:
    """The two ways to start from the module: efficiency-first or capability-first."""
    if capability_first:
        return "claude-opus-5-5"
    return {"classification": "claude-haiku-5-5", "extraction": "claude-haiku-5-5",
            "routing": "claude-haiku-5-5"}.get(task, "claude-sonnet-5-5")

def build_request(model, prompt, effort=None, max_tokens=1024):
    if model not in MODELS:
        raise ValueError(f"unknown model id: {model}")
    effort = effort or MODELS[model]["default_effort"]
    if effort not in EFFORTS:
        raise ValueError(f"unknown effort: {effort}")
    return {"model": model, "max_tokens": max_tokens,
            "messages": [{"role": "user", "content": prompt}],
            "output_config": {"effort": effort}}

def fits(tokens_in: int, max_tokens: int) -> bool:
    """Prompt, tools, documents and the answer must share the context window."""
    return tokens_in + max_tokens <= WINDOW

for task, cap in (("classification", False), ("refactoring", False), ("refactoring", True)):
    print(f"{task:15} capability_first={cap!s:5} ->", choose(task, cap))
print(build_request("claude-sonnet-5-5", "Summarize the order")["output_config"])
print(build_request("claude-opus-5-5", "Plan the migration", effort="xhigh")["output_config"])
for bad in (lambda: build_request("claude-opus-5", "x"), lambda: build_request("claude-haiku-5-5", "x", effort="turbo")):
    try: bad()
    except ValueError as e: print("rejected:", e)
print("fits:", fits(900_000, 4096), fits(999_000, 4096))
```

```text
classification  capability_first=False -> claude-haiku-5-5
refactoring     capability_first=False -> claude-sonnet-5-5
refactoring     capability_first=True  -> claude-opus-5-5
{'effort': 'high'}
{'effort': 'xhigh'}
rejected: unknown model id: claude-opus-5
rejected: unknown effort: turbo
fits: True False
```

### Разбор

- Маршрутизация: классификация без запаса «от эффективности» идёт на Haiku, неопределённая задача — на Sonnet, а при подходе «от возможностей» выбирается Opus, как рекомендует этот модуль для сложной агентной разработки. Результат — отправная точка, которую проверяют на наборе оценок, а не окончательное решение.
- Запрос: без явного значения `effort` берётся значение по умолчанию модели (`high` для Sonnet в `MODELS`), а явное `xhigh` для Opus его переопределяет. Неверный идентификатор (`claude-opus-5`) и неизвестный уровень (`turbo`) отвергаются до отправки — ошибка находится в коде, а не в ответе сервера.
- Окно: 900 000 токенов входа и 4096 на ответ помещаются в окно в 1 000 000 токенов (`True`), а 999 000 и 4096 — нет (`False`). В окно входят системная инструкция, сообщения, инструменты, результаты инструментов, изображения и документы, поэтому запас нужно учитывать заранее.

## Когда что использовать

| Модель | Подходит | Не подходит, лучше |
|---|---|---|
| Haiku 5.5 | классификация, извлечение, маршрутизация, подагенты | сложные рассуждения и длинные агентные сессии |
| Sonnet 5.5 | повседневный код, анализ, инструменты | самые тяжёлые задачи с высокими требованиями |
| Opus 5.5 | сложная агентная разработка, рефакторинг | массовые простые запросы: дорого |
| Fable 5.2 | самые трудные задачи, где не хватает даже `xhigh`/`max` | типовые задачи: избыточно |

Сравнение: модели других поставщиков решают те же задачи, но у них иные идентификаторы, параметры и ограничения (см. общий трек [«LLM»](../../../llm/overview.ru.md)). Если выбор решается оценками на собственных данных, а не впечатлением, смена модели становится управляемой; как строить такие оценки — в [модуле 14](../14-evals/basics.ru.md).

## Попробуйте сами

1. Вызовите `build_request("claude-haiku-5-5", "x")`. Какое усилие будет у запроса?
2. Передайте `effort="low"`. Примет ли функция значение?
3. Что изменится, если сменить `capability_first` на `True` для задачи `classification`?

<details>
<summary>Ответы</summary>

1. `medium`: для Haiku в словаре указан этот уровень по умолчанию (в тексте модуля — Opus 5.5 и Haiku 5.5 используют `medium`).
2. Да: `low` входит в допустимые значения, запрос соберётся с `{"effort": "low"}`.
3. Вернётся `claude-opus-5-5`: подход «от возможностей» не учитывает тип задачи, поэтому для массовой классификации он обойдётся дороже, чем нужно.

</details>

## Итоги

- Профили семейства: Haiku — быстро и дёшево, Sonnet — баланс, Opus — сложная агентная работа, Fable — максимум возможностей.
- Начинать можно «от эффективности» (с Haiku) или «от возможностей» (с Opus), но решение проверяют на данных.
- `output_config.effort` управляет тщательностью ответа при одном идентификаторе модели.
- Окно контекста общее для входа, инструментов и ответа.

**Дальше:** модель выбрана; как составить и отправить сам запрос, прочитать ответ и посчитать токены — в модуле [«Messages API»](../02-messages-api/basics.ru.md).

## Связанные материалы

- Пререквизиты: [LLM](../../../llm/overview.ru.md)
- Следующий модуль: Messages API в дорожной карте [трека Claude](../../overview.ru.md)
- Продолжение: [продвинутая теория](advanced.ru.md)

## Источники

- [Claude models overview](https://platform.claude.com/docs/en/models/overview)
- [Choosing the right model](https://platform.claude.com/docs/en/about-claude/models/choosing-a-model)
- [Effort](https://platform.claude.com/docs/en/build-with-claude/effort)
- [Context windows](https://platform.claude.com/docs/en/build-with-claude/context-windows)
