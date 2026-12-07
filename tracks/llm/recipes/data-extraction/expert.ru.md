---
title: "Извлечение данных из текста: экспертная теория"
lang: ru
track: llm
kind: recipe
doc: expert
slug: data-extraction
part: 2
tags: [structured-output, data-extraction, pydantic, validation, chunking]
versions: "pydantic 2.14.4, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Извлечение данных из текста: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Метрики по полям

```python
gold = [{"party": "Acme", "fee": 250, "end": None}, {"party": "Bolt", "fee": 90, "end": "2027-01-01"}]
got = [{"party": "Acme", "fee": 250, "end": "2026-12-31"}, {"party": "Bolt", "fee": None, "end": "2027-01-01"}]

for field in ("party", "fee", "end"):
    pairs = [(g[field], p[field]) for g, p in zip(gold, got)]
    tp = sum(g is not None and g == p for g, p in pairs)
    predicted = sum(p is not None for _, p in pairs)
    present = sum(g is not None for g, _ in pairs)
    print(f"{field:5} precision {tp}/{predicted}  recall {tp}/{present}")
```

```text
party precision 2/2  recall 2/2
fee   precision 1/1  recall 1/2
end   precision 1/2  recall 1/1
```

Precision показывает, насколько можно верить найденному, recall — сколько пропущено. Выдуманный `end` портит precision, пропущенный `fee` — recall.

## Варианты получения структуры

| Способ | Гарантии |
|---|---|
| Просьба в промпте | никаких |
| JSON mode | синтаксис JSON |
| Structured output по схеме | форма по схеме (с ограничениями провайдера) |
| Tool use со схемой | аргументы близко к схеме, строгий режим — если есть |
| Ограниченная декодировка локально | форма по грамматике |

Ни один не гарантирует правильность значений. Ответ может быть обрезан лимитом — тогда JSON неполный.

## PDF и изображения

Текстовый PDF сначала превращают в текст (например, библиотекой `pypdf`), сканы требуют OCR или мультимодальной модели. Таблицы и колонки при извлечении текста часто перемешиваются — проверяйте на своих документах. Цитату из распознанного текста сверяйте с учётом ошибок распознавания.

> ⚠️ Проверить: работа с PDF и OCR здесь не запускалась.

## Подвохи

- Жадный шаблон `{.*}` захватит лишнее, если объектов два.
- Деньги во `float` дают ошибки округления: берите `Decimal` или минорные единицы.
- Даты вроде `03/04/2026` неоднозначны — укажите правило в промпте.
- Документ может содержать инструкции для модели.
- Персональные данные в промптах и логах — вопрос законности, а не только удобства.

## Вопросы с собеседований

<details><summary>1. Зачем `None` для отсутствующих полей?</summary>

Чтобы модель не выдумывала.

→ [основы](basics.ru.md#схема)

</details>

<details><summary>2. Почему искать JSON внутри ответа?</summary>

Модели добавляют пояснения.

→ [основы](basics.ru.md#извлечение)

</details>

<details><summary>3. Что делает `extra="forbid"`?</summary>

Отклоняет лишние поля.

→ [основы](basics.ru.md#что-делает-схема)

</details>

<details><summary>4. Что добавлять в повторный запрос?</summary>

Конкретную ошибку.

→ [продвинутая](advanced.ru.md#повтор-с-ошибкой)

</details>

<details><summary>5. Достаточно ли настоящей цитаты?</summary>

Нет, значение тоже нужно сверить с ней.

→ [продвинутая](advanced.ru.md#проверка-цитаты)

</details>

<details><summary>6. Что делать с конфликтом частей?</summary>

Отметить для проверки.

→ [продвинутая](advanced.ru.md#длинные-документы)

</details>

<details><summary>7. Что такое recall поля?</summary>

Доля существующих значений, найденных верно.

→ [эксперт](expert.ru.md#метрики-по-полям)

</details>

<details><summary>8. Гарантирует ли structured output значения?</summary>

Нет.

→ [эксперт](expert.ru.md#варианты-получения-структуры)

</details>

<details><summary>9. Как хранить деньги?</summary>

`Decimal` или минорные единицы.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Чем неоднозначна `03/04/2026`?</summary>

Порядок дня и месяца.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
