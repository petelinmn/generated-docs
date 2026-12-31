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

## Сериализатор

<!-- match: сериализатор, сериализатора, сериализаторе, сериализаторы, сериализатором -->

Класс DRF: превращает объекты в JSON и проверяет входные данные. [Подробнее](modules/07-rest-framework/basics.ru.md)

## Viewset

<!-- match: viewset, `ModelViewSet` -->

Класс DRF, объединяющий операции над одним ресурсом. [Подробнее](modules/07-rest-framework/basics.ru.md)

## Маршрутизатор DRF

<!-- match: `DefaultRouter` -->

Строит адреса операций по зарегистрированным viewset. [Подробнее](modules/07-rest-framework/basics.ru.md)

## Тестовый клиент

<!-- match: `Client`, `self.client`, тестовый клиент -->

Отправляет запросы приложению Django без сервера и сети. [Подробнее](modules/08-testing/basics.ru.md)

## Фабрика данных

<!-- match: фабрика, фабрики, фабрике, `DjangoModelFactory` -->

Создаёт объект для теста с разумными значениями по умолчанию. [Подробнее](modules/08-testing/advanced.ru.md)

## setUpTestData

<!-- match: `setUpTestData` -->

Подготовка данных один раз на класс тестов. [Подробнее](modules/08-testing/basics.ru.md)

## Middleware Django

<!-- match: `MIDDLEWARE`, `get_response` -->

Обёртка вокруг обработки каждого запроса: меняет запрос, ответ или отвечает сама. [Подробнее](modules/09-middleware-signals-cache/basics.ru.md)

## Сигнал

<!-- match: `post_save`, `pre_save`, `post_delete` -->

Оповещение о событии модели. Не приходит при `update` и `bulk_create`. [Подробнее](modules/09-middleware-signals-cache/advanced.ru.md)

## on_commit

<!-- match: `on_commit` -->

Выполняет функцию после успешной фиксации транзакции. [Подробнее](modules/09-middleware-signals-cache/advanced.ru.md)

## CSRF-токен

<!-- match: CSRF-токен, CSRF-токена, `csrf_token`, `csrfmiddlewaretoken` -->

Секрет формы: доказывает, что запрос отправлен со страницы вашего сайта. [Подробнее](modules/10-security/basics.ru.md)

## XSS

<!-- match: =XSS -->

Чужой сценарий на вашей странице, действующий от имени посетителя. [Подробнее](modules/10-security/basics.ru.md)

## CSP

<!-- match: =CSP, `SECURE_CSP` -->

Заголовок со списком источников, из которых браузеру разрешено брать сценарии и другие ресурсы. [Подробнее](modules/10-security/advanced.ru.md)

## Режим загрузки

<!-- match: `fetch_mode`, `FETCH_PEERS`, `FETCH_RAISE` -->

Что делать при обращении к незагруженному полю: запросить для одного объекта, для всей выборки или запретить (Django 6.1). [Подробнее](modules/11-orm-performance/basics.ru.md)

## Частичный индекс

<!-- match: частичный индекс, частичного индекса -->

Индекс только по строкам, удовлетворяющим условию. [Подробнее](modules/11-orm-performance/advanced.ru.md)

## Потерянное изменение

<!-- match: потерянное изменение, потерянных изменений -->

Две операции прочитали одно значение, и вторая запись стёрла первую. [Подробнее](modules/11-orm-performance/advanced.ru.md)

## Фоновая задача

<!-- match: фоновая задача, фоновые задачи, фоновой задачи, `enqueue` -->

Работа, которую отдельный процесс выполняет после ответа пользователю. [Подробнее](modules/12-async-and-tasks/basics.ru.md)

## ASGI

<!-- match: =ASGI -->

Протокол между сервером и приложением Python с поддержкой асинхронности и долгих соединений. [Подробнее](modules/12-async-and-tasks/advanced.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентная, идемпотентностью -->

Повторное выполнение не меняет итог. [Подробнее](modules/12-async-and-tasks/advanced.ru.md)

## WSGI

<!-- match: =WSGI -->

Соглашение о вызове синхронного приложения Python сервером. [Подробнее](modules/13-deployment/basics.ru.md)

## Gunicorn

<!-- match: =Gunicorn, `gunicorn` -->

Сервер приложений: распределяет запросы между рабочими процессами с Django. [Подробнее](modules/13-deployment/basics.ru.md)

## collectstatic

<!-- match: `collectstatic` -->

Команда, собирающая статику всех приложений в одну папку для выпуска. [Подробнее](modules/13-deployment/basics.ru.md)
