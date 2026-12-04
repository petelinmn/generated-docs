---
title: "Квиз: Tenacity"
lang: ru
track: python
kind: library
doc: quiz
slug: tenacity
part: 2
tags: [tenacity,retry,backoff,resilience]
versions: "tenacity 9.2.1, Python 3.15"
status: draft
updated: 2026-12-04
---

# Квиз: Tenacity

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `@retry` без аргументов?

- A) Повторяет только `OSError`
- B) Повторяет при любой ошибке бесконечно и без пауз
- C) Повторяет три раза
- D) Ничего

<details><summary>Ответ</summary>

**B.** Нужно задавать `stop`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выбросит функция после последней неудачной попытки?

- A) `TimeoutError`
- B) Ничего
- C) `RetryError`
- D) Исходное исключение

<details><summary>Ответ</summary>

**C.** Исходное — с `reraise=True`.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как повторять только `ConnectionError`?

- A) `stop=ConnectionError`
- B) `wait=ConnectionError`
- C) Нельзя
- D) `retry=retry_if_exception_type(ConnectionError)`

<details><summary>Ответ</summary>

**D.** Остальные ошибки пробрасываются.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько вызовов при `stop_after_attempt(3)` и постоянной ошибке?

- A) 3
- B) 4
- C) 2
- D) Бесконечно

<details><summary>Ответ</summary>

**A.** Считаются все попытки, включая первую.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Зачем джиттер?

- A) Для async
- B) Чтобы клиенты не повторяли запросы одновременно
- C) Для ускорения
- D) Для логов

<details><summary>Ответ</summary>

**B.** Иначе возможен шквал повторов.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Как подменить паузу в тесте?

- A) Невозможно
- B) `stop_never`
- C) `sleep=` с поддельной функцией или `wait_none()`
- D) Только `time.sleep = None`

<details><summary>Ответ</summary>

**C.** Паузы можно записать в список.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что означает `stop_after_attempt(3) | stop_after_delay(10)`?

- A) Остановиться при обоих
- B) Ошибка
- C) Сумма попыток
- D) Остановиться при любом из условий

<details><summary>Ответ</summary>

**D.** Для «при обоих» — `stop_all`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что даёт `retry_error_callback`?

- A) Значение вместо `RetryError`
- B) Пауза
- C) Лог
- D) Тайм-аут

<details><summary>Ответ</summary>

**A.** Например, запасной результат.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему повтор платежа опасен?

- A) Из-за джиттера
- B) Ответ мог потеряться, и платёж пройдёт дважды
- C) Tenacity не умеет
- D) Из-за GIL

<details><summary>Ответ</summary>

**B.** Нужны ключи идемпотентности.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что проверяется первым после неудачной попытки?

- A) `stop`, затем `retry`
- B) Только `stop`
- C) `retry`, затем `stop`, затем `wait`
- D) `wait`, затем `stop`

<details><summary>Ответ</summary>

**C.** Порядок — в разделе об устройстве.
→ [Экспертная теория](expert.ru.md)

</details>
