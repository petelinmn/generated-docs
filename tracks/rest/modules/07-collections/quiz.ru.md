---
title: "Квиз: 07 · Коллекции"
lang: ru
track: rest
kind: module
doc: quiz
slug: 07-collections
part: 2
tags: [rest, pagination, filtering, sorting, cursor]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Коллекции

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит при вставке в начало между страницами по смещению?

- A) элемент повторится
- B) элемент пропадёт
- C) ошибка `409`
- D) ничего

<details><summary>Ответ</summary>

**A.** Все сдвигаются на одно место вперёд. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что содержит курсор учебного сервера?

- A) номер страницы
- B) ключ последнего элемента
- C) копию страницы
- D) токен пользователя

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как клиент получает адрес следующей страницы?

<details><summary>Ответ</summary>

Берёт `next` из тела или `Link`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что вернёт `?limit=1000` на учебном сервере?

- A) все товары
- B) 100 товаров
- C) `400`
- D) `500`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какой запрос соответствует курсору по `(price, id)`?

- A) `OFFSET 700`
- B) `WHERE (price, id) > (700, 1) ORDER BY price, id`
- C) `WHERE price > 700`
- D) `WHERE id > 1 ORDER BY price`

<details><summary>Ответ</summary>

**B.** C теряет другие товары по 700. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Зачем запрашивают `LIMIT 21` при странице 20?

<details><summary>Ответ</summary>

Чтобы узнать, есть ли следующая страница, без `COUNT`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верное про `total`

- [ ] A) всегда бесплатен
- [ ] B) требует отдельного подсчёта
- [ ] C) может быть приближённым
- [ ] D) обязателен по HTTP

<details><summary>Ответ</summary>

**B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```python
query = f"SELECT * FROM products ORDER BY {request_args['sort']}"
```

<details><summary>Ответ</summary>

Инъекция и открытая сортировка. Нужен словарь разрешённых значений. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Курсор от `sort=price` передан с `sort=-price`. Что ответит учебный сервер?

- A) `400`
- B) пустой список
- C) первую страницу
- D) `500`

<details><summary>Ответ</summary>

**B.** Курсор не хранит сортировку. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Защищает ли base64 содержимое курсора?

<details><summary>Ответ</summary>

Нет, это только кодирование; для защиты нужны подпись или шифрование. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как выбрать ключ для полного обхода изменяющейся коллекции?

<details><summary>Ключевые пункты ответа</summary>

- Ключ неизменяемый и уникальный.
- Время создания плюс `id`.
- Изменения после обхода получают отдельным механизмом.

</details>
