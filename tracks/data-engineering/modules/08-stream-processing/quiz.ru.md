---
title: "Квиз: Потоковая обработка"
lang: ru
track: data-engineering
kind: module
doc: quiz
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink и Spark Structured Streaming (по документации)"
status: draft
updated: 2026-12-30
---

# Квиз: Потоковая обработка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Зачем окна?

- A) для сжатия
- B) чтобы получать итоги по бесконечному потоку
- C) для шифрования
- D) для схем

<details><summary>Ответ</summary>

**B.**
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое время события?

<details><summary>Ответ</summary>

Когда факт произошёл.

</details>

## 3. 🟢 В какое окно размером 5 попадёт время 12?

<details><summary>Ответ</summary>

10–15.

</details>

## 4. 🟢 Что говорит водяной знак?

<details><summary>Ответ</summary>

Более ранних событий не ждём.

</details>

## 5. 🟡 Что даёт увеличение допустимого опоздания?

<details><summary>Ответ</summary>

Полнее, но позже и больше состояния.

</details>

## 6. 🟡 Почему при ожидании 0 окно 0–5 дало 15?

<details><summary>Ответ</summary>

Закрылось до прихода опоздавших.

</details>

## 7. 🟡 Какое окно для «визитов» пользователя?

<details><summary>Ответ</summary>

Session.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: часы телефона в будущем приняты как есть

<details><summary>Ответ</summary>

Водяной знак прыгнет, остальные станут опоздавшими.

</details>

## 9. 🔴 Как получить exactly-once в базе-приёмнике?

<details><summary>Ответ</summary>

Идемпотентный upsert или транзакция с позицией.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте живой счётчик продаж

<details><summary>Ключевые пункты ответа</summary>

- окна по времени события;
- водяной знак по измеренным задержкам;
- дедупликация;
- обновляемые результаты и ночная сверка.

</details>
