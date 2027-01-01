---
title: "LLM в production"
lang: ru
track: llm
kind: module
doc: overview
slug: 15-production
part: 3
levels: [1, 2, 3, 4]
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-07
---

# LLM в production

🌐 **Русский** · [English](overview.en.md)

> В production важны не только ответы модели, но и то, сколько они стоят, как быстро приходят, что будет при сбое и можно ли понять, что пошло не так.

## Коротко

Запуск LLM-функции в production добавляет к качеству ответа ещё пять забот: **стоимость**, **задержка** (latency), **надёжность** (повторы, запасные модели), **наблюдаемость** (логи, метрики, трассировка) и **защитные механизмы** (guardrails). Главные приёмы: бюджеты и лимиты, перцентили вместо средних, запасной вариант при сбое, структурные логи без секретов, проверка входа и выхода.

## Ключевые идеи

- **Бюджет:** отказ до траты, а не после.
- **Задержка измеряется перцентилями:** среднее скрывает хвост.
- **Повторы и запасные модели** повышают доступность.
- **Логи без промптов и ключей:** идентификаторы и числа.
- **Проверка входа и выхода:** редактирование персональных данных, ограничения формата.
- **Eval в CI и мониторинг** после выкладки ([модуль 10](../10-evals/overview.ru.md)).
- **Постепенная выкладка** и возможность откатить.

## Минимальный пример

```python
class BudgetExceeded(Exception):
    pass

class Budget:
    def __init__(self, limit):
        self.limit, self.spent = limit, 0.0

    def charge(self, cost):
        # refuse before spending, not after
        if self.spent + cost > self.limit:
            raise BudgetExceeded(f"{self.spent + cost:.2f} > {self.limit:.2f}")
        self.spent += cost

b = Budget(1.00)
for c in (0.4, 0.4, 0.4):
    try:
        b.charge(c)
        print("ok, spent", round(b.spent, 2))
    except BudgetExceeded as e:
        print("blocked:", e)
```

```text
ok, spent 0.4
ok, spent 0.8
blocked: 1.20 > 1.00
```

Третий запрос заблокирован до траты: 0.4 + 0.4 уже 0.8, добавление ещё 0.4 превысило бы лимит 1.00. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Реальные пользователи и деньги | всё из модуля |
| Внутренний прототип | бюджет и логи как минимум |
| Критичные действия | защитные механизмы и человек в цикле |

- ❌ Не выкатывайте без лимитов расходов: баг в цикле быстро тратит бюджет.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стоимость, задержка, логи |
| [2. Продвинутая теория](advanced.ru.md) | надёжность, защитные механизмы, выкладка |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 15-production level 5` |
| 6. Тесты | пока не созданы — `/learn llm 15-production level 6` |

## Связанные материалы

- [Инференс и сервинг моделей](../14a-inference-serving/overview.ru.md)
- Раньше: [03 · Работа с API](../03-llm-apis/overview.ru.md), [05 · Tool use](../05-tool-use/overview.ru.md), [10 · Evals](../10-evals/overview.ru.md), [12 · Контекст-инжиниринг](../12-context-engineering/overview.ru.md)
- В треке Claude: [Развёртывание и production](../../../claude/modules/17-production/overview.ru.md)
- Безопасность: [16 · Безопасность LLM](../16-security/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Рецепт: пайплайн оценки](../../recipes/llm-eval-pipeline/overview.ru.md)
- [04 · Конвейер и внедрение зависимостей (.NET AI)](../../../dotnet-ai/modules/04-pipeline-and-di/overview.ru.md)
