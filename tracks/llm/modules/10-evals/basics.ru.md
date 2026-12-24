---
title: "Evals: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 10-evals
part: 2
tags: [llm,evals,metrics,llm-as-judge,regression-testing,dataset]
versions: "Python 3.12+ (checked on 3.15); stdlib only, stub judge"
status: draft
updated: 2026-12-24
---

# Evals: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-prompt-engineering/advanced.ru.md#итерации-и-оценка). Код запускался на Python 3.15; предсказания в примерах заданы вручную.

## О чём этот модуль

Промпт изменили, и три примера стали отвечать лучше. Но стало ли лучше в целом, или испортились другие запросы? Без измерения это решается на глаз. Оценка (evals) — набор примеров с ожидаемым результатом, метрика и прогон, который превращает «кажется лучше» в число и список провалов. Модуль показывает датасет, метрики точного совпадения и вхождения, разделение на выборку для настройки и проверочную, сравнение двух версий системы. Сквозной пример — классификатор обращений из [модуля 02](../02-prompt-engineering/basics.ru.md). Опирается на [модуль 02](../02-prompt-engineering/basics.ru.md) (промпт меняют итерациями, и его версии надо сравнивать) и [модуль 04](../04-structured-output/basics.ru.md) (формат ответа можно проверять кодом); словари и функции — из [трека Python](../../../python/modules/03-control-flow-and-functions/basics.ru.md).

К концу модуля читатель умеет:

- собрать датасет из реальных запросов и граничных случаев;
- выбрать метрику под тип ответа и назвать её слабые места;
- считать долю верных ответов и список провалов;
- разделить данные на выборку для настройки и проверочную;
- сравнить две версии системы и увидеть регрессию.

## Датасет

Каждый случай — вход и ожидаемый результат (или критерий). Берите реальные запросы, пограничные случаи и ранее найденные ошибки. Для старта хватит 20–50 случаев; растите по мере находок.

## Метрики

| Метрика | Когда подходит |
|---|---|
| Точное совпадение | короткие ответы, классы |
| Вхождение | ответ может быть в предложении |
| Проверка формата | JSON, схема ([модуль 04](../04-structured-output/overview.ru.md)) |
| Правила и код | числа, ссылки, запрещённые слова |
| LLM-судья | свободный текст ([продвинутая теория](advanced.ru.md)) |

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower())

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"q": "capital of France", "gold": "Paris"},
    {"q": "2+2", "gold": "4"},
    {"q": "largest planet", "gold": "Jupiter"},
]
PREDS = ["paris", "The answer is 4.", "Saturn"]

for name, fn in (("exact", exact), ("contains", contains)):
    hits = [fn(p, d["gold"]) for p, d in zip(PREDS, DATASET)]
    print(name, hits, round(sum(hits) / len(hits), 2))
```

```text
exact [True, False, False] 0.33
contains [True, True, False] 0.67
```

Ответ «The answer is 4.» верен по смыслу, но строгое совпадение его отвергло; `Saturn` неверен при любой метрике. Нормализация (регистр, пробелы) убирает ложные провалы.

## Прогон

1. Для каждого случая получить ответ системы.
2. Оценить метрикой.
3. Свести в число и список провалов.
4. Просмотреть провалы глазами: ошибка в системе или в датасете?

## Типичные ошибки новичков

- ❌ Одна метрика на всё → ✅ метрика под задачу.
- ❌ Не смотреть провалы → ✅ разбирать вручную.
- ❌ Тот же набор для подбора и для финальной оценки → ✅ отдельный отложенный набор.

## Аналогия: контрольная работа вместо «кажется, он выучил»

Учитель, который судит об успехах класса по двум отличникам у доски, ошибётся. Контрольная работа с одинаковыми заданиями для всех даёт число и список тех, кто не справился. Но если ученики заранее видели задания, результат ничего не стоит: для итоговой проверки нужны задания, которых при подготовке не было. Датасет оценки — контрольная для системы, проверочная выборка — задания, спрятанные до итога.

```mermaid
flowchart LR
    D[dataset] --> S1[split]
    S1 --> DEV[dev: tune the prompt]
    S1 --> TEST[test: report only]
    DEV --> R[run the system]
    TEST --> R
    R --> M[metric per case]
    M --> N[number + failures]
    N -->|inspect by eye| F[fix system or dataset]
```

## Сценарий: сравнение двух версий классификатора

В датасете шесть обращений с ожидаемой категорией. Первые три — выборка для настройки (`DEV`), остальные — проверочная (`TEST`). `system_v1` и `system_v2` — две версии системы, которые вместо модели используют правила (так вывод воспроизводим); в реальности здесь стоял бы вызов модели с разными промптами. Две метрики: `exact` (после нормализации ответ совпал полностью) и `contains` (ожидаемое слово содержится в ответе). Скрипт `evals.py` использует только стандартную библиотеку (Python 3.13):

```python
import re

def normalize(s):
    return re.sub(r"\s+", " ", s.strip().lower().rstrip("."))

def exact(pred, gold):
    return normalize(pred) == normalize(gold)

def contains(pred, gold):
    return normalize(gold) in normalize(pred)

DATASET = [
    {"id": 1, "q": "Where is my parcel?", "gold": "delivery"},
    {"id": 2, "q": "I want my money back", "gold": "refund"},
    {"id": 3, "q": "Cannot log in", "gold": "account"},
    {"id": 4, "q": "Parcel arrived broken, refund please", "gold": "refund"},
    {"id": 5, "q": "Reset my password", "gold": "account"},
    {"id": 6, "q": "When will it arrive?", "gold": "delivery"},
]
DEV, TEST = DATASET[:3], DATASET[3:]      # tune on DEV, report on TEST

# two stand-ins for "the system" (prompt v1 and v2); real ones would call a model
def system_v1(q):
    q = q.lower()
    if "parcel" in q or "arrive" in q: return "The category is delivery."
    if "money" in q or "refund" in q:   return "refund"
    return "account"

def system_v2(q):
    q = q.lower()
    if "refund" in q or "money" in q:   return "refund"
    if "parcel" in q or "arrive" in q:  return "delivery"
    return "account"

def run(system, cases, metric):
    results = [(c["id"], metric(system(c["q"]), c["gold"])) for c in cases]
    score = sum(ok for _, ok in results) / len(results)
    failures = [i for i, ok in results if not ok]
    return round(score, 2), failures

for name, system in (("v1", system_v1), ("v2", system_v2)):
    for metric in (exact, contains):
        print(f"{name} {metric.__name__:8} dev={run(system, DEV, metric)} test={run(system, TEST, metric)}")

print("normalize:", repr(normalize("  Refund. ")), exact("Refund.", "refund"))
print("change v1 -> v2, contains on all cases:", round(run(system_v2, DATASET, contains)[0] - run(system_v1, DATASET, contains)[0], 2))
```

```text
v1 exact    dev=(0.67, [1]) test=(0.33, [4, 6])
v1 contains dev=(1.0, []) test=(0.67, [4])
v2 exact    dev=(1.0, []) test=(1.0, [])
v2 contains dev=(1.0, []) test=(1.0, [])
normalize: 'refund' True
change v1 -> v2, contains on all cases: 0.17
```

### Разбор

- Версия 1 на выборке настройки: по `exact` 0.67, провал — случай 1: система ответила «The category is delivery.», а ожидалось «delivery». По `contains` тот же случай засчитан: 1.0. Одна и та же система получает разные оценки в зависимости от метрики, поэтому метрику выбирают по формату ответа (или добиваются формата в промпте — [модуль 04](../04-structured-output/basics.ru.md)).
- На проверочной выборке версия 1 хуже: `contains` 0.67, провал — случай 4 («Parcel arrived broken, refund please»): правило со словом `parcel` сработало раньше правила про возврат. На выборке настройки этой ошибки не было видно — это и есть причина держать отдельную проверочную выборку. Оценка только по тем же примерам, на которых настраивали, завышает результат.
- Версия 2 переставила правила местами и отвечает одним словом: 1.0 по обеим метрикам на обеих выборках. Строка «change v1 -> v2» показывает рост на всём датасете: 0.17. Именно такое число, а не ощущение, определяет, выкатывать ли изменение; рост на одном наборе при падении на другом был бы регрессией.
- Метрика `contains` мягче, но и грубее: ответ «no refund possible» тоже содержит слово `refund` (см. «Попробуйте сами»). Поэтому после прогона смотрят список провалов и успехов глазами: ошибка может быть и в системе, и в датасете, и в метрике. Нормализация (`normalize`) убирает ложные провалы из-за регистра, пробелов и точки в конце.

## Когда что использовать

| Метрика | Подходит | Слабое место |
|---|---|---|
| точное совпадение | классы, короткие ответы | отвергает верный ответ в другой форме |
| вхождение | ответ внутри предложения | засчитывает ответ с отрицанием |
| проверка формата и схемы | JSON, поля | не проверяет смысл |
| правила и код | числа, ссылки, запрещённые слова | не охватывают нюансы |
| модель-судья ([продвинутый уровень](advanced.ru.md)) | свободный текст | сама ошибается, стоит денег |
| ручная проверка | малые наборы, спорные случаи | не масштабируется |

Сравнение: набор оценок для системы с моделью — то же, что набор автотестов для кода. Он ловит регрессии при каждом изменении промпта или смене модели, но, в отличие от юнит-тестов, ответ модели недетерминирован, поэтому оценивают долю верных ответов, а не «зелёный/красный». Тесты кода — в [треке Python](../../../python/modules/12-testing-pytest/basics.ru.md).

## Попробуйте сами

1. Проверьте `contains("no refund possible", "refund")`. Что вернётся и что это говорит о метрике?
2. Посчитайте `run(system_v1, DATASET, exact)` и `run(system_v2, DATASET, exact)` на всём датасете.
3. Вызовите `run(system_v1, [], exact)`. Что произойдёт?

<details>
<summary>Ответы</summary>

1. `True`: слово есть, хотя смысл противоположный. Метрика вхождения не понимает отрицания, поэтому для таких ответов нужна проверка строже или судья.
2. `(0.5, [1, 4, 6])` и `(1.0, [])`: версия 1 даёт верный ответ только в трёх случаях из шести при строгом совпадении, версия 2 — во всех.
3. `ZeroDivisionError`: деление на число случаев. Пустой датасет — ошибка конфигурации, и лучше проверять его явно, чем получить случайный результат.

</details>

## Итоги

- Оценка — датасет, метрика и прогон; результат — число и список провалов.
- Метрику выбирают под тип ответа и знают её слабые места.
- Настраивают на одной выборке, а итог проверяют на другой.
- Каждое изменение промпта или модели сравнивают с предыдущей версией на том же наборе.
- Провалы просматривают глазами: ошибка может быть в датасете или метрике.

**Дальше:** оценка работает с готовой моделью по API, но данные иногда нельзя отправлять наружу, а расходы растут. Запуск моделей на своих машинах — в модуле [«Локальные модели»](../11-local-models/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- В треке Claude: [Оценка качества](../../../claude/modules/14-evals/overview.ru.md)

## Источники

- [Create strong empirical evaluations — Anthropic](https://docs.anthropic.com/en/docs/test-and-evaluate/develop-tests)
- [re — Python documentation](https://docs.python.org/3/library/re.html)
