---
title: "Квиз: 04 · QuerySet и запросы"
lang: ru
track: django
kind: module
doc: quiz
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 04 · QuerySet и запросы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Сколько запросов выполнит `qs = Product.objects.filter(stock=0)`?

<details>
<summary>Ответ</summary>


Ни одного: `QuerySet` ленив. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Как записать «цена меньше 500»?

- A) `price<500`
- B) `price__lt=500`
- C) `price_lt=500`
- D) `lt(price, 500)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `get` нашёл две строки:

<details>
<summary>Ответ</summary>


`MultipleObjectsReturned`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как выразить «или»?

<details>
<summary>Ответ</summary>


`Q(a) | Q(b)`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что выбрать для `product.category` в цикле?

- A) `prefetch_related`
- B) `select_related`
- C) `only`
- D) `distinct`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Вызывает ли `bulk_create` метод `save()`?

<details>
<summary>Ответ</summary>


Нет. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что произойдёт с изменениями внутри `atomic` при исключении?

<details>
<summary>Ответ</summary>


Откатятся. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `if queryset:` у невычисленного набора:

<details>
<summary>Ответ</summary>


Загружает все подходящие строки. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 `filter(products__price__lt=500, products__stock=0)` и два отдельных `filter`:

<details>
<summary>Ответ</summary>


В первом случае оба условия для одного товара, во втором — можно для разных. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Почему категория повторяется в результате?

<details>
<summary>Ответ</summary>


Соединение по обратной связи даёт строку на каждое совпадение. → [Экспертная теория](expert.ru.md)


</details>
