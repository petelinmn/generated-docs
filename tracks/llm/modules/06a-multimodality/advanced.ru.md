---
title: "Мультимодальность: продвинутая теория"
lang: ru
track: llm
kind: module
doc: advanced
slug: 06a-multimodality
part: 1
tags: [llm, multimodal, vision, pdf, speech-to-text]
versions: "Claude API (декабрь 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Мультимодальность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## PDF

```python
{"type": "document", "source": {"type": "base64", "media_type": "application/pdf", "data": data}}
```

Модель получает текст страницы и её изображение, поэтому видит таблицы и графики. Стоимость складывается из обоих: обычно 1500–3000 текстовых токенов на страницу плюс до 1568 визуальных. Пределы: 128 МБ на запрос, 600 страниц (100 при окне меньше 1M), без паролей и шифрования.

Документ из 40 страниц — это порядка 100–180 тысяч входных токенов на каждый вопрос. Для серии вопросов применяют [кэширование промпта](../12-context-engineering/overview.ru.md), а для большого архива — поиск нужных страниц ([RAG](../07-rag/basics.ru.md)).

## Несколько изображений

Подпишите их текстовыми блоками, иначе в ответе не на что сослаться:

```python
content = []
for number, data in enumerate(pages, start=1):
    content.append({"type": "text", "text": f"Image {number}:"})
    content.append({"type": "image", "source": {"type": "base64", "media_type": "image/png", "data": data}})
content.append({"type": "text", "text": "What changed between image 1 and image 2?"})
```

## Подготовка изображения

```python
import math


def visual_tokens(w: int, h: int) -> int:
    return math.ceil(w / 28) * math.ceil(h / 28)


def fit(width: int, height: int, max_edge: int = 1568, max_tokens: int = 1568) -> tuple[int, int]:
    scale = min(1.0, max_edge / max(width, height))
    while True:
        w, h = max(1, int(width * scale)), max(1, int(height * scale))
        if visual_tokens(w, h) <= max_tokens:
            return w, h
        scale *= 0.999


for size in [(1920, 1080), (3840, 2160), (800, 600)]:
    w, h = fit(*size)
    print(size, "->", (w, h), visual_tokens(w, h))
```

```text
(1920, 1080) -> (1456, 819) 1560
(3840, 2160) -> (1456, 819) 1560
(800, 600) -> (800, 600) 638
```

Функция приближённо повторяет уменьшение стандартного уровня: для этих размеров результат совпал с таблицей документации. Точное правило описано на странице о координатах.

Практика: поворачивайте снимок по EXIF, обрезайте поля, не сжимайте JPEG повторно — артефакты портят мелкий текст.

## Извлечение с проверкой

Схема ответа гарантирует форму, но не правду. Проверки предметной области — отдельно:

```python
def check_receipt(receipt: dict) -> list[str]:
    errors = []
    total = sum(item["price_cents"] * item["quantity"] for item in receipt["items"])
    if total != receipt["total_cents"]:
        errors.append(f"items give {total}, receipt says {receipt['total_cents']}")
    return errors
```

Несовпадение — повод переспросить или передать человеку.

## Звук

> ⚠️ Проверить: возможности аудио у разных провайдеров быстро меняются; сверьтесь с документацией выбранного API.

Если API не принимает звук, строят конвейер: распознавание речи (speech-to-text, например открытая модель Whisper), затем текстовая модель. Теряются интонация и паралингвистика, зато транскрипт можно хранить, искать и проверять. Модели «речь в речь» обходятся без промежуточного текста и дают меньшую задержку.

## Лучшие практики

- Изображения и документы ставить перед вопросом.
- Просить цитировать прочитанное значение, а не только вывод.
- Разрешить ответ «не читается».
- Собрать набор примеров и [оценивать](../10-evals/basics.ru.md) точность по полям.

## Частые ошибки

- ❌ PDF там, где есть исходный текст → ✅ передавать текст.
- ❌ Один запрос на 200 страниц ради одной цифры → ✅ сначала найти страницу.
- ❌ Координаты без пересчёта → ✅ они даны относительно уменьшенного изображения.

## Сравнение с другими треками

Мультимодальный поиск опирается на [эмбеддинги](../06-embeddings/advanced.ru.md) — общее векторное пространство для текста и картинок.

## Связанные материалы

- [RAG](../07-rag/advanced.ru.md)

## Источники

- [Claude: PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Claude: Coordinates and bounding boxes](https://platform.claude.com/docs/en/build-with-claude/vision-coordinates)
- [openai/whisper](https://github.com/openai/whisper)
