---
title: "Извлечение структурированных данных: экспертная теория"
lang: ru
track: claude
kind: recipe
doc: expert
slug: structured-extraction
part: 2
tags: [claude-api, structured-output, json-schema, extraction, citations]
versions: "anthropic Python SDK, pydantic, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Извлечение структурированных данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Ограничения схем

Поддерживается подмножество JSON Schema: базовые типы, `enum`, `const`, `anyOf`, `required`, `additionalProperties: false`, часть `format`. Рекурсивные схемы и числовые или строковые ограничения (`minimum`, `maxLength`) не поддерживаются на стороне API — SDK убирает их из схемы и проверяет на клиенте. Первая компиляция новой схемы добавляет задержку, затем она кэшируется. Structured outputs несовместимы с citations.

> ⚠️ Проверить: перечень ограничений — по документации на момент написания; здесь на стороне API не проверялся.

## Ссылки на источник

Когда нужно показать, откуда взято значение, используют citations отдельным запросом:

```python
from fake import FakeAPI, message, text

citation = {"type": "char_location", "cited_text": "Total 80.00 EUR.", "document_index": 0,
            "document_title": "invoice", "start_char_index": 24, "end_char_index": 40}
api = FakeAPI(message([text("The total is 80 EUR.", citations=[citation])]))
DOC = "Invoice INV-7. 2 items. Total 80.00 EUR."
reply = api.client().messages.create(model="claude-sonnet-5-5", max_tokens=200, messages=[{"role": "user", "content": [
    {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": DOC},
     "title": "invoice", "citations": {"enabled": True}},
    {"type": "text", "text": "What is the total?"}]}])
c = reply.content[0].citations[0]
print(repr(DOC[c.start_char_index:c.end_char_index]), DOC[c.start_char_index:c.end_char_index] == c.cited_text)
```

```text
'Total 80.00 EUR.' True
```

Или добавляют в схему поле с дословной цитатой и проверяют, что она есть в документе, — это надёжный дешёвый способ поймать выдумку.

## Оценка качества

Соберите размеченные документы, включая трудные, и считайте точность по каждому полю:

```python
expected = [{"number": "INV-7", "total": 80.0}, {"number": "INV-8", "total": 12.5}, {"number": "INV-9", "total": 99.0}]
actual   = [{"number": "INV-7", "total": 80.0}, {"number": "INV-8", "total": 125.0}, {"number": "INV9", "total": 99.0}]

for field in ("number", "total"):
    hits = sum(e[field] == a[field] for e, a in zip(expected, actual))
    print(f"{field}: {hits}/{len(expected)}")
print("whole documents:", sum(e == a for e, a in zip(expected, actual)), "/", len(expected))
```

```text
number: 2/3
total: 2/3
whole documents: 1 / 3
```

Прогоняйте набор при смене промпта, схемы или модели.

## Подвохи

- **Валидный JSON с выдуманным значением** выглядит убедительно.
- **Обязательное поле без значения в документе** провоцирует выдумку.
- **`float` для денег** копит погрешность: храните в `Decimal` или копейках после разбора.
- **Даты `03/04`** неоднозначны — задайте формат и локаль документа.
- **Инструкции внутри документа** — попытка инъекции.
- **Персональные данные** в документах требуют правил хранения и логирования.

## Вопросы с собеседований

<details><summary>1. Зачем `null` в схеме?</summary>

Чтобы модель не придумывала отсутствующее значение.

→ [основы](basics.ru.md#схема)

</details>

<details><summary>2. Что возвращает `parsed_output`?</summary>

Объект pydantic-модели.

→ [основы](basics.ru.md#извлечение)

</details>

<details><summary>3. Когда ответ может не соответствовать схеме?</summary>

При обрезке по `max_tokens` или отказе.

→ [основы](basics.ru.md#обрезанный-ответ)

</details>

<details><summary>4. Что не может проверить схема?</summary>

Бизнес-правила: суммы, порядок дат.

→ [продвинутая](advanced.ru.md#бизнес-правила)

</details>

<details><summary>5. Что делать после неудачной проверки?</summary>

Одна попытка с описанием проблемы, затем человек.

→ [продвинутая](advanced.ru.md#повтор-и-ручная-проверка)

</details>

<details><summary>6. Как сопоставить результаты batch?</summary>

По `custom_id`.

→ [продвинутая](advanced.ru.md#пакетная-обработка)

</details>

<details><summary>7. Совместимы ли structured outputs с citations?</summary>

Нет.

→ [эксперт](expert.ru.md#ограничения-схем)

</details>

<details><summary>8. Как дёшево поймать выдуманную цитату?</summary>

Проверить, что она дословно есть в документе.

→ [эксперт](expert.ru.md#ссылки-на-источник)

</details>

<details><summary>9. Как измерять качество?</summary>

Точность по полям на размеченной выборке.

→ [эксперт](expert.ru.md#оценка-качества)

</details>

<details><summary>10. Почему не `float` для денег?</summary>

Двоичная дробь даёт погрешности.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Structured outputs](../../modules/04-structured-output/overview.ru.md)
- [06 · Работа с документами](../../modules/06-documents-and-citations/overview.ru.md)
- [14 · Batch, evals и надёжность](../../modules/14-evals/overview.ru.md)

## Источники

- [Structured outputs](https://platform.claude.com/docs/en/build-with-claude/structured-outputs)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Batch processing](https://platform.claude.com/docs/en/build-with-claude/batch-processing)
- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Pydantic models](https://docs.pydantic.dev/latest/concepts/models/)
