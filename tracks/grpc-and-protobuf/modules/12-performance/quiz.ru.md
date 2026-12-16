---
title: "Квиз: производительность"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 12-performance
part: 3
tags: [grpc, performance, compression, message-size, connection-pooling]
status: draft
updated: 2026-12-16
---

# Квиз: производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернул запрос на 5 МБ?

- A) `UNAVAILABLE`
- B) `RESOURCE_EXHAUSTED`
- C) `OK`
- D) `UNKNOWN`

<details><summary>Ответ</summary>

**B.** Лимит приёма.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как исправили в примере?

- A) Включили TLS
- B) Сменили `.proto`
- C) Подняли лимит клиента
- D) Подняли deadline

<details><summary>Ответ</summary>

**C.** Опция канала.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что сжалось лучше всего?

- A) Случайные байты
- B) Два байта
- C) Всё одинаково
- D) Повторяющийся текст

<details><summary>Ответ</summary>

**D.** 10003 → 73.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делать с каналом?

- A) Переиспользовать
- B) Открывать на вызов
- C) Закрывать по таймеру каждую секунду
- D) Копировать

<details><summary>Ответ</summary>

**A.** Соединение дорогое.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что стало с 4-байтовым сообщением после gzip?

- A) Стало 2
- B) Выросло до 24
- C) Стало 1
- D) Не изменилось

<details><summary>Ответ</summary>

**B.** Служебные байты формата.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Как передавать большой файл?

- A) В метаданных
- B) В пути метода
- C) Частями потоком
- D) Одним сообщением с огромным лимитом

<details><summary>Ответ</summary>

**C.** Память и отмена под контролем.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что делать при упоре в лимит потоков?

- A) Меньше deadline
- B) Убрать TLS
- C) Сменить язык
- D) Несколько соединений HTTP/2

<details><summary>Ответ</summary>

**D.** `EnableMultipleHttp2Connections`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что смотреть при нагрузке?

- A) Перцентили задержки
- B) Только среднее
- C) Число строк кода
- D) Размер репозитория

<details><summary>Ответ</summary>

**A.** Хвосты важны.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что тормозит все потоки при потере пакета?

- A) deadline
- B) TCP
- C) protobuf
- D) HPACK

<details><summary>Ответ</summary>

**B.** Общее соединение.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Где лимит по умолчанию на отправку в .NET?

- A) 4 МБ
- B) 64 КБ
- C) Не задан
- D) 4 КБ

<details><summary>Ответ</summary>

**C.** Ограничен приём.
→ [Экспертная](expert.ru.md)

</details>
