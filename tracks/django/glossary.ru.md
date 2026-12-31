---
title: "Словарь терминов: Django"
lang: ru
track: django
kind: track
doc: glossary
slug: django
tags: [django, glossary]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Django

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Приложение Django

<!-- match: приложение Django, приложения Django, приложении Django, `AppConfig` -->

Пакет Python с одной областью задач, подключённый через `INSTALLED_APPS`. [Подробнее](modules/01-project-and-apps/basics.ru.md)

## URLconf

<!-- match: URLconf, `urlpatterns` -->

Список соответствий «шаблон пути — представление», по которому Django выбирает обработчик. [Подробнее](modules/01-project-and-apps/basics.ru.md)

## Представление Django

<!-- match: `HttpResponse` -->

Функция или класс, получающий запрос и возвращающий ответ. [Подробнее](modules/01-project-and-apps/basics.ru.md)

## Конвертер пути

<!-- match: конвертер пути, конвертеры пути, конвертеров пути -->

Правило в маршруте (`<int:pk>`), которое проверяет часть пути и преобразует её в тип Python. [Подробнее](modules/02-views-urls-templates/basics.ru.md)

## Шаблон Django

<!-- match: `render`, `{% extends %}` -->

HTML с переменными и тегами, который рендерится с контекстом. [Подробнее](modules/02-views-urls-templates/basics.ru.md)

## Контекст шаблона

<!-- match: контекст шаблона, context processors -->

Словарь значений, доступных шаблону при рендеринге. [Подробнее](modules/02-views-urls-templates/basics.ru.md)

## Модель Django

<!-- match: модель Django, модели Django, моделей Django, `models.Model` -->

Класс, соответствующий таблице базы; объекты соответствуют строкам. [Подробнее](modules/03-models-and-migrations/basics.ru.md)

## Миграция Django

<!-- match: `makemigrations`, `migrate`, миграции данных -->

Файл с операциями изменения схемы или данных, применяемый по порядку зависимостей. [Подробнее](modules/03-models-and-migrations/basics.ru.md)

## on_delete

<!-- match: `on_delete` -->

Правило, что делать со ссылающимися строками при удалении объекта. [Подробнее](modules/03-models-and-migrations/advanced.ru.md)

## QuerySet

<!-- match: `QuerySet`, QuerySet -->

Ленивое описание запроса к модели Django. [Подробнее](modules/04-querysets/basics.ru.md)

## N+1

<!-- match: N+1 -->

Проблема: запрос за списком и ещё по запросу на каждый элемент. [Подробнее](modules/04-querysets/advanced.ru.md)

## ModelForm

<!-- match: `ModelForm`, ModelForm -->

Форма Django, поля которой построены по модели. [Подробнее](modules/05-forms-and-admin/basics.ru.md)

## Админка

<!-- match: админка, админки, админке, админку -->

Готовые страницы управления объектами моделей. [Подробнее](modules/05-forms-and-admin/basics.ru.md)

## Сессия Django

<!-- match: сессия, сессии, сессию, сессией -->

Данные о посетителе на сервере, связанные с ключом в cookie. [Подробнее](modules/06-auth-and-permissions/basics.ru.md)

## IDOR

<!-- match: IDOR -->

Доступ к чужому объекту подменой идентификатора из-за отсутствия проверки прав. [Подробнее](modules/06-auth-and-permissions/basics.ru.md)
