---
title: "Квиз: 03 · Модели и миграции"
lang: ru
track: django
kind: module
doc: quiz
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Квиз: 03 · Модели и миграции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает `makemigrations`?

- A) меняет таблицы в базе
- B) создаёт файлы с операциями по изменениям моделей
- C) удаляет данные
- D) запускает сервер

<details>
<summary>Ответ</summary>


**B.** Базу меняет `migrate`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Какой тип поля для цены?

- A) `FloatField`
- B) `DecimalField`
- C) `CharField`
- D) `IntegerField` с рублями и копейками через точку

<details>
<summary>Ответ</summary>


**B.** `float` теряет точность. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `on_delete=models.PROTECT` при удалении категории с товарами:

- A) удалит товары
- B) бросит `ProtectedError`
- C) запишет `NULL`
- D) ничего не сделает

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Изменили `product.price`. Когда значение попадёт в базу?

- A) сразу
- B) после `product.save()`
- C) после `migrate`
- D) при следующем чтении

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `Customer.objects.create(email="x")` для `EmailField`:

- A) `ValidationError`
- B) объект сохранится
- C) `IntegrityError`
- D) `TypeError`

<details>
<summary>Ответ</summary>


**B.** `save` не вызывает проверку полей. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что гарантирует уникальность при конкурентных запросах?

- A) проверка `if not exists()` перед созданием
- B) `full_clean()`
- C) ограничение уникальности в базе
- D) `choices`

<details>
<summary>Ответ</summary>


**C.** Остальное подвержено гонке. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как получить модель внутри `RunPython`?

- A) `from shop.models import Category`
- B) `apps.get_model("shop", "Category")`
- C) `Category = schema_editor.model`
- D) через `settings`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Два объекта одной строки: первый изменил `stock` и сохранил, второй изменил `name` и вызвал `save()`. Что с `stock`?

<details>
<summary>Ответ</summary>


Вернётся старое значение: `save()` без `update_fields` пишет все столбцы. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что не срабатывает при `QuerySet.update()`? (несколько ответов)

- A) переопределённый `save()`
- B) `post_save`
- C) `auto_now`
- D) ограничения базы

<details>
<summary>Ответ</summary>


**A, B, C.** Ограничения базы действуют всегда. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Таблицы какого наследования не создаётся для базового класса?

- A) абстрактного
- B) многотабличного
- C) прокси-модели у родителя
- D) любого

<details>
<summary>Ответ</summary>


**A.** Поля копируются в таблицы наследников. → [Экспертная теория](expert.ru.md)


</details>
