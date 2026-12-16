---
title: "Квиз: Проектирование API"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 14-api-design
part: 3
tags: [api-design, pagination, field-mask, long-running-operations, versioning]
status: draft
updated: 2026-12-16
---

# Квиз: Проектирование API

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что означает пустой `next_page_token`?

- A) Ошибка
- B) Начать сначала
- C) Пустая база
- D) Страниц больше нет

<details><summary>Ответ</summary>

**D.** Признак конца.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Зачем `update_mask`?

- A) Указать изменяемые поля
- B) Шифровать
- C) Сжимать
- D) Нумеровать

<details><summary>Ответ</summary>

**A.** Частичное обновление.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где версия API?

- A) В порту
- B) В пакете
- C) В названии поля
- D) В deadline

<details><summary>Ответ</summary>

**B.** `library.v1`.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Кто ограничивает размер страницы?

- A) HTTP/2
- B) protoc
- C) Сервер
- D) Только клиент

<details><summary>Ответ</summary>

**C.** `MAX_PAGE`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что случилось при `CopyFrom` без маски?

- A) Ничего
- B) Ошибка
- C) Изменился id
- D) Потеряны автор и год

<details><summary>Ответ</summary>

**D.** Замена целиком.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему у метода свой тип запроса?

- A) Можно добавить параметры
- B) Быстрее сериализация
- C) Требует HTTP/2
- D) Меньше байт

<details><summary>Ответ</summary>

**A.** Эволюция.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем токен по ключу лучше смещения?

- A) Не нужен индекс
- B) Не пропускает строки при вставках
- C) Короче всегда
- D) Виден пользователю

<details><summary>Ответ</summary>

**B.** Устойчивая позиция.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что для работы на 10 минут?

- A) Повторы
- B) Больший лимит сообщения
- C) Долгая операция
- D) Deadline 10 минут

<details><summary>Ответ</summary>

**C.** Результат не теряется при обрыве.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Как сделать `Create` повторяемым?

- A) Отключить повторы
- B) Добавить `Empty`
- C) Увеличить deadline
- D) `request_id`

<details><summary>Ответ</summary>

**D.** Дубликат распознаётся.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему добавить пагинацию позже — ломающее изменение?

- A) Старые клиенты получат только первую страницу
- B) Изменятся номера полей
- C) Перестанет работать HTTP/2
- D) Нужен новый язык

<details><summary>Ответ</summary>

**A.** Меняется смысл ответа.
→ [Экспертная](expert.ru.md)

</details>
