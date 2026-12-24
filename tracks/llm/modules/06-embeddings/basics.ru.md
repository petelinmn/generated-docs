---
title: "Эмбеддинги: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 06-embeddings
part: 1
tags: [llm,embeddings,vector-search,cosine-similarity,chunking,semantic-search]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy vectors"
status: draft
updated: 2026-12-24
---

# Эмбеддинги: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-how-llms-work/overview.ru.md). Векторы в примерах игрушечные, вызовов моделей нет; код запускался на Python 3.15.

## О чём этот модуль

Поиск по ключевым словам не найдёт статью «Как вернуть деньги» по запросу «хочу возврат средств»: общих слов нет. Эмбеддинг (embedding) превращает текст в вектор — список чисел, где близкие по смыслу тексты оказываются рядом. Модуль объясняет, как вектор получается, как мерить близость (косинусное сходство), как строится поиск и зачем документы режут на фрагменты. Сквозной пример — справочная магазина: три статьи о возврате, доставке и пароле. Опирается на [модуль 01](../01-how-llms-work/basics.ru.md) (токены и размер окна) и [модуль 05](../05-tool-use/basics.ru.md) (поиск можно отдать модели как инструмент); списки и функции — из [трека Python](../../../python/modules/03-control-flow-and-functions/basics.ru.md).

К концу модуля читатель умеет:

- объяснить, что такое эмбеддинг и чем модель эмбеддингов отличается от генеративной;
- посчитать косинусное сходство и построить поиск по вектору запроса;
- нарезать текст на фрагменты с перекрытием;
- назвать причины, по которым поиск по смыслу ошибается.

## Что такое эмбеддинг

Модель эмбеддингов принимает текст и возвращает вектор фиксированной длины. Это не генеративная модель: она ничего не отвечает, а только кодирует. Размерность и качество зависят от модели.

## Косинусное сходство

Сходство — косинус угла между векторами: от −1 до 1, чем ближе к 1, тем ближе по смыслу. Длина вектора не важна:

```python
import math

DOCS = {
    "cats": [0.9, 0.1, 0.0],
    "kittens": [0.85, 0.2, 0.05],
    "cars": [0.1, 0.9, 0.2],
    "engines": [0.05, 0.8, 0.4],
}

def cosine(a, b):
    dot = sum(x * y for x, y in zip(a, b))
    return dot / (math.hypot(*a) * math.hypot(*b))

def search(query_vec, k=2):
    ranked = sorted(DOCS, key=lambda d: -cosine(query_vec, DOCS[d]))
    return [(d, round(cosine(query_vec, DOCS[d]), 3)) for d in ranked[:k]]

print(search([0.88, 0.15, 0.02]))
print(search([0.1, 0.85, 0.3]))
print("scaled vector same score:", round(cosine([1, 2, 3], [2, 4, 6]), 3))
```

```text
[('cats', 0.998), ('kittens', 0.997)]
[('cars', 0.993), ('engines', 0.991)]
scaled vector same score: 1.0
```

Вектор `[1, 2, 3]` и его удвоение дают сходство 1.0. Для нормализованных векторов косинус равен скалярному произведению.

## Поиск

1. Заранее закодировать документы и сохранить векторы.
2. Закодировать запрос **той же моделью**.
3. Взять `k` документов с наибольшим сходством.

## Чанки

Документ режут на куски, подходящие по размеру модели и смыслу. Небольшое перекрытие сохраняет предложения на границах:

```python
def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

text = "one two three four five six seven eight nine ten".split()
for c in chunk(text, 4, 1):
    print(" ".join(c))
```

```text
one two three four
four five six seven
seven eight nine ten
```

Каждый следующий чанк начинается с последнего слова предыдущего. Размер в примере — слова; в практике считают токены ([модуль 01](../01-how-llms-work/basics.ru.md#токены)).

## Типичные ошибки новичков

- ❌ Смешивать модели → ✅ одна модель на индекс.
- ❌ Резать посреди мысли → ✅ перекрытие и границы по смыслу.
- ❌ Ждать точного совпадения → ✅ поиск возвращает похожее.

## Аналогия: карта смыслов

Представьте карту, где каждый текст — точка, а расстояние отражает смысловую близость: «возврат» и «вернуть деньги» стоят рядом, «пароль» — на другом конце. Модель эмбеддингов рисует эту карту; поиск — это вопрос «какие точки ближе всего к точке запроса». Вместо двух координат у настоящих моделей сотни или тысячи, но принцип тот же. Карты разных моделей несовместимы: точка с одной карты на другую не переносится.

```mermaid
flowchart LR
    A[articles] -->|chunk| C[chunks]
    C -->|embedding model| V[(vector index)]
    Q[query] -->|same model| QV[query vector]
    QV -->|cosine similarity| V
    V --> R[top k chunks]
```

## Сценарий: поиск по справочной

Настоящую модель эмбеддингов в запуске заменяет игрушечная: у неё три оси-понятия (деньги, доставка, аккаунт), а слово увеличивает счётчик своей оси. Это не настоящая модель — у неё нет «понимания», — но она позволяет увидеть механику: вектор, косинус, ранжирование, нарезку. Скрипт `embed.py` использует только стандартную библиотеку (Python 3.13):

```python
import math

# Toy "embedding model": each axis is a concept, words of one concept share an axis.
CONCEPTS = {
    "money":    {"refund", "money", "pay", "payment", "price", "charge", "invoice"},
    "delivery": {"delivery", "ship", "shipping", "courier", "parcel", "arrive", "track"},
    "account":  {"password", "login", "account", "email", "reset", "sign"},
}
AXES = list(CONCEPTS)

def embed(text):
    words = text.lower().replace("?", "").replace(".", "").split()
    return [sum(w in CONCEPTS[a] for w in words) for a in AXES]

def cosine(a, b):
    na, nb = math.hypot(*a), math.hypot(*b)
    if na == 0 or nb == 0:
        return 0.0
    return sum(x * y for x, y in zip(a, b)) / (na * nb)

ARTICLES = {
    "How to get a refund": "refund money back payment charge invoice",
    "Tracking your parcel": "courier delivery track parcel arrive",
    "Reset your password": "password reset login email account",
    "Shipping prices": "shipping price delivery charge",
}
INDEX = {title: embed(body) for title, body in ARTICLES.items()}

def search(query, k=2):
    q = embed(query)
    ranked = sorted(INDEX, key=lambda t: -cosine(q, INDEX[t]))
    return [(t, round(cosine(q, INDEX[t]), 3)) for t in ranked[:k]]

print("vectors:", {t[:12]: v for t, v in INDEX.items()})
for q in ["where is my parcel", "I want my money back", "cannot sign in"]:
    print(q, "->", search(q))
print("no known words:", search("hello there", k=1))

def chunk(words, size, overlap):
    step = size - overlap
    return [words[i:i + size] for i in range(0, max(len(words) - overlap, 1), step)]

policy = ("Refunds are paid within five days. Parcels arrive in three days. "
          "Use the courier link to track a parcel. Reset the password by email.").split()
for i, c in enumerate(chunk(policy, 8, 2)):
    print(i, embed(" ".join(c)), " ".join(c))

# vectors from different models can have different lengths; zip() truncates silently
print("mixed dimensions:", cosine([1, 0, 0], [1, 0]))
```

```text
vectors: {'How to get a': [5, 0, 0], 'Tracking you': [0, 5, 0], 'Reset your p': [0, 0, 5], 'Shipping pri': [2, 2, 0]}
where is my parcel -> [('Tracking your parcel', 1.0), ('Shipping prices', 0.707)]
I want my money back -> [('How to get a refund', 1.0), ('Shipping prices', 0.707)]
cannot sign in -> [('Reset your password', 1.0), ('How to get a refund', 0.0)]
no known words: [('How to get a refund', 0.0)]
0 [0, 1, 0] Refunds are paid within five days. Parcels arrive
1 [0, 2, 0] Parcels arrive in three days. Use the courier
2 [0, 3, 1] the courier link to track a parcel. Reset
3 [0, 1, 3] parcel. Reset the password by email.
mixed dimensions: 1.0
```

### Разбор

- Строка `vectors` — индекс: каждая статья превращена в вектор один раз заранее. «Как вернуть деньги» — `[5, 0, 0]` (все слова про деньги), «Цены доставки» — `[2, 2, 0]` (смесь двух понятий).
- Запрос «I want my money back» не содержит ни одного слова заголовка «How to get a refund», но найден с сходством 1.0: слова `money` и `refund` лежат на одной оси. В этом отличие от поиска по ключевым словам. Вторым идёт «Shipping prices» с 0.707: статья наполовину про деньги. Запрос «where is my parcel» ведёт к статье о посылке.
- Запрос «hello there» не содержит известных слов: его вектор нулевой, сходство со всеми 0.0, и `search` всё равно возвращает «первую» статью — просто потому что все равны. Поиск по смыслу всегда возвращает `k` результатов; сам он не говорит «ничего подходящего». Для этого вводят порог сходства.
- Нарезка: окно в 8 слов с перекрытием 2 даёт четыре фрагмента, и каждый имеет свой вектор. Фрагмент 3 `[0, 1, 3]` почти целиком про аккаунт, фрагмент 1 `[0, 2, 0]` — про доставку. Если бы вся политика лежала одним вектором, `[0, 3, 4]`-подобная смесь не была бы близка ни к одной теме. Мелкие фрагменты точнее, но теряют контекст; перекрытие смягчает разрыв на границе. Слово `Refunds` в первом фрагменте не засчитано (счётчик 0): токенизация игрушки не знает форм слова — настоящие модели такой проблемы не имеют.
- Последняя строка: векторы разной длины не вызвали ошибку — `zip` обрезает длинный, и сходство `1.0` неверно. Так выглядит смешение моделей: если при построении индекса и при запросе использовались разные модели, числа получаются, но смысла в них нет. Размерность и модель сохраняют вместе с индексом и проверяют.

## Когда что использовать

| Подход | Находит | Слабое место |
|---|---|---|
| эмбеддинги | близкое по смыслу, перефразировки | коды, идентификаторы, редкие имена |
| поиск по ключевым словам (BM25) | точные слова и идентификаторы | синонимы и перефразировки |
| полнотекстовый поиск СУБД | слова с морфологией | смысл |
| структурированный запрос | точные значения полей | свободный текст |
| инструмент ([модуль 05](../05-tool-use/basics.ru.md)) | данные по идентификатору | неизвестный идентификатор |

Сравнение: эмбеддинги и ключевые слова дополняют друг друга. Номер заказа A-100 эмбеддинг найдёт плохо, а фразу «не пришла посылка» — хорошо; на практике их часто объединяют (гибридный поиск). Векторы хранят в специальных индексах или в обычной СУБД с расширением ([PostgreSQL и pgvector](../../../postgresql/overview.ru.md)).

## Попробуйте сами

1. Найдите `search("money money money", k=1)`. Изменится ли сходство по сравнению с «money»?
2. Найдите `search("refunds", k=1)`. Что вернётся и почему верить результату нельзя?
3. Вызовите `cosine([1, 0, 0], [1, 0])`. Будет ли ошибка?

<details>
<summary>Ответы</summary>

1. Нет, `1.0`: вектор `[3, 0, 0]` и `[1, 0, 0]` направлены одинаково, косинус не зависит от длины.
2. Вернётся «How to get a refund» со сходством `0.0`: форма `refunds` не в словаре, вектор `[0, 0, 0]`, а статья оказалась первой лишь по порядку в словаре при равных оценках. Нужен порог сходства.
3. Нет, результат `1.0`: `zip` обрезает длинный вектор молча. Длины надо сравнивать явно.

</details>

## Итоги

- Эмбеддинг — вектор фиксированной длины; близкие по смыслу тексты дают близкие векторы.
- Близость меряют косинусом: длина вектора не важна.
- Документы кодируют заранее, запрос — той же моделью; смешивать модели нельзя.
- Текст режут на фрагменты с перекрытием: мелкие точнее, крупные сохраняют контекст.
- Поиск всегда возвращает `k` результатов; «ничего нет» определяется порогом.

**Дальше:** найденные фрагменты ещё нужно дать модели, чтобы она ответила по ним. Как связать поиск и генерацию — в модуле [«RAG»](../07-rag/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [05 · Tool use](../05-tool-use/overview.ru.md)

## Источники

- [Embeddings — Anthropic docs](https://docs.anthropic.com/en/docs/build-with-claude/embeddings)
- [Cosine similarity — Wikipedia](https://en.wikipedia.org/wiki/Cosine_similarity)
