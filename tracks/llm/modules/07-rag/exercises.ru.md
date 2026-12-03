---
title: "Упражнения: RAG"
lang: ru
track: llm
kind: module
doc: exercises
slug: 07-rag
part: 2
tags: [llm,rag,retrieval,chunking,reranking,citations,evals]
versions: "Python 3.12+ (checked on 3.15); stdlib only, toy lexical retrieval"
status: draft
updated: 2026-12-03
---

# Упражнения: RAG

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. 🟢 Промпт с источниками

**Задача:** напишите `build_prompt(question, sources)`, помещающую источники в теги с идентификаторами.

**Ожидаемый результат:** в тексте есть `[d1] ...` и `<sources>`.

<details><summary>Подсказка</summary>

Используйте `join`.

</details>

<details><summary>Решение</summary>

```python
def build_prompt(question, sources):
    body = "\n".join(f"[{i}] {t}" for i, t in sources.items())
    return f"<sources>\n{body}\n</sources>\nQuestion: {question}"

print(build_prompt("Why?", {"d1": "Because."}))
```

</details>

## 2. 🟢 Recall

**Задача:** реализуйте `recall_at_k(results, gold, k)`.

**Ожидаемый результат:** `0.5` для двух запросов, где верный документ в top-1 только у одного.

<details><summary>Подсказка</summary>

Считайте попадания и делите на число запросов.

</details>

<details><summary>Решение</summary>

```python
def recall_at_k(results, gold, k):
    return sum(g in r[:k] for r, g in zip(results, gold)) / len(gold)

print(recall_at_k([["a", "b"], ["c", "a"]], ["a", "a"], 1))   # 0.5
print(recall_at_k([["a", "b"], ["c", "a"]], ["a", "a"], 2))   # 1.0
```

</details>

## 3. 🟡 Отказ при пустом поиске

**Задача:** сделайте `answer(question, ids, model)`, не вызывающую модель, если `ids` пуст.

**Ожидаемый результат:** `I do not know` и модель не вызвана.

<details><summary>Подсказка</summary>

Проверьте `if not ids` до вызова.

</details>

<details><summary>Решение</summary>

```python
calls = []

def answer(question, ids, model):
    if not ids:
        return "I do not know"
    return model(question, ids)

def model(q, ids):
    calls.append(q)
    return "answer"

print(answer("q", [], model), calls)       # I do not know []
print(answer("q", ["d1"], model), calls)   # answer ['q']
```

</details>

## 4. 🔴 Дедупликация источников

**Задача:** уберите повторяющиеся чанки, сохранив порядок.

**Ожидаемый результат:** `['a', 'b', 'c']` для `['a', 'b', 'a', 'c', 'b']`.

<details><summary>Подсказка</summary>

Словари в Python сохраняют порядок вставки.

</details>

<details><summary>Решение</summary>

```python
def dedupe(items):
    return list(dict.fromkeys(items))

print(dedupe(["a", "b", "a", "c", "b"]))   # ['a', 'b', 'c']
```

</details>
