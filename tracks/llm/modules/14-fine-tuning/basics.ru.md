---
title: "Дообучение: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 14-fine-tuning
part: 3
tags: [llm,fine-tuning,lora,qlora,training-data,peft,data-leakage]
versions: "Python 3.12+ (checked on 3.15); stdlib only, no training run"
status: draft
updated: 2026-12-24
---

# Дообучение: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/advanced.ru.md#как-модель-обучают). Обучение не запускалось: примеры показывают расчёты и подготовку данных на Python 3.15.

## О чём этот модуль

Промпт и примеры в нём не всегда дают нужный формат и тон, а длинные инструкции тратят токены в каждом запросе. Дообучение (fine-tuning) продолжает обучение готовой модели на ваших примерах, чтобы поведение стало частью весов. Но чаще всего ошибку дообучения делают до запуска: плохие данные, утечка проверочных примеров в обучающие, отсутствие базовой линии. Модуль показывает, когда дообучение оправдано, как работает LoRA, как подготовить и очистить набор примеров и как не обмануть себя оценкой. Сквозной пример — классификатор обращений справочной. Опирается на [модуль 10](../10-evals/basics.ru.md) (базовая линия и проверочная выборка), [модуль 13](../13-transformer-internals/basics.ru.md) (что за матрицы весов у модели), [модуль 07](../07-rag/basics.ru.md) (знания добавляют поиском) и [модуль 04](../04-structured-output/basics.ru.md) (формат ответа).

К концу модуля читатель умеет:

- решить, нужно ли дообучение, по порядку «промпт → примеры → RAG → дообучение»;
- объяснить LoRA и посчитать число обучаемых параметров;
- очистить набор: пустые строки, дубликаты, противоречивые метки;
- разделить данные без утечки и измерить базовую линию;
- записать примеры в формат сообщений.

## Когда дообучение оправдано

| Цель | Подходит ли |
|---|---|
| Единый стиль, тон, формат ответа | да |
| Узкая классификация или извлечение на маленькой модели | да |
| Добавить знания о ваших документах | нет, RAG |
| Исправить редкую ошибку | сначала промпт и примеры |

Порядок: промпт → few-shot → RAG и структурированный вывод → дообучение.

## LoRA

Вместо обновления матрицы весов `W` размера `d_out × d_in` обучают две малые матрицы `B` (`d_out × r`) и `A` (`r × d_in`) и используют `W + B·A`. Ранг `r` мал, поэтому параметров гораздо меньше:

```python
def full_params(d_out, d_in):
    return d_out * d_in

def lora_params(d_out, d_in, rank):
    # W + B @ A, with B: d_out x rank and A: rank x d_in; only A and B are trained
    return rank * (d_out + d_in)

d = 4096
for r in (8, 16):
    full, lora = full_params(d, d), lora_params(d, d, r)
    print(f"rank {r}: {lora:,} vs {full:,} ({lora / full:.2%})")
```

```text
rank 8: 65,536 vs 16,777,216 (0.39%)
rank 16: 131,072 vs 16,777,216 (0.78%)
```

QLoRA сочетает LoRA с квантизованной базовой моделью ([модуль 11](../11-local-models/advanced.ru.md#квантизация)), снижая требования к памяти. Конкретные библиотеки и параметры сверяйте с их документацией.

## Формат данных

Для чат-моделей пример — список сообщений, последнее — ответ ассистента. Проверка формата до обучения экономит время:

```python
import json

def to_example(user, assistant, system=None):
    msgs = ([{"role": "system", "content": system}] if system else [])
    msgs += [{"role": "user", "content": user}, {"role": "assistant", "content": assistant}]
    return {"messages": msgs}

def validate(line):
    errors = []
    try:
        ex = json.loads(line)
    except json.JSONDecodeError:
        return ["not JSON"]
    msgs = ex.get("messages")
    if not isinstance(msgs, list) or not msgs:
        return ["messages missing"]
    if msgs[-1].get("role") != "assistant":
        errors.append("last message must be assistant")
    if any(not str(m.get("content", "")).strip() for m in msgs):
        errors.append("empty content")
    return errors

good = json.dumps(to_example("Hi", "Hello", system="Be brief."))
print(good)
for line in [good, json.dumps(to_example("Hi", " ")), "oops", json.dumps({"messages": [{"role": "user", "content": "x"}]})]:
    print(validate(line))
```

```text
{"messages": [{"role": "system", "content": "Be brief."}, {"role": "user", "content": "Hi"}, {"role": "assistant", "content": "Hello"}]}
[]
['empty content']
['not JSON']
['last message must be assistant']
```

Валидатор поймал пустое содержимое, неJSON и пример без ответа ассистента. Точный формат файла зависит от провайдера или библиотеки.

## Типичные ошибки новичков

- ❌ Дообучать для добавления знаний → ✅ RAG.
- ❌ Мало разнообразия в данных → ✅ покрыть реальные случаи.
- ❌ Не оценить до обучения → ✅ базовая линия на eval.

## Аналогия: стажёр и инструкция

Умному стажёру можно каждый раз выдавать длинную инструкцию (промпт), дать папку справочников (RAG) или отправить на курс, после которого манера работы станет привычкой (дообучение). Курс дорог и закрепляет только то, чему учили: если примеры на курсе противоречили друг другу или повторялись, стажёр выучит путаницу. А если проверять его теми же задачами, что разбирали на курсе, экзамен ничего не покажет. LoRA — короткий курс «по одной теме», который не переучивает человека целиком.

```mermaid
flowchart LR
    R[raw examples] --> C[clean: empty, duplicates, conflicts]
    C --> SP[split train / held-out]
    SP --> B[baseline on held-out]
    B -->|baseline is enough| X[stop: no training]
    B -->|room to improve| T[train with LoRA]
    T --> E[evaluate on held-out]
```

## Сценарий: подготовка данных для классификатора

В `RAW` — двенадцать размеченных обращений, среди которых намеренно есть мусор: дубликат с другим регистром, один вход с двумя разными метками и пустая строка. `clean` отбрасывает их с указанием причины, `to_example` записывает каждый пример как список сообщений, `split` делит набор без пересечений, `baseline` — простое правило, с которым надо сравниваться. В конце считается число параметров LoRA для гипотетической модели на 8 млрд параметров (32 слоя по 4 матрицы 4096×4096 — предположение для расчёта). Обучение не запускалось. Скрипт `ft.py` использует только стандартную библиотеку (Python 3.13):

```python
import json
from collections import defaultdict

RAW = [
    ("Where is my parcel?", "delivery"),
    ("where is my parcel?", "delivery"),        # duplicate after normalization
    ("I want my money back", "refund"),
    ("Cannot log in", "account"),
    ("Cannot log in", "refund"),                # same input, conflicting label
    ("Reset my password", "account"),
    ("When will it arrive?", "delivery"),
    ("Refund for a broken item", "refund"),
    ("   ", "account"),                          # empty input
    ("Parcel is late", "delivery"),
    ("Charge twice on my card", "refund"),
    ("Change my email", "account"),
]
SYSTEM = "Classify the ticket: delivery, refund or account. Answer with one word."

def norm(s):
    return " ".join(s.lower().split())

def clean(raw):
    seen, labels, dropped = {}, defaultdict(set), []
    for text, label in raw:
        labels[norm(text)].add(label)
    out = []
    for text, label in raw:
        key = norm(text)
        if not key:
            dropped.append((text, "empty")); continue
        if len(labels[key]) > 1:
            dropped.append((text, "conflicting labels")); continue
        if key in seen:
            dropped.append((text, "duplicate")); continue
        seen[key] = label
        out.append((text.strip(), label))
    return out, dropped

def to_example(text, label):
    return {"messages": [{"role": "system", "content": SYSTEM},
                         {"role": "user", "content": text},
                         {"role": "assistant", "content": label}]}

def split(examples, eval_every=4):
    train = [e for i, e in enumerate(examples) if i % eval_every]
    held = [e for i, e in enumerate(examples) if not i % eval_every]
    return train, held

clean_rows, dropped = clean(RAW)
print("kept", len(clean_rows), "of", len(RAW))
for text, why in dropped:
    print("  dropped:", repr(text), "-", why)

examples = [to_example(t, l) for t, l in clean_rows]
train, held = split(examples)
overlap = {e["messages"][1]["content"] for e in train} & {e["messages"][1]["content"] for e in held}
print("train", len(train), "held-out", len(held), "overlap", len(overlap))
print("first jsonl line:", json.dumps(train[0])[:70], "...")

# a baseline to beat before training anything
def baseline(text):
    t = text.lower()
    return "delivery" if "parcel" in t or "arrive" in t else "refund" if "refund" in t or "money" in t else "account"
acc = sum(baseline(e["messages"][1]["content"]) == e["messages"][2]["content"] for e in held) / len(held)
print("baseline accuracy on held-out:", acc)

# how many parameters LoRA trains for one 4096x4096 matrix, and for a whole model
def lora_params(d_out, d_in, r):
    return r * (d_out + d_in)
layers, mats = 32, 4
for r in (8, 16):
    total = layers * mats * lora_params(4096, 4096, r)
    print(f"rank {r}: {total:,} trainable parameters ({total / 8e9:.3%} of 8B)")
```

```text
kept 8 of 12
  dropped: 'where is my parcel?' - duplicate
  dropped: 'Cannot log in' - conflicting labels
  dropped: 'Cannot log in' - conflicting labels
  dropped: '   ' - empty
train 6 held-out 2 overlap 0
first jsonl line: {"messages": [{"role": "system", "content": "Classify the ticket: deli ...
baseline accuracy on held-out: 1.0
rank 8: 8,388,608 trainable parameters (0.105% of 8B)
rank 16: 16,777,216 trainable parameters (0.210% of 8B)
```

### Разбор

- Из двенадцати строк осталось восемь. «where is my parcel?» отброшена как дубликат первой (после приведения к одному виду). Обе строки «Cannot log in» отброшены целиком: у одного входа две разные метки, и модель не может научиться обоим ответам. Лучше разобрать такие случаи вручную, чем обучать на противоречии. Пустая строка отброшена как бессмысленная.
- `split` отдаёт каждый четвёртый пример в проверочную выборку: 6 для обучения, 2 для проверки, пересечение нулевое (`overlap 0`). Это важнее объёма: если проверочный пример попал в обучение, оценка завысится. На практике дубликаты убирают до разделения (как здесь) — иначе копия одного примера окажется по обе стороны. Две проверочных строки — слишком мало для выводов; в реальной задаче нужны десятки и сотни.
- Простое правило-базовая линия на этих двух примерах уже даёт `1.0`: улучшать нечего. Если задачу решает правило или хороший промпт ([модуль 02](../02-prompt-engineering/basics.ru.md)), дообучение не нужно. Так что базовую линию измеряют до обучения: иначе непонятно, чего добились. Реальный вывод требует большего набора, но порядок действий тот же.
- LoRA вместо обновления матрицы `W` размера 4096×4096 (16,8 млн чисел) обучает две малые матрицы ранга `r`. Для ранга 8 по всем 128 матрицам получается 8 388 608 параметров, около 0,1% от 8 млрд; для ранга 16 — вдвое больше. Базовые веса не меняются, поэтому адаптер занимает мегабайты и его можно подключать и отключать. Память всё равно нужна на саму модель и градиенты ([модуль 11](../11-local-models/basics.ru.md)).

## Когда что использовать

| Цель | Что выбрать |
|---|---|
| единый формат, тон, стиль | дообучение |
| узкая классификация на малой модели | дообучение |
| знания из документов | RAG ([модуль 07](../07-rag/basics.ru.md)) |
| редкая ошибка | промпт и примеры ([модуль 02](../02-prompt-engineering/basics.ru.md)) |
| новая информация часто меняется | RAG, не дообучение |
| решает простое правило | правило |

Сравнение: промпт — «передать инструкцию устно», RAG — «дать справочник», дообучение — «тренировка навыка». Тренировка дороже и дольше, но экономит токены при большом числе запросов и не раздувает промпт. Её выбирают, когда другие способы измерены и не хватило.

## Попробуйте сами

1. Вызовите `split(list(range(8)))`. Что окажется в проверочной выборке?
2. Вызовите `clean([("A","x"),("a ","x")])`. Что останется и что будет отброшено?
3. Посчитайте `split(list(range(8)), 2)`. Сколько примеров попадёт на проверку?

<details>
<summary>Ответы</summary>

1. `([1, 2, 3, 5, 6, 7], [0, 4])`: каждый четвёртый, начиная с нулевого. Детерминированное разделение воспроизводимо.
2. Останется `[('A', 'x')]`, а `('a ', ...)` отброшено как `duplicate`: ключ сравнения приводит регистр и пробелы к одному виду.
3. Четыре из восьми: чем чаще `eval_every`, тем больше проверочная выборка и меньше данных остаётся на обучение. Баланс подбирают по размеру набора.

</details>

## Итоги

- Порядок: промпт, примеры, RAG, структурированный вывод, и только потом дообучение.
- Дообучение закрепляет формат и стиль, но не добавляет изменчивые знания.
- LoRA обучает малые матрицы поверх замороженных весов: доли процента параметров.
- Данные чистят (пустые, дубликаты, противоречия) и делят без пересечений.
- Базовую линию измеряют до обучения.

**Дальше:** дообученная или готовая модель должна работать в продакшене: с задержками, лимитами, стоимостью и отказами. Это тема модуля [«LLM в продакшене»](../15-production/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [13 · Трансформер изнутри](../13-transformer-internals/overview.ru.md)

## Источники

- [LoRA: Low-Rank Adaptation of Large Language Models (Hu et al., 2021)](https://arxiv.org/abs/2106.09685)
- [QLoRA: Efficient Finetuning of Quantized LLMs (Dettmers et al., 2023)](https://arxiv.org/abs/2305.14314)
