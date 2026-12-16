---
title: "Квиз: альтернативы"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 15-alternatives
part: 3
tags: [protobuf, avro, thrift, flatbuffers, connect, serialization]
status: draft
updated: 2026-12-16
---

# Квиз: альтернативы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что оказалось самым большим?

- A) Avro
- B) MessagePack
- C) JSON
- D) Protobuf

<details><summary>Ответ</summary>

**C.** 56001 байт.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что повторяет имена полей в каждой записи?

- A) Protobuf
- B) Avro
- C) FlatBuffers
- D) JSON и MessagePack

<details><summary>Ответ</summary>

**D.** Формат самоописываемый.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что нужно, чтобы прочитать Avro без файла?

- A) Схема писателя
- B) Номера полей
- C) JSON
- D) Пароль

<details><summary>Ответ</summary>

**A.** В данных только значения.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что использует Connect?

- A) Avro
- B) Те же `.proto`
- C) XML Schema
- D) Только JSON без схемы

<details><summary>Ответ</summary>

**B.** Совместим с gRPC.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что даёт zero-copy формат?

- A) Шифрование
- B) Отсутствие схемы
- C) Чтение без разбора
- D) Меньший размер всегда

<details><summary>Ответ</summary>

**C.** Доступ по смещениям.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему Avro-файл чуть больше значений?

- A) Числа строками
- B) Имена в каждой записи
- C) Паддинг
- D) В нём схема и служебные блоки

<details><summary>Ответ</summary>

**D.** 20256 против 20000.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где типичен реестр схем?

- A) Kafka
- B) DNS
- C) TLS
- D) HTTP/2

<details><summary>Ответ</summary>

**A.** Писатели и читатели разделены.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что взять для публичного API?

- A) Thrift
- B) REST + JSON
- C) FlatBuffers
- D) Avro

<details><summary>Ответ</summary>

**B.** Простые клиенты.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Как Avro сопоставляет схемы?

- A) По порядку в файле только
- B) Никак
- C) По именам с значениями по умолчанию
- D) По номерам

<details><summary>Ответ</summary>

**C.** Schema resolution.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что нельзя вывести из таблицы размеров?

- A) Что меньше на этих данных
- B) Что пишет имена
- C) Что хранит схему
- D) Что быстрее

<details><summary>Ответ</summary>

**D.** Скорость не измерялась.
→ [Экспертная](expert.ru.md)

</details>
