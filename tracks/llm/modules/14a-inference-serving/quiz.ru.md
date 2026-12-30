---
title: "Квиз: Инференс и сервинг моделей"
lang: ru
track: llm
kind: module
doc: quiz
slug: 14a-inference-serving
part: 3
tags: [llm, inference, serving, vllm, continuous-batching, kv-cache]
versions: "vLLM (документация stable, декабрь 2026), Python 3.12+"
status: draft
updated: 2026-12-29
---

# Квиз: Инференс и сервинг моделей

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает continuous batching?

- A) ждёт, пока наберётся батч
- B) меняет состав батча на каждом шаге
- C) склеивает промпты в один
- D) кэширует ответы

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое TTFT?

<details><summary>Ответ</summary>

Время до первого токена.

</details>

## 3. 🟢 Что выведет код из модуля для `lengths = [10] * 8`, батч 4?

<details><summary>Ответ</summary>

```text
static: 20 steps, slot usage 100%
continuous: 20 steps, slot usage 100%
```

</details>

## 4. 🟢 Когда свой сервинг невыгоден?

<details><summary>Ответ</summary>

При редких запросах: GPU оплачивается и простаивает.

</details>

## 5. 🟡 Сколько памяти займёт KV-кэш 32 запросов по 8192 токена при 128 КиБ на токен?

<details><summary>Ответ</summary>

32 ГиБ.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) `--max-model-len` влияет на то, сколько запросов помещается.
- [ ] B) Квантизация не может изменить ответы.
- [ ] C) Prefix caching помогает при общем системном промпте.
- [ ] D) Загрузка GPU — лучший сигнал для автомасштабирования.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Как провести нагрузочный тест?

<details><summary>Ключевые пункты ответа</summary>

- реальные длины;
- растущая частота;
- p95 TTFT и TPOT.

</details>

## 8. 🟡 Что делать при переполненной очереди?

<details><summary>Ответ</summary>

Отклонять (429) и масштабировать, а не накапливать бесконечно.

</details>

## 9. 🔴 Задержка внезапно выросла при той же частоте запросов, выросли длины. Что проверить?

<details><summary>Ключевые пункты ответа</summary>

- заполнение KV-кэша;
- число вытеснений;
- лимиты длины.

</details>

## 10. 🔴 Чем опасен общий кэш префиксов?

<details><summary>Ответ</summary>

Время ответа зависит от чужих запросов и может выдать их содержимое.
→ [Экспертная теория](expert.ru.md)

</details>
