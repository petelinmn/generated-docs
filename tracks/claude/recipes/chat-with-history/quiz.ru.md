---
title: "Квиз: Чат с Claude"
lang: ru
track: claude
kind: recipe
doc: quiz
slug: chat-with-history
part: 1
tags: [claude-api, messages-api, conversation-history, streaming, context-window]
versions: "anthropic Python SDK, claude-sonnet-5-5"
status: draft
updated: 2026-12-07
---

# Квиз: Чат с Claude

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что послать во втором ходе?

- A) Только прошлый ответ
- B) Всю историю и новый вопрос
- C) Только новый вопрос
- D) ID сессии

<details><summary>Ответ</summary>

**B.** API без состояния.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где в ответе находится текст?

- A) В `choices[0]`
- B) В `completion`
- C) В блоках `content` типа `text`
- D) В поле `text` сообщения

<details><summary>Ответ</summary>

**C.** `content` — список блоков.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как задать роль ассистента-инструкции?

- A) Сообщением `role: admin`
- B) Заголовком HTTP
- C) Именем модели
- D) Параметром `system`

<details><summary>Ответ</summary>

**D.** `system` — отдельно от `messages`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем стриминг?

- A) Показывать ответ по мере генерации
- B) Дешевле токены
- C) Больше контекст
- D) Хранить историю

<details><summary>Ответ</summary>

**A.** Стоимость та же.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `stop_reason == "max_tokens"` означает:

- A) Всё в порядке
- B) Ответ неполный
- C) Переполнен контекст
- D) Ошибка ключа

<details><summary>Ответ</summary>

**B.** Окно — это `model_context_window_exceeded`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Запрос упал после добавления вопроса в историю. Что важно?

- A) Сменить модель
- B) Увеличить `max_tokens`
- C) Не оставить в истории вопрос без ответа по ошибке
- D) Очистить всю историю

<details><summary>Ответ</summary>

**C.** Откатите или повторите.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Когда срабатывает prompt cache?

- A) Всегда
- B) Только при стриминге
- C) Если вопрос повторился в любом месте
- D) Префикс запроса не изменился и срок не истёк

<details><summary>Ответ</summary>

**D.** Сравнивается начало запроса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что считает `count_tokens`?

- A) Входные токены будущего запроса
- B) Выходные
- C) Остаток лимита
- D) Цену

<details><summary>Ответ</summary>

**A.** Ответ ещё не сгенерирован.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 В истории есть `tool_use`. Что нельзя при обрезке?

- A) Считать токены
- B) Удалить его без соответствующего `tool_result` и наоборот
- C) Удалить обе части
- D) Удалить самые старые

<details><summary>Ответ</summary>

**B.** API отклонит несогласованную пару.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Стрим оборвался на середине. Что корректно?

- A) Удалить всю историю
- B) Увеличить бюджет
- C) Не считать частичный текст законченным ответом
- D) Добавить как есть и продолжать

<details><summary>Ответ</summary>

**C.** Повторите ход.
→ [Экспертная теория](expert.ru.md)

</details>
