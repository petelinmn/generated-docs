---
title: "Квиз: 03 · Ресурсы и URI"
lang: ru
track: rest
kind: module
doc: quiz
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 03 · Ресурсы и URI

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как назвать адрес списка товаров?

- A) `/getProducts`
- B) `/products`
- C) `/product_list.json`
- D) `/api?action=list`

<details><summary>Ответ</summary>

**B.** Действие уже задано методом `GET`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где место фильтру по категории?

- A) в пути
- B) в строке запроса
- C) в заголовке `Allow`
- D) во фрагменте

<details><summary>Ответ</summary>

**B.** Фрагмент серверу не отправляется, `Allow` перечисляет методы. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 У отмены есть причина и сумма возврата. Что выбрать?

- A) `DELETE /orders/17`
- B) `POST /orders/17/cancellation`
- C) `GET /orders/17/cancel`
- D) `PUT /cancel`

<details><summary>Ответ</summary>

**B.** Отмена — ресурс с данными. `DELETE` уничтожил бы заказ, `GET` не должен менять состояние. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что вернёт учебный сервер?

```bash
curl http://127.0.0.1:8765/customers/9/orders
```

<details><summary>Ответ</summary>

```text
[{"id": 18, "customer": 9, "status": "paid"}]
```

Коллекция содержит только заказы покупателя 9. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Адрес связи «избранное» известен клиенту. Чем добавить?

- A) `PUT`
- B) `GET`
- C) `OPTIONS`
- D) `HEAD`

<details><summary>Ответ</summary>

**A.** Повтор безопасен; остальные методы не изменяют состояние по смыслу. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верные утверждения об идентификаторах

- [ ] A) случайный UUID заменяет проверку прав
- [ ] B) последовательные номера раскрывают объёмы
- [ ] C) slug может измениться вместе с названием
- [ ] D) клиент вправе вычислить следующий идентификатор

<details><summary>Ответ</summary>

**B, C.** Права проверяются всегда, идентификаторы непрозрачны. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Slug товара переименован. Что отвечать по старому адресу?

- A) `404`
- B) `308` на новый адрес
- C) `200` с пустым телом
- D) `500`

<details><summary>Ответ</summary>

**B.** Сохранённые клиентами адреса продолжат работать. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему ответ /me нельзя класть в общий кэш?

<details><summary>Ответ</summary>

Адрес один, а содержимое зависит от пользователя: чужой получит ваши данные. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что получит сервер для этого адреса?

```text
https://shop.example/products/1#reviews
```

- A) `/products/1#reviews`
- B) `/products/1`
- C) `/products`
- D) `reviews`

<details><summary>Ответ</summary>

**B.** Фрагмент остаётся у клиента. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Найдите ошибку

```python
segments = unquote(path).split("/")
```

<details><summary>Ответ</summary>

Декодирование до разделения превращает `%2F` в разделитель. Нужно `[unquote(p) for p in path.split("/")]`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: когда оправдан глагол в адресе?

<details><summary>Ключевые пункты ответа</summary>

- Операция не имеет собственных данных и состояния.
- Выдуманный ресурс запутал бы сильнее.
- Метод — `POST`, исключение задокументировано.

</details>
