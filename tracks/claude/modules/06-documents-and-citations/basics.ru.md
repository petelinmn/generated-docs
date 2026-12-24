---
title: "Работа с документами и цитаты: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 06-documents-and-citations
part: 1
tags: [claude, pdf, vision, images, citations, files-api, document-block, base64]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Работа с документами и цитаты: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md) · **Время:** ~1.5 ч

## О чём этот модуль

Реальные данные редко приходят чистым текстом: договоры, отчёты, скриншоты, счета. Блоки `document` и `image` передают их модели напрямую, а цитаты (citations) позволяют получить ответ, где у каждого факта указано, откуда он взят. Модуль разбирает блок документа и его источники, лимиты PDF, изображения, Files API и цитаты; сквозной сценарий на Python собирает блоки запроса, проверяет правила (документ перед вопросом, цитаты включены у всех документов) и сверяет каждую цитату с исходным текстом. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (`content` как список блоков), [модуль 03](../03-prompt-engineering/basics.ru.md) (документы перед вопросом) и [модуль 05](../05-prompt-caching/basics.ru.md) (большой документ удобно кэшировать).

К концу модуля читатель умеет:

- передать PDF, текст и изображение блоками запроса;
- включить цитаты и прочитать блоки с `citations`;
- проверить, что цитата действительно есть в источнике;
- назвать ограничения: цитировать можно текст, но не изображения.

## Как проверялся код

Ключа API при подготовке не было, поэтому код запускался против **локального мок-сервера** (как в [модуле 02](../02-messages-api/basics.ru.md)): он принимает запросы SDK `anthropic` 2.13.0, сохраняет тело и возвращает заранее заданные ответы (в том числе с цитатами) и объект файла для загрузки. Проверены форма запросов и разбор ответов; **ответы реальных моделей, фактическая обработка PDF и изображений, точность цитат не проверялись**. Лимиты и правила взяты со страниц документации «PDF support», «Vision», «Citations» и «Files API»; часть первых трёх страниц прочитана в сокращённом пересказе (помечено ниже).

## Зачем это нужно

Реальные данные редко приходят чистым текстом: договоры, отчёты, скриншоты, счета. Блоки `document` и `image` позволяют передать их модели напрямую, а цитаты — получить ответ с указанием, **откуда** взят каждый факт.

## Блок document и источники

PDF передают блоком `document`. У него есть три вида источника (`source`):

| Источник | Форма |
|---|---|
| base64 | `{"type": "base64", "media_type": "application/pdf", "data": "<base64>"}` |
| URL | `{"type": "url", "url": "https://…"}` |
| Files API | `{"type": "file", "file_id": "…"}` |

```python
import base64
pdf = base64.standard_b64encode(open("report.pdf", "rb").read()).decode()
content = [
    {"type": "document", "source": {"type": "base64", "media_type": "application/pdf", "data": pdf}},
    {"type": "text", "text": "Summarize this document."},
]
client.messages.create(model="claude-opus-5-5", max_tokens=1024, messages=[{"role": "user", "content": content}])
```

В опыте тело запроса содержало блоки `['document', 'text']` с источником `base64` и `media_type` `application/pdf`; в строке base64 **нет** переводов строки (так должно быть: `standard_b64encode` их не добавляет). Для URL и `file_id` источники в запросе были `{'type': 'url', 'url': '…'}` и `{'type': 'file', 'file_id': 'file_011mock'}`.

**Правила:**

- **документ — перед текстом** вопроса (рекомендация документации);
- PDF должен быть обычным: без пароля и шифрования;
- платформы различаются: на Amazon Bedrock и Google Cloud (Google managed) доступен только base64.

## Лимиты PDF

| Лимит | Значение |
|---|---|
| Размер запроса | 128 МБ (Claude API) |
| Страниц в запросе | 600; 100 для запросов с окном контекста меньше 1M токенов |
| Формат | стандартный PDF без пароля |

Лимиты относятся ко **всему** запросу, включая другое содержимое. Плотные PDF могут исчерпать окно контекста раньше лимита страниц. Каждая страница обрабатывается и как текст (обычно **1500–3000 токенов** в зависимости от плотности), и как изображение (до 1568 визуальных токенов); отдельной платы за PDF нет. Обычные текстовые документы (`text/plain`, например `.txt`, `.csv`, `.md`) тоже можно передавать блоком `document`; форматы `.xlsx` и `.docx` в `document` не поддерживаются.

## Изображения

Блок `image` принимает `image/jpeg`, `image/png`, `image/gif`, `image/webp` (анимированный GIF — только первый кадр) и те же три вида источника.

```python
content = [
    {"type": "text", "text": "Image 1:"},
    {"type": "image", "source": {"type": "base64", "media_type": "image/png", "data": png}},
    {"type": "text", "text": "Image 2:"},
    {"type": "image", "source": {"type": "url", "url": "https://example.com/b.jpg"}},
    {"type": "text", "text": "How are they different?"},
]
```

В опыте запрос ушёл с блоками `['text', 'image', 'text', 'image', 'text']`.

- Несколько изображений подписывайте текстом (`Image 1:`), чтобы потом на них ссылаться.
- Лучше, когда изображения идут **до** текста вопроса.
- Лимиты: до 10 МБ на изображение (5 МБ на Bedrock), до 100 изображений в запросе для моделей с контекстом 200K и до 600 для остальных; максимум 8000×8000 пикселей. Когда в запросе больше 20 изображений, действуют более строгие ограничения на размер.

> ⚠️ Проверить: уровни разрешения (длинная сторона 1568 или 2576 пикселей) и правила изменения размера взяты из сокращённого пересказа страницы «Vision»; перед использованием сверьтесь с ней.

## Files API

Если один файл используется многократно, загрузите его и ссылайтесь по `file_id`: не нужно пересылать base64 в каждом запросе.

```python
f = client.files.upload(file=pathlib.Path("report.pdf"))
print(f.id, f.filename, f.mime_type, f.downloadable, f.expires_at)
```

```text
file_011mock report.pdf application/pdf False None
```

В опыте SDK отправил multipart-запрос `POST /v1/files` с именем файла, а мок вернул объект файла (значения — ответ мока). Поля ответа: `id`, `type`, `filename`, `mime_type`, `size_bytes`, `created_at`, `downloadable`, `expires_at`. Для загруженных файлов `downloadable` равно `false`; срок жизни по умолчанию не задан (`expires_at` — `null`). Загрузка, список, метаданные и удаление бесплатны; содержимое файла в сообщении оплачивается как входные токены. Подробности — в [экспертной теории](expert.ru.md#files-api).

## Цитаты

Чтобы получить ссылки на источник, включите цитаты на **документе**: `"citations": {"enabled": true}`. Необязательные `title` и `context` стоят рядом (`context` передаётся модели, но не цитируется):

```python
doc = {"type": "document",
       "source": {"type": "text", "media_type": "text/plain", "data": "The grass is green. The sky is blue."},
       "title": "My Document", "citations": {"enabled": True}}
r = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
    messages=[{"role": "user", "content": [doc, {"type": "text", "text": "What color is the grass and sky?"}]}])
```

В опыте тело запроса содержало `"citations": {"enabled": true}` у документа. Ответ — **список блоков `text`**: обычные части и части с массивом `citations`. Склеим текст с пометками:

```python
out = []
for b in r.content:
    if b.type == "text":
        out.append(b.text + "".join(f" [{c.document_title}: {c.start_char_index}-{c.end_char_index}]" for c in (b.citations or [])))
print("".join(out))
print([(b.citations[0].type, b.citations[0].cited_text) for b in r.content if b.citations])
```

```text
According to the document, the grass is green [My Document: 0-20] and the sky is blue [My Document: 20-36].
[('char_location', 'The grass is green. '), ('char_location', 'The sky is blue.')]
```

(Ответ вернул мок для проверки разбора.) Цитата содержит `cited_text` (дословный фрагмент), `document_index` (номер документа, с нуля, по всем документам запроса), `document_title` и расположение: у текста `start_char_index` и `end_char_index` (с нуля, конец не включается).

> Включать цитаты нужно **на всех** документах запроса или ни на одном; цитировать можно текст, но не изображения (скан без текстового слоя цитировать нельзя).

## Ошибки новичков

- ❌ Вопрос перед документом → ✅ документ или изображение, затем текст.
- ❌ Base64 в каждом ходе длинного диалога → ✅ `file_id`.
- ❌ Строка base64 с переводами строк → ✅ `base64.standard_b64encode`.
- ❌ Читать только `content[0].text` в ответе с цитатами → ✅ перебирать блоки.
- ❌ Включить цитаты только на части документов → ✅ на всех или ни на одном.
- ❌ Ждать цитаты вместе с `output_config.format` → ✅ несовместимо (400).
- ❌ Excel или Word в `document` → ✅ конвертировать в текст или PDF.

## Аналогия: реферат со ссылками на страницы

Хороший реферат подкрепляет каждое утверждение ссылкой «стр. 3, строки 5–8». Читатель может открыть оригинал и проверить. Но ссылка тоже может быть выдумана, поэтому добросовестный рецензент открывает первоисточник и сверяет цитату дословно. Скан без текстового слоя нельзя процитировать: ссылаться не на что.

```mermaid
flowchart LR
  D[document blocks: citations enabled] --> Q[question text last]
  Q --> M[model]
  M --> R[text blocks with citations]
  R --> V{cited_text == source[start:end]?}
  V -->|yes| OK[show with marks]
  V -->|no| X[reject: forged citation]
```

## Сценарий: блоки запроса и проверка цитат

`text_doc` и `pdf_doc` создают блоки `document` с текстовым и base64-источником, `build_content` ставит документы перед вопросом и требует одинаковых настроек цитирования. `render` склеивает текстовые блоки ответа, добавляет пометки `[название: начало-конец]` и сверяет каждую цитату с исходным текстом по индексам символов. Ответ модели — заготовленный словарь, формат взят из этого модуля. Скрипт `cites.py` использует только стандартную библиотеку (Python 3.13):

```python
import base64

def text_doc(data, title, citations=True):
    return {"type": "document", "source": {"type": "text", "media_type": "text/plain", "data": data},
            "title": title, "citations": {"enabled": citations}}

def pdf_doc(raw: bytes):
    # standard_b64encode adds no line breaks, as the API expects
    return {"type": "document", "source": {"type": "base64", "media_type": "application/pdf",
                                           "data": base64.standard_b64encode(raw).decode()}}

def build_content(docs, question):
    kinds = {d.get("citations", {}).get("enabled", False) for d in docs}
    if len(kinds) > 1:
        raise ValueError("citations must be enabled on all documents or on none")
    return [*docs, {"type": "text", "text": question}]          # documents BEFORE the question

def render(blocks, docs):
    """Join text blocks and append [title: start-end]; verify each citation against the source."""
    out = []
    for b in blocks:
        if b["type"] != "text":
            continue
        marks = []
        for c in b.get("citations", []):
            source = docs[c["document_index"]]["source"]["data"]
            if source[c["start_char_index"]:c["end_char_index"]] != c["cited_text"]:
                raise ValueError(f"citation does not match the source: {c['cited_text']!r}")
            marks.append(f" [{docs[c['document_index']]['title']}: {c['start_char_index']}-{c['end_char_index']}]")
        out.append(b["text"] + "".join(marks))
    return "".join(out)

doc = text_doc("The grass is green. The sky is blue.", "My Document")
content = build_content([doc], "What color is the grass and sky?")
print("block types:", [b["type"] for b in content])
reply = [
    {"type": "text", "text": "According to the document, the grass is green", "citations": [
        {"type": "char_location", "cited_text": "The grass is green. ", "document_index": 0, "start_char_index": 0, "end_char_index": 20}]},
    {"type": "text", "text": " and the sky is blue", "citations": [
        {"type": "char_location", "cited_text": "The sky is blue.", "document_index": 0, "start_char_index": 20, "end_char_index": 36}]},
    {"type": "text", "text": "."},
]
print(render(reply, [doc]))
forged = [{"type": "text", "text": "The sky is red", "citations": [
    {"type": "char_location", "cited_text": "The sky is red.", "document_index": 0, "start_char_index": 20, "end_char_index": 36}]}]
try: render(forged, [doc])
except ValueError as e: print("rejected:", e)
try: build_content([doc, text_doc("x", "Other", citations=False)], "q")
except ValueError as e: print("rejected:", e)
print("pdf source keys:", sorted(pdf_doc(b"%PDF-1.4 demo")["source"]), "| newline in base64:", "\n" in pdf_doc(b"x" * 200)["source"]["data"])
```

```text
block types: ['document', 'text']
According to the document, the grass is green [My Document: 0-20] and the sky is blue [My Document: 20-36].
rejected: citation does not match the source: 'The sky is red.'
rejected: citations must be enabled on all documents or on none
pdf source keys: ['data', 'media_type', 'type'] | newline in base64: False
```

### Разбор

- Запрос: блоки идут в порядке `document`, затем `text` — документ перед вопросом. Для PDF источник `base64` содержит `type`, `media_type` и `data`, и строка не содержит переводов строки, как требует API (`newline in base64: False`).
- Ответ собран из трёх блоков: два с `citations` и один без. Пометки `[My Document: 0-20]` и `[My Document: 20-36]` указывают диапазоны символов (конец не включается), а проверка `source[start:end] == cited_text` подтвердила обе цитаты.
- Защита: «цитата» `The sky is red.` по тем же индексам не совпала с источником, поэтому `render` отверг её; смешение документов с включёнными и выключенными цитатами тоже отвергнуто. Проверка цитат не заменяет оценки качества, но ловит явную подделку.

## Когда что использовать

| Источник документа | Подходит | Не подходит, лучше |
|---|---|---|
| base64 | небольшой файл у клиента, все платформы | большие файлы, которые нужно переиспользовать: Files API |
| URL | файл доступен по открытому адресу | закрытый или временный файл |
| Files API | один файл в нескольких запросах | разовый запрос с небольшим файлом |
| текстовый источник | уже извлечённый текст | сканы: нужна обработка изображений или OCR |

Сравнение: цитаты проверяют происхождение фрагмента, а не истинность вывода из него. Для поиска по большому корпусу вместо передачи всех документов используют извлечение и ранжирование ([RAG в треке «LLM»](../../../llm/modules/07-rag/basics.ru.md)). Если документ часто используется, его кэшируют ([модуль 05](../05-prompt-caching/basics.ru.md)).

## Попробуйте сами

1. Измените в ответе `end_char_index` второй цитаты на 30. Что скажет `render`?
2. Передайте два документа, у одного из которых `citations: false`. Что произойдёт?
3. Можно ли процитировать изображение?

<details>
<summary>Ответы</summary>

1. Ошибку: срез `source[20:30]` не равен `cited_text`, значит, цитата не подтверждена источником.
2. `ValueError`: цитаты включают у всех документов запроса или ни у одного.
3. Нет: цитировать можно текст; изображение или скан без текстового слоя цитировать нельзя, для них извлекают текст отдельно.

</details>

## Итоги

- Документы и изображения передают блоками `document` и `image`; документ ставят перед вопросом.
- Источник — base64, URL или Files API; лимиты PDF относятся ко всему запросу.
- Цитаты включают на всех документах: ответ приходит блоками с `citations`.
- Цитату сверяют с источником по индексам; изображения цитировать нельзя.

**Дальше:** модель отвечает по документам; как дать ей возможность вызывать функции и получать внешние данные — в модуле [«Tool use»](../07-tool-use/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — виды документов и цитат, стоимость, кэширование, стриминг
- Ранее: [05 · Prompt caching](../05-prompt-caching/basics.ru.md), [02 · Messages API](../02-messages-api/basics.ru.md)
- Параллели: [LLM](../../../llm/overview.ru.md)

## Источники

- [PDF support](https://platform.claude.com/docs/en/build-with-claude/pdf-support)
- [Vision](https://platform.claude.com/docs/en/build-with-claude/vision)
- [Citations](https://platform.claude.com/docs/en/build-with-claude/citations)
- [Files API](https://platform.claude.com/docs/en/build-with-claude/files)
