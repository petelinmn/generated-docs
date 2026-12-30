---
title: "Квиз: 02 · Представления, URL, шаблоны"
lang: ru
track: django
kind: module
doc: quiz
slug: 02-views-urls-templates
part: 1
tags: [django, views, routing, templates, class-based-views]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · Представления, URL, шаблоны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Маршрут `catalog/<int:pk>/`, запрос `/catalog/abc/`:

- A) 400
- B) 404
- C) 500
- D) представление получит `"abc"`

<details>
<summary>Ответ</summary>


**B.** Конвертер не совпал, значит маршрут не подходит. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `{% extends "base.html" %}`?

- A) вставляет файл в это место
- B) берёт каркас родителя и заменяет в нём блоки
- C) подключает фильтры
- D) копирует CSS

<details>
<summary>Ответ</summary>


**B.** Вставку фрагмента делает `include`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `{{ text }}`, где `text = "<b>x</b>"`, даст:

- A) жирную x
- B) экранированный текст `<b>x</b>` на странице
- C) ошибку
- D) пустую строку

<details>
<summary>Ответ</summary>


**B.** Автоэкранирование включено по умолчанию. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Отсутствующая переменная в шаблоне:

- A) `KeyError`
- B) пустая строка
- C) текст `None`
- D) 500

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Класс `View` с методом `get`; пришёл `DELETE`:

- A) 404
- B) 405 с заголовком `Allow`
- C) вызовется `get`
- D) 500

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Зачем после успешного `POST` отвечать перенаправлением?

- A) так быстрее
- B) чтобы обновление страницы не повторило запрос
- C) это требует CSRF
- D) иначе нельзя вернуть HTML

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Где должен лежать модуль своих фильтров?

- A) `приложение/filters.py`
- B) `приложение/templatetags/имя.py`
- C) `templates/tags.py`
- D) `settings.py`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Что выведет `resolve("/tea/new/").func.__name__`, если маршрут `tea/<slug:slug>/` стоит выше `tea/new/`?

<details>
<summary>Ответ</summary>


`by_slug` (имя общего представления): первое совпадение выигрывает. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Что верно об `as_view()`? (несколько ответов)

- A) создаёт новый экземпляр на каждый запрос
- B) атрибуты класса общие для запросов
- C) экземпляр один на приложение
- D) аргументы `as_view` становятся атрибутами экземпляра

<details>
<summary>Ответ</summary>


**A, B, D.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Шаблон `{{ cart.clear }}`, где `clear` — метод без аргументов без пометок:

- A) ничего не вызывается
- B) метод выполнится
- C) ошибка шаблона
- D) выведется `<bound method>`

<details>
<summary>Ответ</summary>


**B.** Защита — атрибут `alters_data = True`. → [Экспертная теория](expert.ru.md)


</details>
