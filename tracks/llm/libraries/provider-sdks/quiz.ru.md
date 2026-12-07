---
title: "Квиз: SDK провайдеров"
lang: ru
track: llm
kind: library
doc: quiz
slug: provider-sdks
part: 1
tags: [llm-api, sdk, anthropic, openai, retries]
versions: "anthropic 2.17.0, openai 3.63.0, Python 3.12+"
status: draft
updated: 2026-12-07
---

# Квиз: SDK провайдеров

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Откуда SDK берёт ключ по умолчанию?

- A) Из браузера
- B) Из переменной окружения
- C) Из `config.py`
- D) Из git config

<details><summary>Ответ</summary>

**B.** Ключ не должен попадать в код.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Обязателен ли `max_tokens` в Anthropic Messages?

- A) Только при стриминге
- B) Только для инструментов
- C) Да
- D) Нет

<details><summary>Ответ</summary>

**C.** Без него запрос неверен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Где текст в ответе OpenAI Responses (удобное свойство)?

- A) `content[0]`
- B) `completion`
- C) `answer`
- D) `output_text`

<details><summary>Ответ</summary>

**D.** Это свойство SDK.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое `base_url`?

- A) Адрес API: можно указать шлюз или локальный сервер
- B) Адрес документации
- C) Прокси для pip
- D) Путь к модели

<details><summary>Ответ</summary>

**A.** Так используют совместимые серверы.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Сервер вернул 429, `max_retries` по умолчанию. Что сделает SDK?

- A) Сменит модель
- B) Повторит до двух раз
- C) Сразу бросит исключение
- D) Будет повторять бесконечно

<details><summary>Ответ</summary>

**B.** По умолчанию 2 повтора.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 А если 400?

- A) Исправит запрос
- B) Вернёт пустой ответ
- C) Исключение без повторов
- D) Два повтора

<details><summary>Ответ</summary>

**C.** Повтор не поможет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что должна выравнивать прослойка?

- A) Все параметры всех провайдеров
- B) Цены
- C) Поведение моделей
- D) То, что использует приложение

<details><summary>Ответ</summary>

**D.** Поведение выровнять нельзя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем семафор при `gather`?

- A) Ограничить число одновременных запросов
- B) Ускорить ответы
- C) Сохранить порядок
- D) Повторить ошибки

<details><summary>Ответ</summary>

**A.** Порядок `gather` сохраняет и так.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Ваш цикл делает 3 попытки, SDK — 2 повтора. Максимум запросов?

- A) 6
- B) 9
- C) 5
- D) 3

<details><summary>Ответ</summary>

**B.** Три попытки по три запроса.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно перед сменой провайдера в production?

- A) Увеличить тайм-аут
- B) Отключить повторы
- C) Прогнать evals на своих задачах
- D) Только поменять `base_url`

<details><summary>Ответ</summary>

**C.** Поведение отличается.
→ [Экспертная теория](expert.ru.md)

</details>
