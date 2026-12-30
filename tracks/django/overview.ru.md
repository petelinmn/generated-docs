---
title: "Django"
lang: ru
track: django
kind: track
doc: overview
slug: django
tags: [django, python, web, orm]
versions: "Django 6.1, Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-30
---

# Django

🌐 **Русский** · [English](overview.en.md)

## Коротко

Django — веб-фреймворк на [Python](../python/overview.ru.md) с готовым набором: ORM, миграции, маршрутизация, шаблоны, формы, аутентификация и админка. Он подходит, когда нужно быстро сделать сайт или внутреннюю систему поверх реляционной базы. Django REST framework добавляет к нему API.

**Пререквизиты:** Python: модули 01–08; основы [SQL](../sql/overview.ru.md) и HTTP.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — интернет-магазин «Лавка чая»: каталог, корзина, заказы.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Python | 3.12+, uv |
| Фреймворк | Django 6.1 |
| База | SQLite для опытов; PostgreSQL в Docker |
| Тесты | `django.test`, pytest-django |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Проект и приложения](modules/01-project-and-apps/overview.ru.md) — `startproject`, `manage.py`, настройки, путь запроса
- [02 · Представления, URL, шаблоны](modules/02-views-urls-templates/overview.ru.md) — функции и классы представлений, маршруты, наследование шаблонов
- [03 · Модели и миграции](modules/03-models-and-migrations/overview.ru.md) — поля, связи, `makemigrations`, `migrate`
- [04 · QuerySet и запросы](modules/04-querysets/overview.ru.md) — ленивость, фильтры, `F` и `Q`, агрегаты
- [05 · Формы и админка](modules/05-forms-and-admin/overview.ru.md) — валидация, `ModelForm`, настройка админки

### Часть 2. Продвинутые темы

- [06 · Аутентификация и права](modules/06-auth-and-permissions/overview.ru.md) — пользователи, сессии, группы, своя модель пользователя
- [07 · Django REST framework](modules/07-rest-framework/overview.ru.md) — сериализаторы, viewsets, права, пагинация
- [08 · Тестирование](modules/08-testing/overview.ru.md) — `TestCase`, клиент, фабрики данных, pytest-django
- [09 · Middleware, сигналы, кэш](modules/09-middleware-signals-cache/overview.ru.md) — конвейер запроса, сигналы, уровни кэширования
- [10 · Безопасность](modules/10-security/overview.ru.md) — CSRF, XSS, инъекции, CSP, настройки для production

### Часть 3. Темы для опытных

- [11 · Производительность ORM](modules/11-orm-performance/overview.ru.md) — N+1, `select_related`, `prefetch_related`, индексы, транзакции
- [12 · Асинхронность и фоновые задачи](modules/12-async-and-tasks/overview.ru.md) — ASGI, асинхронные представления, очереди задач
- [13 · Развёртывание](modules/13-deployment/overview.ru.md) — WSGI и ASGI серверы, статика, Docker, миграции без простоя

## Связанные треки

- [Python](../python/overview.ru.md)
- [FastAPI](../fastapi/overview.ru.md)
- [SQL](../sql/overview.ru.md)
- [PostgreSQL](../postgresql/overview.ru.md)

## Источники

- [Django documentation](https://docs.djangoproject.com/en/6.1/)
- [Django REST framework](https://www.django-rest-framework.org/)
