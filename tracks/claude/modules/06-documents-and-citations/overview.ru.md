---
title: "Работа с документами и цитаты"
lang: ru
track: claude
kind: module
doc: overview
slug: 06-documents-and-citations
part: 1
levels: [1, 2, 3, 4]
tags: [claude, pdf, vision, images, citations, files-api, document-block]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-04
---

# Работа с документами и цитаты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Claude принимает не только текст: в сообщение пользователя можно положить PDF и обычные текстовые документы (блок `document`) и изображения (блок `image`). Источник задают тремя способами: base64, URL или `file_id` из Files API. Если включить цитаты (`citations: {enabled: true}`), ответ будет разбит на текстовые блоки, к которым привязаны ссылки на точные места в документе: символы, страницы или блоки. Это основа ответов с проверяемыми источниками.

## Ключевые идеи

- **Документ или изображение — блок в `content`** сообщения пользователя; документы и изображения лучше ставить **до** текста вопроса.
- **Три источника:** `base64`, `url`, `file` (`file_id`). На некоторых платформах доступен только base64.
- **Лимиты запроса:** PDF — до 600 страниц (100 для моделей с контекстом меньше 1M); запрос — до 128 МБ; изображений — до 100 или 600 за запрос.
- **Цена в токенах:** страница PDF — обычно 1500–3000 токенов текста плюс токены изображения; изображение считается по патчам 28×28.
- **Files API** загружает файл один раз, чтобы потом ссылаться на него по `file_id` и не пересылать base64 в каждом ходе.
- **Цитаты:** `citations: {enabled: true}` на документе; ответ — список блоков `text`, у которых есть массив `citations` с `cited_text` и расположением.
- **Три вида расположения:** `char_location` (текст), `page_location` (PDF), `content_block_location` (свои блоки).
- **`cited_text` не считается выходными токенами.**
- **Цитаты несовместимы с `output_config.format`** (структурированный вывод): запрос вернёт 400.
- **Кэшируйте документ** целиком: `cache_control` на блоке верхнего уровня.

## Минимальный пример

```python
import base64
pdf = base64.standard_b64encode(open("report.pdf", "rb").read()).decode()
message = client.messages.create(
    model="claude-opus-5-5", max_tokens=1024,
    messages=[{"role": "user", "content": [
        {"type": "document", "source": {"type": "base64", "media_type": "application/pdf", "data": pdf}},
        {"type": "text", "text": "Summarize this document."},
    ]}],
)
```

Документ идёт первым блоком, вопрос — вторым. Код проверен против локального мок-сервера (см. «Как проверялся код» в [базовой теории](basics.ru.md)).

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Вопросы по PDF, отчёту, договору | блок `document` |
| Анализ скриншота, графика, фото | блок `image` |
| Один и тот же файл в нескольких запросах | Files API + `file_id` |
| Ответ со ссылками на источник | `citations: {enabled: true}` |
| Ответ строго JSON и цитаты | нельзя одновременно: выбрать одно |
| Сканы без текстового слоя | цитировать нельзя (только текст) |
| Таблицы Excel, документы Word | не поддерживаются в `document`: конвертировать в текст или PDF |

- ❌ Не пересылайте большой base64 в каждом ходе диалога: используйте `file_id`.
- ❌ Не принимайте `file_id` от конечных пользователей: файлы привязаны к рабочему пространству.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `document` и `image`, три источника, лимиты, Files API, цитаты, разбор ответа |
| [2. Продвинутая теория](advanced.ru.md) | типы документов и цитат, несколько изображений, стоимость, кэширование, стриминг цитат, несовместимости |
| [3. Экспертная теория](expert.ru.md) | справочник лимитов и полей, ошибки Files API, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn claude 06-documents-and-citations level 5` |
| 6. Тесты | пока не создан — `/learn claude 06-documents-and-citations level 6` |

## Связанные материалы

- Общая теория в треке LLM: [RAG](../../../llm/modules/07-rag/overview.ru.md)
- Общая теория в треке LLM: [Эмбеддинги и векторный поиск](../../../llm/modules/06-embeddings/overview.ru.md)
- Пререквизиты: [02 · Messages API](../02-messages-api/overview.ru.md), [05 · Prompt caching](../05-prompt-caching/overview.ru.md), [04 · Structured outputs](../04-structured-output/overview.ru.md) (несовместимость с цитатами)
- Дальше: [07 · Tool use](../07-tool-use/overview.ru.md)
- Аналоги в других треках: [LLM](../../../llm/overview.ru.md) (RAG), [Python](../../../python/overview.ru.md)
- [Рецепт: структурированное извлечение](../../recipes/structured-extraction/overview.ru.md)
- [Рецепт: RAG с Claude](../../recipes/rag-with-claude/overview.ru.md)
