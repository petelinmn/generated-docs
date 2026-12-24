---
title: "RAG: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-24
---

# RAG: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 06](../06-embeddings/overview.ru.md) и [модуль 02](../02-prompt-engineering/overview.ru.md). Поиск в примерах — игрушечный лексический, модель не вызывается; код запускался на Python 3.15.

## О чём этот модуль

Модель не знает правил конкретного магазина, а дообучать её на каждое изменение политики дорого. RAG (retrieval-augmented generation, генерация с дополнением поиском) решает это так: программа находит нужные фрагменты документов, вставляет их в промпт как источники, и модель отвечает по ним. Модуль показывает конвейер из четырёх шагов, промпт с источниками и отказом «не знаю», порог релевантности и отдельную проверку поиска. Сквозной пример — справочная магазина из [модуля 06](../06-embeddings/basics.ru.md). Опирается на [модуль 06](../06-embeddings/basics.ru.md) (фрагменты и поиск по близости), [модуль 02](../02-prompt-engineering/basics.ru.md) (правила в промпте) и [модуль 01](../01-how-llms-work/basics.ru.md) (окно ограничено, поэтому в промпт кладут только лучшие фрагменты).

К концу модуля читатель умеет:

- назвать четыре шага RAG и что происходит на каждом;
- собрать промпт с источниками, идентификаторами и правилом отказа;
- не вызывать модель, если поиск ничего не нашёл;
- проверить поиск отдельно от ответа (hit@k);
- отличить случаи, где нужен RAG, от случаев, где лучше другой подход.

## Конвейер

| Шаг | Что происходит |
|---|---|
| 1. Подготовка | документы режутся на чанки, чанки индексируются |
| 2. Поиск | запрос превращается в запрос к индексу, берутся top-k чанков |
| 3. Промпт | чанки вставляются как источники с идентификаторами |
| 4. Генерация | модель отвечает по источникам и цитирует |

```python
import math
import re
from collections import Counter

DOCS = {
    "d1": "Refunds are issued within 14 days of purchase.",
    "d2": "Shipping takes 3 to 5 business days inside the EU.",
    "d3": "To reset your password use the link on the login page.",
}

def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())

def score(query, doc):
    # toy lexical score; a real system would use embeddings or BM25
    q, d = Counter(tokens(query)), Counter(tokens(doc))
    return sum(min(q[t], d[t]) for t in q) / math.sqrt(len(tokens(doc)))

def retrieve(query, k=2):
    ranked = sorted(DOCS, key=lambda i: -score(query, DOCS[i]))
    return [i for i in ranked[:k] if score(query, DOCS[i]) > 0]

def build_prompt(query, ids):
    sources = "\n".join(f"[{i}] {DOCS[i]}" for i in ids)
    return ("Answer using only the sources. Cite ids like [d1]. "
            "If they do not contain the answer, say you do not know.\n"
            f"<sources>\n{sources}\n</sources>\nQuestion: {query}")

q = "How many days for refunds?"
ids = retrieve(q)
print(ids)
print(build_prompt(q, ids))
print(retrieve("quantum physics"))
```

```text
['d1', 'd2']
Answer using only the sources. Cite ids like [d1]. If they do not contain the answer, say you do not know.
<sources>
[d1] Refunds are issued within 14 days of purchase.
[d2] Shipping takes 3 to 5 business days inside the EU.
</sources>
Question: How many days for refunds?
[]
```

## Промпт с источниками

- Источники в тегах, у каждого идентификатор.
- Правило: отвечать только по источникам, цитировать идентификаторы.
- Правило на случай отсутствия ответа: «не знаю».

Запрос без совпадений вернул пустой список: в таком случае лучше не вызывать модель или ответить отказом.

## Игрушечный поиск

Здесь поиск считает общие слова. Он находит `d1` по «refunds», но и `d2` попал в top-2 из-за слова `days`: лексический поиск не понимает смысла. Поэтому на практике используют эмбеддинги, BM25 или их сочетание.

## Типичные ошибки новичков

- ❌ Вставлять в промпт всё подряд → ✅ только top-k.
- ❌ Не дать правило «не знаю» → ✅ добавить.
- ❌ Оценивать только финальный ответ → ✅ и поиск отдельно.

## Аналогия: экзамен с открытой книгой

Студент на экзамене с открытой книгой не заучивает всё, а быстро находит нужную страницу и отвечает по ней, указывая страницу. Поиск — это умение найти страницу, модель — умение прочитать и пересказать. Если страница выбрана неверно, даже лучший студент ответит неверно; если нужной страницы в книге нет, честный ответ — «в книге этого нет». Поэтому качество RAG складывается из двух частей: качества поиска и качества ответа.

```mermaid
flowchart LR
    subgraph prepare[1. Preparation]
      D[documents] --> C[chunks] --> I[(index)]
    end
    Q[question] --> R[2. Retrieval top-k]
    I --> R
    R -->|none found| N[refusal, no model call]
    R --> P[3. Prompt with sources]
    P --> M[4. Generation]
    M --> A[answer with ids]
```

## Сценарий: справочная с источниками

Четыре документа справочной лежат в словаре `DOCS`. `retrieve` ранжирует их и отбрасывает совсем не подходящие; `build_prompt` собирает промпт с тегами `<sources>` и идентификаторами; `answer` не вызывает модель, если источников нет. Вместо модели — заглушка `stub_model`, которая цитирует подходящую строку источника: так запуск воспроизводим без сети. Поиск — игрушечный лексический (общие слова, нормализованные отбрасыванием окончания `s`); в настоящей системе его заменяют эмбеддинги или BM25. Скрипт `rag.py` использует только стандартную библиотеку (Python 3.13):

```python
import math
import re
from collections import Counter

DOCS = {
    "d1": "Refunds are issued within 14 days of purchase.",
    "d2": "Shipping takes 3 to 5 business days inside the EU.",
    "d3": "To reset your password use the link on the login page.",
    "d4": "Gift cards cannot be refunded after activation.",
}

def tokens(text):
    return re.findall(r"[a-z0-9]+", text.lower())

STOP = {"how", "many", "the", "a", "to", "for", "of", "do", "i", "my", "can", "is", "are", "in", "on", "after"}

def score(query, doc):
    # toy lexical score over stems; a real system would use embeddings or BM25
    q = Counter(t.rstrip("s") for t in tokens(query) if t not in STOP)
    d = Counter(t.rstrip("s") for t in tokens(doc))
    return sum(min(q[t], d[t]) for t in q) / math.sqrt(len(tokens(doc)))

def retrieve(query, k=2, threshold=0.0):
    ranked = sorted(DOCS, key=lambda i: -score(query, DOCS[i]))
    return [i for i in ranked[:k] if score(query, DOCS[i]) > threshold]

def build_prompt(query, ids):
    sources = "\n".join(f"[{i}] {DOCS[i]}" for i in ids)
    return ("Answer using only the sources. Cite ids like [d1]. "
            "If they do not contain the answer, say you do not know.\n"
            f"<sources>\n{sources}\n</sources>\nQuestion: {query}")

def stub_model(prompt):
    # stands in for a model: quotes the first source sentence that shares words with the question
    question = prompt.rsplit("Question:", 1)[1]
    for line in prompt.split("<sources>")[1].split("</sources>")[0].strip().splitlines():
        sid, body = line.split("] ", 1)
        if score(question, body) > 0:
            return f"{body} {sid}]"
    return "I do not know."

def answer(query, calls):
    ids = retrieve(query)
    if not ids:
        return "No sources found.", ids          # skip the model call entirely
    calls.append(query)
    return stub_model(build_prompt(query, ids)), ids

calls = []
for q in ["How many days for refunds?", "Can I refund a gift card?", "quantum physics"]:
    a, ids = answer(q, calls)
    print(f"{q!r} -> {ids} -> {a}")
print("model calls:", len(calls))

# evaluate retrieval separately from the answer: did the right chunk reach the top-k?
CASES = [("How many days for refunds?", "d1"), ("reset password", "d3"),
         ("Shipping time in the EU", "d2"), ("Can I refund a gift card?", "d4")]
for k in (1, 2):
    hits = sum(want in retrieve(q, k) for q, want in CASES)
    print(f"hit@{k}: {hits}/{len(CASES)}")
```

```text
'How many days for refunds?' -> ['d1', 'd2'] -> Refunds are issued within 14 days of purchase. [d1]
'Can I refund a gift card?' -> ['d4', 'd1'] -> Gift cards cannot be refunded after activation. [d4]
'quantum physics' -> [] -> No sources found.
model calls: 2
hit@1: 4/4
hit@2: 4/4
```

### Разбор

- Вопрос о возврате: в top-2 попали `d1` и `d2`. Нужный документ первый, а `d2` («Доставка…») прошёл по общему слову `days` — лексический поиск не понимает смысла. Заглушка модели выбрала строку `d1` и процитировала её с идентификатором `[d1]`. В реальной системе лишний источник в промпте стоит токенов и может сбить модель, поэтому задают порог (см. «Попробуйте сами»).
- Вопрос про подарочную карту нашёл `d4` первым, и ответ процитировал именно правило об исключении: общий документ о возврате `d1` стоит ниже. Для таких случаев и нужны несколько источников: модель видит и правило, и исключение.
- Запрос «quantum physics» ничего не нашёл. `answer` вернула отказ, не обращаясь к модели: в выводе `model calls: 2` при трёх вопросах. Это экономит деньги и исключает выдумки, а если вызвать модель без источников, она ответит по своим общим знаниям — именно то, чего RAG пытается избежать.
- Последние строки проверяют поиск отдельно от ответа: для набора пар «вопрос — нужный документ» считается доля случаев, когда нужный документ попал в top-k (hit@k). Здесь на четырёх случаях и `hit@1`, и `hit@2` равны 4/4; на реальных данных с ростом `k` метрика растёт, но растёт и шум в промпте. Если ответ плох, а поиск хорош, чинят промпт; если поиск плох — индекс, нарезку или модель эмбеддингов.

## Когда что использовать

| Подход | Подходит | Не подходит |
|---|---|---|
| RAG | знания меняются, нужны источники и цитаты | нужен новый стиль или навык |
| всё в промпте | документов мало, помещаются в окно | корпус большой, дорого каждый раз |
| дообучение ([модуль 14](../14-fine-tuning/basics.ru.md)) | формат, тон, узкая задача | факты, которые часто меняются |
| инструмент ([модуль 05](../05-tool-use/basics.ru.md)) | данные по идентификатору из системы | поиск по смыслу в текстах |
| обычный поиск без модели | пользователю достаточно списка ссылок | нужен связный ответ |

Сравнение: RAG — это «знания снаружи», дообучение — «навыки внутри». Обновить знание в RAG — заменить документ и переиндексировать; в дообучении — повторить обучение. Поэтому часто начинают с RAG и промпта и переходят к дообучению только при устойчивой проблеме формата.

## Попробуйте сами

1. Вызовите `retrieve("How many days for refunds?", k=2, threshold=0.4)`. Что изменится?
2. Замените в `d1` «14 days» на «30 days» и повторите вопрос. Что ответит система и что это говорит об обновлении знаний?
3. Найдите `retrieve("gift refunds", k=2)`. Какой документ первый?

<details>
<summary>Ответы</summary>

1. Вернётся `['d1']`: оценки были 0.707 для `d1` и 0.316 для `d2`, порог 0.4 отсёк шум. Порог подбирают на проверочном наборе.
2. «Refunds are issued within 30 days of purchase. [d1]»: ответ следует источнику без дообучения. Заменить документ и переиндексировать достаточно (в этой заглушке индекса нет, и поиск идёт по словарю напрямую).
3. `['d4', 'd1']`: слово `gift` встречается только в `d4`, `refunds` — в `d1`; `d4` выше, потому что совпадает больше слов.

</details>

## Итоги

- RAG — четыре шага: подготовка, поиск, промпт с источниками, генерация.
- Источники получают идентификаторы, а промпт требует цитировать и отказываться, если ответа нет.
- Если поиск ничего не нашёл, модель не вызывают.
- Поиск оценивают отдельно от ответа (hit@k).
- RAG добавляет знания, а не навыки: для формата и стиля нужны другие средства.

**Дальше:** в RAG шаги жёстко заданы программой. Что, если модель сама решает, искать ли ещё раз и какой инструмент вызвать, — в модуле [«Агенты»](../08-agents/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Эмбеддинги](../06-embeddings/overview.ru.md)

## Источники

- [Retrieval-Augmented Generation for Knowledge-Intensive NLP Tasks (Lewis et al., 2020)](https://arxiv.org/abs/2005.11401)
- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
