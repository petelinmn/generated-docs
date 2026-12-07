---
title: "Квиз: Ollama"
lang: ru
track: llm
kind: library
doc: quiz
slug: ollama
part: 2
tags: [ollama, local-models, quantization, llm-api]
versions: "Ollama (REST API), ollama Python 0.6.5"
status: draft
updated: 2026-12-07
---

# Квиз: Ollama

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `ollama pull`?

- A) Публикует модель
- B) Скачивает модель
- C) Запускает чат
- D) Обновляет Ollama

<details><summary>Ответ</summary>

**B.** Запуск — `run`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Порт API по умолчанию?

- A) 5432
- B) 3000
- C) 11434
- D) 8000

<details><summary>Ответ</summary>

**C.** `localhost:11434`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Главный плюс локального запуска?

- A) Всегда выше качество
- B) Не нужна память
- C) Бесконечный контекст
- D) Данные не покидают машину

<details><summary>Ответ</summary>

**D.** Качество обычно ниже топовых облачных.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что даёт квантизация?

- A) Меньше памяти ценой точности
- B) Больше точности
- C) Новые знания
- D) Шифрование

<details><summary>Ответ</summary>

**A.** Веса хранятся с меньшей разрядностью.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Модель «забывает» начало длинного документа без ошибки. Причина?

- A) Не тот порт
- B) Ввод длиннее `num_ctx`
- C) Высокая температура
- D) Мало `keep_alive`

<details><summary>Ответ</summary>

**B.** Лишнее отбрасывается.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как держать модель загруженной между запросами?

- A) `seed`
- B) `stream`
- C) `keep_alive`
- D) `num_predict`

<details><summary>Ответ</summary>

**C.** Или переменная `OLLAMA_KEEP_ALIVE`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 С какой ролью возвращают результат инструмента?

- A) `system`
- B) `assistant`
- C) `function_result`
- D) `tool`

<details><summary>Ответ</summary>

**D.** После сообщения ассистента с вызовом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Генерация вдруг стала в разы медленнее с большой моделью. Что проверить?

- A) Не ушла ли часть слоёв на CPU
- B) Температуру
- C) Seed
- D) Имя клиента

<details><summary>Ответ</summary>

**A.** Смотрите `ollama ps`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Какой запрос по умолчанию стримит — REST или Python-клиент?

- A) Никто
- B) REST API; клиент по умолчанию нет
- C) Клиент; REST нет
- D) Оба

<details><summary>Ответ</summary>

**B.** Клиент шлёт `stream: false`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Нужны сотни одновременных пользователей. Что разумнее?

- A) Увеличить `num_ctx`
- B) Отключить стриминг
- C) Сервер инференса с батчингом, например vLLM
- D) Ollama на ноутбуке

<details><summary>Ответ</summary>

**C.** Ollama ориентирован на локальную работу.
→ [Экспертная теория](expert.ru.md)

</details>
