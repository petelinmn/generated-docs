---
title: "Извлечение данных из текста: продвинутая теория"
lang: ru
track: llm
kind: recipe
doc: advanced
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Извлечение данных из текста: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Повтор с ошибкой

```python
from extract import extract
from stub import DOC, GOOD, scripted

bad = GOOD.replace('"2026-01-15"', '"15 January"')
model = scripted(bad, GOOD)
result, errors = extract(DOC, model)
print(result is not None, errors)
print(model.seen[1].splitlines()[-1])
```

```text
True ["('start',): Input should be a valid date or datetime, invalid character in year"]
Your previous reply was invalid: ('start',): Input should be a valid date or datetime, invalid character in year
```

## Проверка цитаты

```python
from extract import extract
from stub import DOC, GOOD, scripted

invented = GOOD.replace("250,", "300,").replace("costs 250 EUR per month", "costs 300 EUR per month")
result, errors = extract(DOC, scripted(invented, invented))
print(result, errors[-1])

mismatch = GOOD.replace('"monthly_fee": 250', '"monthly_fee": 300')
result, errors = extract(DOC, scripted(mismatch))
print(result.monthly_fee, "accepted:", errors == [])
```

```text
None evidence is not a quote from the document
300.0 accepted: True
```

Выдуманная цитата отклонена. Но второй случай прошёл: цитата настоящая, а число в поле другое. Значения нужно сверять и с самой цитатой:

```python
import re


def fee_supported(result_fee, evidence):
    numbers = [float(n.replace(",", "")) for n in re.findall(r"\d[\d,]*(?:\.\d+)?", evidence)]
    return result_fee is None or result_fee in numbers


print(fee_supported(250.0, "costs 250 EUR per month"))
print(fee_supported(300.0, "costs 250 EUR per month"))
print(fee_supported(1200.0, "costs 1,200 EUR per month"))
```

```text
True
False
True
```

## Длинные документы

```python
def chunks(paragraphs, limit):
    current, size = [], 0
    for p in paragraphs:
        if current and size + len(p) > limit:
            yield current
            current, size = current[-1:], len(current[-1])   # one paragraph of overlap
        current.append(p)
        size += len(p)
    if current:
        yield current


def merge(parts):
    merged, conflicts = {}, []
    for part in parts:
        for key, value in part.items():
            if value is None:
                continue
            if key in merged and merged[key] != value:
                conflicts.append((key, merged[key], value))
            merged.setdefault(key, value)
    return merged, conflicts


print([len(c) for c in chunks(["a" * 40] * 5, limit=100)])
print(merge([{"party": "Acme", "fee": None}, {"party": None, "fee": 250}, {"fee": 300}]))
```

```text
[2, 2, 2, 2]
({'party': 'Acme', 'fee': 250}, [('fee', 250, 300)])
```

Извлекайте из каждой части и объединяйте, а расхождения не разрешайте молча: два разных значения платы — повод для проверки.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Структурированный вывод](../../modules/04-structured-output/overview.ru.md)
- [10 · Оценка качества](../../modules/10-evals/overview.ru.md)
- [SDK провайдеров](../../libraries/provider-sdks/overview.ru.md)
- [Извлечение с Claude](../../../claude/recipes/structured-extraction/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)

## Источники

- [OpenAI structured outputs](https://platform.openai.com/docs/guides/structured-outputs)
- [Anthropic structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Pydantic validators](https://docs.pydantic.dev/latest/concepts/validators/)
- [Pydantic JSON schema](https://docs.pydantic.dev/latest/concepts/json_schema/)
- [pypdf text extraction](https://pypdf.readthedocs.io/en/stable/user/extract-text.html)
