---
title: "Квиз: 01 · Первый чат"
lang: ru
track: dotnet-ai
kind: module
doc: quiz
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Первый чат

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Второй вопрос «А когда?» получил ответ «О чём вы?». Почему?

- A) модель неисправна
- B) в запросе не было прошлых сообщений
- C) мала температура
- D) нужен стриминг

<details>
<summary>Ответ</summary>


**B.** Историю передаёт приложение. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 С какой ролью передают вопрос покупателя?

- A) `System`
- B) `User`
- C) `Assistant`
- D) `Tool`

<details>
<summary>Ответ</summary>


**B.** `System` дал бы ему вес правил разработчика. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что даёт стриминг?

- A) более точный ответ
- B) меньшую цену
- C) текст виден по мере появления
- D) память диалога

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что изменится при переходе с OpenAI на Ollama?

- A) все вызовы
- B) создание клиента
- C) роли сообщений
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Зачем в примерах подставной клиент?

<details>
<summary>Ответ</summary>


Бесплатно, без сети и с одинаковым ответом при каждом запуске. Тот же приём нужен в тестах. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 `FinishReason == Length`. Что случилось?

- A) ответ закончен
- B) ответ обрезан пределом токенов
- C) вопрос слишком длинный
- D) сработал фильтр

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что означает `Temperature = null`?

- A) ноль
- B) значение поставщика по умолчанию
- C) ошибку
- D) максимум

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Почему длинный диалог дорожает?

- A) модель устаёт
- B) вся история оплачивается в каждом запросе
- C) растёт температура
- D) из-за стриминга

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Покупатель закрыл окно во время ответа. Что сделать?

<details>
<summary>Ответ</summary>


Отменить запрос токеном: иначе ответ будет сгенерирован и оплачен. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `response.Text` пуст. Всегда ли это ошибка?

- A) да
- B) нет, в ответе может быть только вызов инструмента
- C) да, нужно повторить
- D) нет, текст всегда в `RawRepresentation`

<details>
<summary>Ответ</summary>


**B.** Смотреть `Contents` и `FinishReason`. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Свой слой добавляет запись в журнал, но для части запросов записей нет. Почему?

<details>
<summary>Ответ</summary>


Переопределён только `GetResponseAsync`, а часть кода использует стриминг. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как использовать настройку, которой нет в `ChatOptions`?

<details>
<summary>Ответ</summary>


`AdditionalProperties`, если клиент её понимает, или `RawRepresentationFactory` с исходным объектом поставщика. → [Экспертная теория](expert.ru.md)


</details>
