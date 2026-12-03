---
title: "Как работают LLM: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 01-how-llms-work
part: 1
tags: [llm,token,tokenization,bpe,next-token-prediction,temperature,sampling,context-window,hallucination]
versions: "Python 3.12+ (checked on 3.15); no model or provider specifics"
status: draft
updated: 2026-12-03
---

# Как работают LLM: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались на Python 3.15 без сети и без ключа API. Это **игрушечные** модели: они показывают механизм, а не качество настоящих. Выводы скопированы из запусков.

## Что такое LLM

Модель получает последовательность токенов и для каждой позиции выдаёт вероятности следующего токена. Больше в ней нет ничего «магического»: «понимание», перевод, программирование — следствия того, что предсказание следующего токена на огромном корпусе заставило модель выучить структуру языка и мира.

| Понятие | Что это |
|---|---|
| Токен | кусок текста: слово, часть слова, знак, пробел |
| Словарь | фиксированный набор токенов, известных модели |
| Логиты | сырые оценки модели для каждого токена словаря |
| Вероятности | логиты, превращённые функцией softmax |
| Выборка | выбор одного токена из распределения |
| Окно контекста | максимум токенов, которые модель видит за раз |

## Токены

Текст режется не на слова, а на **токены**. Частые слова — один токен, редкие распадаются на части, неизвестные — на отдельные символы или байты. Большинство словарей строят алгоритмом **byte-pair encoding** (BPE): начать с символов и многократно склеивать самую частую соседнюю пару. Игрушечная версия:
```python
from collections import Counter

# A toy byte-pair-encoding trainer: start from characters, repeatedly merge the most frequent adjacent pair
corpus = ["low", "low", "low", "lower", "lowest", "newer", "newer", "wider"]

def train(words, merges):
    seqs = [list(w) for w in words]
    learned = []
    for _ in range(merges):
        pairs = Counter()
        for s in seqs:
            pairs.update(zip(s, s[1:]))
        if not pairs: break
        (a, b), n = pairs.most_common(1)[0]            # ties resolve by first occurrence
        learned.append((a, b))
        for s in seqs:                                 # apply the merge everywhere
            i = 0
            while i < len(s) - 1:
                if (s[i], s[i + 1]) == (a, b):
                    s[i:i + 2] = [a + b]
                else:
                    i += 1
    return learned

def encode(word, merges):
    s = list(word)
    for a, b in merges:                                # replay merges in the order they were learned
        i = 0
        while i < len(s) - 1:
            if (s[i], s[i + 1]) == (a, b):
                s[i:i + 2] = [a + b]
            else:
                i += 1
    return s

merges = train(corpus, 6)
print("merges:", [a + b for a, b in merges])
for w in ["lower", "lowest", "newest", "wild"]:
    print(f"{w:7} -> {encode(w, merges)}")
```

```text
merges: ['lo', 'low', 'er', 'ne', 'new', 'newer']
lower   -> ['low', 'er']
lowest  -> ['low', 'e', 's', 't']
newest  -> ['new', 'e', 's', 't']
wild    -> ['w', 'i', 'l', 'd']
```

Слова `lower` и `newer`, часто встречавшиеся в корпусе, стали почти целыми токенами, а `wild`, которого не было, распалось на символы. Поэтому длина текста в токенах не равна длине в словах: редкие слова, числа, имена и тексты на языках, мало представленных в обучении, «дороже».

## Предсказание следующего токена

Модель считает вероятность каждого токена словаря. Даже крошечная таблица частот делает то же самое по сути; важна длина контекста, по которому строится прогноз:
```python
from collections import Counter, defaultdict

text = ("the capital of france is paris . "
        "the capital of spain is madrid . "
        "the capital of italy is rome .").split()

def train(tokens, n):
    table = defaultdict(Counter)                       # context of n-1 tokens -> counts of the next token
    for i in range(len(tokens) - n + 1):
        table[tuple(tokens[i:i + n - 1])][tokens[i + n - 1]] += 1
    return table

def next_token(table, context):
    counts = table.get(tuple(context))
    return counts.most_common(1)[0][0] if counts else None     # greedy: the most frequent continuation

prompt = "the capital of spain is".split()
for n in (2, 3, 5):
    table = train(text, n)
    print(f"context of {n - 1} token(s): ...{prompt[-(n - 1):]} -> {next_token(table, prompt[-(n - 1):])}")
```

```text
context of 1 token(s): ...['is'] -> paris
context of 2 token(s): ...['spain', 'is'] -> madrid
context of 4 token(s): ...['capital', 'of', 'spain', 'is'] -> madrid
```

С контекстом из одного токена `is` модель не знает, о какой стране речь, и берёт первый из равных вариантов. С контекстом `spain is` она находит верное продолжение. Настоящая LLM использует десятки тысяч токенов контекста и вместо таблицы частот — нейросеть, но принцип тот же: прогноз зависит от того, что в контексте.

## Выборка и температура

Из логитов получают вероятности функцией **softmax**. **Температура** делит логиты перед softmax: низкая делает распределение острее, высокая — ровнее. Затем токен выбирают: жадно (самый вероятный) или случайно по вероятностям:
```python
import math, random

tokens = ["Paris", "Lyon", "France", "the", "banana"]
logits = [4.0, 2.5, 2.0, 1.0, -1.0]                   # raw scores from the model for the next token

def softmax(logits, temperature=1.0):
    scaled = [x / temperature for x in logits]
    m = max(scaled)                                    # subtract the maximum for numerical stability
    exps = [math.exp(x - m) for x in scaled]
    total = sum(exps)
    return [e / total for e in exps]

for t in (0.5, 1.0, 2.0):
    probs = softmax(logits, t)
    print(f"T={t}: " + ", ".join(f"{tok} {p:.2f}" for tok, p in zip(tokens, probs)))

def top_k(probs, k):
    keep = sorted(range(len(probs)), key=lambda i: -probs[i])[:k]
    mass = sum(probs[i] for i in keep)
    return {i: probs[i] / mass for i in keep}          # renormalise the survivors

def top_p(probs, p):
    keep, total = {}, 0.0
    for i in sorted(range(len(probs)), key=lambda i: -probs[i]):
        keep[i] = probs[i]; total += probs[i]
        if total >= p: break                           # the smallest set whose mass reaches p
    mass = sum(keep.values())
    return {i: v / mass for i, v in keep.items()}

probs = softmax(logits, 1.0)
print("greedy:", tokens[max(range(len(probs)), key=probs.__getitem__)])
print("top-k=2:", {tokens[i]: round(v, 2) for i, v in top_k(probs, 2).items()})
print("top-p=0.9:", {tokens[i]: round(v, 2) for i, v in top_p(probs, 0.9).items()})

rng = random.Random(0)                                 # a fixed seed makes sampling repeatable
draws = rng.choices(tokens, weights=probs, k=1000)
print("1000 samples at T=1:", {t: draws.count(t) for t in tokens})
```

```text
T=0.5: Paris 0.93, Lyon 0.05, France 0.02, the 0.00, banana 0.00
T=1.0: Paris 0.71, Lyon 0.16, France 0.10, the 0.04, banana 0.00
T=2.0: Paris 0.47, Lyon 0.22, France 0.17, the 0.10, banana 0.04
greedy: Paris
top-k=2: {'Paris': 0.82, 'Lyon': 0.18}
top-p=0.9: {'Paris': 0.74, 'Lyon': 0.16, 'France': 0.1}
1000 samples at T=1: {'Paris': 716, 'Lyon': 148, 'France': 97, 'the': 36, 'banana': 3}
```

- При `T=0.5` почти вся вероятность у `Paris` (0.93), при `T=2.0` она размазана: у «банана» уже 0.04.
- Жадный выбор всегда даёт `Paris`; случайный при `T=1` выдаёт `Paris` примерно в 70% случаев, остальное — другие токены. Точные числа зависят от зерна генератора случайных чисел.
- Температура `0` в API обычно означает почти жадный выбор: делить на ноль нельзя, поэтому провайдеры обрабатывают этот случай отдельно.

Температуру повышают для идей и текстов, понижают для извлечения данных и кода.

## Окно контекста

Модель видит только последние N токенов: в них входят системные инструкции, вся история разговора, вставленные документы **и** ответ модели. Что не влезло, исчезает. Простейшая стратегия — отбросить самые старые сообщения:
```python
def estimate_tokens(text):
    return max(1, round(len(text.split()) * 1.3))      # a rough rule of thumb, NOT a real tokenizer

def fit_to_window(system, history, window, reserve_for_answer):
    budget = window - reserve_for_answer - estimate_tokens(system)   # the system prompt is always kept
    kept, used = [], 0
    for role, text in reversed(history):                # walk from the newest message backwards
        cost = estimate_tokens(text)
        if used + cost > budget: break
        kept.append((role, text)); used += cost
    kept.reverse()
    return kept, budget - used

history = [("user", "My name is Alice and I live in Lyon " * 3),
           ("assistant", "Nice to meet you Alice " * 3),
           ("user", "What is a good book about distributed systems"),
           ("assistant", "Designing Data Intensive Applications is a popular choice"),
           ("user", "What is my name")]
kept, left = fit_to_window("You are a helpful assistant.", history, window=60, reserve_for_answer=20)
print(f"kept {len(kept)} of {len(history)} messages, {left} tokens of budget left")
for role, text in kept:
    print(f"  {role}: {text[:40]}")
print("the first message (with the name) was dropped:", history[0] not in kept)
```

```text
kept 3 of 5 messages, 9 tokens of budget left
  user: What is a good book about distributed sy
  assistant: Designing Data Intensive Applications is
  user: What is my name
the first message (with the name) was dropped: True
```

Первое сообщение, где пользователь назвал имя, выпало, и на вопрос «как меня зовут?» модель ответить не сможет. Подсчёт здесь грубый (слова × 1.3): настоящие токенизаторы считают точнее, а количество токенов в запросе обычно возвращает сам API. Приёмы получше — в модуле 12.

## Типичные ошибки новичков

- ❌ Считать длину в словах и символах → ✅ считать токены.
- ❌ Ждать от модели точных фактов без источника → ✅ дать документ или инструмент.
- ❌ Высокая температура для извлечения данных → ✅ низкая.
- ❌ Забыть, что ответ тоже занимает окно → ✅ оставлять резерв на ответ.
- ❌ Думать, что модель «помнит» прошлые разговоры → ✅ она видит только текущий контекст.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Следующий модуль: [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md)
- Контекст на практике: 12 · Контекстная инженерия

## Источники

- [Tokenizer summary — Hugging Face](https://huggingface.co/docs/transformers/tokenizer_summary)
- [Neural Machine Translation of Rare Words with Subword Units (Sennrich et al., 2016)](https://arxiv.org/abs/1508.07909)
- [Attention Is All You Need (Vaswani et al., 2017)](https://arxiv.org/abs/1706.03762)
