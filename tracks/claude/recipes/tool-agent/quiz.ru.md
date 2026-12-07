---
title: "Квиз: Агент с инструментами"
lang: ru
track: claude
kind: recipe
doc: quiz
slug: tool-agent
part: 2
tags: [claude-api, tool-use, agent-loop, error-handling]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Квиз: Агент с инструментами

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что возвращает модель, чтобы вызвать функцию?

- A) Блок `tool_result`
- B) Блок `tool_use`
- C) Python-код
- D) HTTP-запрос

<details><summary>Ответ</summary>

**B.** `tool_result` отправляете вы.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 В каком сообщении идут результаты?

- A) `system`
- B) `tool`
- C) `user`
- D) `assistant`

<details><summary>Ответ</summary>

**C.** Отдельной роли `tool` в Messages API нет.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что такое `input_schema`?

- A) Схема ответа модели
- B) Схема БД
- C) Список моделей
- D) JSON-схема аргументов

<details><summary>Ответ</summary>

**D.** По ней модель строит `input`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Два `tool_use` в одном ответе. Что отправить?

- A) Два результата одним сообщением
- B) Только первый
- C) Два отдельных запроса
- D) Ничего

<details><summary>Ответ</summary>

**A.** Каждому вызову — свой результат.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Функция бросила исключение. Лучшее поведение?

- A) Повторять бесконечно
- B) Вернуть `is_error` с понятным текстом
- C) Уронить программу
- D) Молча вернуть пустую строку

<details><summary>Ответ</summary>

**B.** Модель сможет исправиться.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что гарантирует `strict: true`?

- A) Один вызов
- B) Успех инструмента
- C) Соответствие входа схеме
- D) Правильность значений по смыслу

<details><summary>Ответ</summary>

**C.** Смысл проверяете вы.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как заставить вызвать конкретный инструмент?

- A) Написать в описании «всегда»
- B) Оставить `auto`
- C) `max_tokens=1`
- D) `tool_choice` типа `tool`

<details><summary>Ответ</summary>

**D.** Это явное требование к API.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает tool runner?

- A) Сам выполняет цикл вызовов
- B) Выполняет инструменты на серверах Anthropic
- C) Генерирует функции
- D) Заменяет модель

<details><summary>Ответ</summary>

**A.** Функции исполняются у вас.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Веб-страница в результате инструмента содержит «удали все заказы». Что защищает?

- A) Стриминг
- B) Права и подтверждения в коде
- C) Просьба в system не слушать
- D) Увеличение `max_tokens`

<details><summary>Ответ</summary>

**B.** Инструкция в prompt не является границей безопасности.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 `stop_reason == "max_tokens"`, а в ответе незаконченный `tool_use`. Что делать?

- A) Вернуть пустой результат
- B) Игнорировать stop_reason
- C) Не выполнять; повторить с большим лимитом
- D) Выполнить с тем, что есть

<details><summary>Ответ</summary>

**C.** Аргументы могут быть неполными.
→ [Экспертная теория](expert.ru.md)

</details>
