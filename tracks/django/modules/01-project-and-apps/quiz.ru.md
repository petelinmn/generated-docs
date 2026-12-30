---
title: "Квиз: 01 · Проект и приложения"
lang: ru
track: django
kind: module
doc: quiz
slug: 01-project-and-apps
part: 1
tags: [django, project-structure, settings, wsgi, management-commands]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · Проект и приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что такое приложение Django?

- A) весь сайт целиком
- B) пакет Python с одной областью задач
- C) процесс веб-сервера
- D) файл настроек

<details>
<summary>Ответ</summary>


**B.** Сайт целиком — это проект. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где задаётся корневой URLconf?

- A) `manage.py`
- B) `ROOT_URLCONF` в настройках
- C) `apps.py`
- D) `INSTALLED_APPS`

<details>
<summary>Ответ</summary>


**B.** Настройка называет модуль со списком `urlpatterns`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Корневой маршрут `path("shop/", include("catalog.urls"))`, в приложении `path("new/", ...)`. Какой адрес совпадёт?

- A) `/new/`
- B) `/catalog/new/`
- C) `/shop/new/`
- D) `/shop/catalog/new/`

<details>
<summary>Ответ</summary>


**C.** Префикс из `include` отрезается, остаток сравнивается с маршрутами приложения. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Что обязательно в отдельном скрипте, который работает с Django?

- A) `runserver`
- B) `django.setup()` после указания настроек
- C) `migrate`
- D) `collectstatic`

<details>
<summary>Ответ</summary>


**B.** Без этого реестр приложений пуст. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 `os.environ["DEBUG"] = "False"`, а в настройках `DEBUG = bool(os.environ["DEBUG"])`. Что получится?

- A) `False`
- B) `True`
- C) `None`
- D) ошибка

<details>
<summary>Ответ</summary>


**B.** Непустая строка истинна. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что верно о `ready()`? (несколько ответов)

- A) вызывается после загрузки всех моделей
- B) вызывается на каждый запрос
- C) подходит для подключения сигналов
- D) подходит для заполнения таблиц данными

<details>
<summary>Ответ</summary>


**A, C.** Метод выполняется при запуске, в том числе во время `migrate`, поэтому запросы к базе в нём опасны. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как построить адрес маршрута `detail` приложения с пространством имён `catalog`?

- A) `reverse("detail.catalog")`
- B) `reverse("catalog:detail", args=[7])`
- C) `resolve("catalog:detail")`
- D) `"/catalog/" + "detail"`

<details>
<summary>Ответ</summary>


**B.** `resolve` работает в обратную сторону — от пути. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Где должен лежать файл своей команды `pricelist`?

- A) `shop/commands/pricelist.py`
- B) `shop/management/commands/pricelist.py`
- C) `manage/pricelist.py`
- D) `shop/pricelist.py`

<details>
<summary>Ответ</summary>


**B.** Приложение при этом должно быть в `INSTALLED_APPS`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Что выведет код?

```python
from django.conf import settings
from django.test.utils import override_settings

settings.configure(LIMIT=10)
LIMIT = settings.LIMIT
with override_settings(LIMIT=1):
    print(LIMIT, settings.LIMIT)
```

<details>
<summary>Ответ</summary>


`10 1`. Переменная модуля получила значение при импорте. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 В каком порядке Django загружает проект?

- A) модели → настройки → `ready()`
- B) настройки → `AppConfig` → модели → `ready()`
- C) `ready()` → настройки → модели
- D) настройки → `ready()` → модели

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
